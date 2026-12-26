using System;
using System.Collections.Generic;
using CampoMinado.Gameplay;
using CampoMinado.Graphics;
using CampoMinado.Input;
using CampoMinado.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CampoMinado
{
    public enum GameState
    {
        Menu,
        Instructions,
        Playing,
    }

    public class CampoMinadoGame : Game
    {
        static readonly string[] Instructions =
        {
            "Abra todas as casas que não têm mina.",
            "O número mostra quantas minas existem",
            "nas oito casas em volta.",
            "",
            "Clique ou toque para abrir uma casa.",
            "Botão direito ou toque longo põe bandeira.",
            "Tocar em um número com as bandeiras certas",
            "abre o resto das casas em volta.",
        };

        static readonly string[] Shortcuts =
        {
            "Setas: mover    Espaço: abrir    F: bandeira",
            "B: modo bandeira    R: novo jogo",
            "T: tema    Esc: menu",
        };

        static readonly string[] Digits = { "1", "2", "3", "4", "5", "6", "7", "8" };

        protected GraphicsDeviceManager graphics;

        readonly InputState _input = new InputState();
        readonly Dictionary<Difficulty, double> _bestTimes = new Dictionary<Difficulty, double>();
        readonly List<Button> _buttons = new List<Button>();
        readonly Glyph[] _digitGlyphs = new Glyph[Digits.Length];
        readonly Func<Vector2, Vector2> _toVirtual;

        Painter _painter;
        Texture2D _mine;
        Texture2D _flag;
        GameLayout _layout;
        Point _screenSize;
        Theme _theme = Theme.Light;
        GameState _state = GameState.Menu;
        GameSession _session;
        BoardView _board;
        bool _buttonsChanged = true;
        bool _flagMode;
        bool _newBestTime;
        bool _cursorVisible;
        int _cursor;
        int _shownSeconds = -1;
        int _shownMines = int.MinValue;
        string _timeText;
        string _minesText;

        public CampoMinadoGame()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.KeyDown += (sender, e) => _input.QueueKeyPress(e.Key);
            _toVirtual = point => _painter.ToVirtual(point);
        }

        public bool CanExit { get; protected set; } = true;

        protected bool UsesExternalPointer
        {
            get => _input.UsesExternalPointer;
            set => _input.UsesExternalPointer = value;
        }

        bool HasGameInProgress => _session != null && _session.Field.HasStarted && !_session.IsFinished;

        public void QueuePointerPress(float screenX, float screenY, bool secondary) =>
            _input.QueuePointerPress(new Vector2(screenX, screenY),
                secondary ? PointerAction.Secondary : PointerAction.Primary);

        public void MovePointer(float screenX, float screenY) =>
            _input.MovePointer(new Vector2(screenX, screenY));

        public void ResizeBackBuffer(int width, int height)
        {
            if (width <= 0 || height <= 0 || GraphicsDevice == null)
                return;

            PresentationParameters current = GraphicsDevice.PresentationParameters;
            if (current.BackBufferWidth == width && current.BackBufferHeight == height)
                return;

            graphics.PreferredBackBufferWidth = width;
            graphics.PreferredBackBufferHeight = height;
            graphics.ApplyChanges();
        }

        protected override void LoadContent()
        {
            _painter = new Painter(GraphicsDevice, Content);
            _mine = Content.Load<Texture2D>("Images/Mine");
            _flag = Content.Load<Texture2D>("Images/Flag");
        }

        protected override void Update(GameTime gameTime)
        {
            UpdateLayout();
            _input.Update(_toVirtual);

            if (_input.WasPressed(Keys.T))
                ToggleTheme();

            switch (_state)
            {
                case GameState.Menu:
                    if (_input.WasPressed(Keys.Escape))
                        ExitGame();
                    else if (_input.WasPressed(Keys.Enter) && HasGameInProgress)
                        ChangeState(GameState.Playing);
                    break;

                case GameState.Instructions:
                    if (_input.WasPressed(Keys.Escape, Keys.Enter))
                        ChangeState(GameState.Menu);
                    break;

                case GameState.Playing:
                    _session.Tick(Math.Min(gameTime.ElapsedGameTime.TotalSeconds, 1));
                    UpdatePlaying();
                    break;
            }

            if (_input.Press != PointerAction.None)
                HandlePress();

            base.Update(gameTime);
        }

        void UpdateLayout()
        {
            Point size = GraphicsDevice.Viewport.Bounds.Size;
            if (size == _screenSize)
                return;

            _screenSize = size;
            _layout = GameLayout.For(size.X, size.Y);
            _buttonsChanged = true;
            UpdateBoard();

            float scale = Math.Max(Math.Min(size.X / (float)_layout.Width, size.Y / (float)_layout.Height), 0.01f);
            _painter.SetTransform(scale, new Vector2(size.X - _layout.Width * scale, size.Y - _layout.Height * scale) / 2f);
        }

        void UpdateBoard()
        {
            if (_session != null)
                _board = new BoardView(_layout.BoardRegion, _session.Field.Columns, _session.Field.Rows);
        }

        void UpdatePlaying()
        {
            if (_input.WasPressed(Keys.Escape))
            {
                ChangeState(GameState.Menu);
                return;
            }

            if (_input.WasPressed(Keys.R))
                StartGame(_session.Difficulty);
            if (_input.WasPressed(Keys.B))
                ToggleFlagMode();

            if (_input.WasPressed(Keys.Up, Keys.W)) MoveCursor(0, -1);
            if (_input.WasPressed(Keys.Down, Keys.S)) MoveCursor(0, 1);
            if (_input.WasPressed(Keys.Left, Keys.A)) MoveCursor(-1, 0);
            if (_input.WasPressed(Keys.Right, Keys.D)) MoveCursor(1, 0);

            if (_input.WasPressed(Keys.Space, Keys.Enter))
                PlayAtCursor(_flagMode);
            else if (_input.WasPressed(Keys.F))
                PlayAtCursor(true);
        }

        void MoveCursor(int columns, int rows)
        {
            if (_cursorVisible)
                _cursor = _board.Move(_cursor, columns, rows);
            _cursorVisible = true;
        }

        void PlayAtCursor(bool flag)
        {
            if (_cursorVisible)
                Play(_cursor, flag);
            _cursorVisible = true;
        }

        void HandlePress()
        {
            RefreshButtons();
            foreach (Button button in _buttons)
            {
                if (!button.Contains(_input.Pointer))
                    continue;
                if (_input.Press == PointerAction.Primary)
                    button.Action();
                return;
            }

            if (_state != GameState.Playing || !_board.TryGetCell(_input.Pointer, out int cell))
                return;

            _cursorVisible = false;
            _cursor = cell;
            Play(cell, _flagMode || _input.Press == PointerAction.Secondary);
        }

        void Play(int cell, bool flag)
        {
            if (_session.IsFinished)
                return;

            Minefield field = _session.Field;
            if (flag && field.StateOf(cell) != CellState.Revealed)
                field.ToggleFlag(cell);
            else
                field.Open(cell);

            if (_session.IsFinished)
                FinishGame();
        }

        void FinishGame()
        {
            _buttonsChanged = true;
            if (_session.Field.Outcome != Outcome.Won)
                return;

            double time = _session.ElapsedSeconds;
            _newBestTime = !_bestTimes.TryGetValue(_session.Difficulty, out double best) || time < best;
            if (_newBestTime)
                _bestTimes[_session.Difficulty] = time;
        }

        void StartGame(Difficulty difficulty)
        {
            _session = new GameSession(difficulty);
            _newBestTime = false;
            _flagMode = false;
            _cursorVisible = false;
            UpdateBoard();
            _cursor = _board.CellAt(_board.Columns / 2, _board.Rows / 2);
            ChangeState(GameState.Playing);
        }

        void ChangeState(GameState state)
        {
            _state = state;
            _buttonsChanged = true;
        }

        void ToggleTheme()
        {
            _theme = _theme == Theme.Light ? Theme.Dark : Theme.Light;
            _buttonsChanged = true;
        }

        void ToggleFlagMode()
        {
            _flagMode = !_flagMode;
            _buttonsChanged = true;
        }

        void ExitGame()
        {
            if (CanExit)
                Exit();
        }

        void RefreshButtons()
        {
            if (!_buttonsChanged)
                return;

            _buttonsChanged = false;
            _buttons.Clear();
            switch (_state)
            {
                case GameState.Menu:
                    BuildMenuButtons();
                    break;
                case GameState.Instructions:
                    AddButton(CenteredRow(_layout.Height / 2 + 252, 260, 56), "Voltar", () => ChangeState(GameState.Menu), true);
                    break;
                case GameState.Playing:
                    AddButton(_layout.MenuButton, "Menu", () => ChangeState(GameState.Menu));
                    AddButton(_layout.RestartButton, _layout.IsPortrait ? "Novo" : "Novo jogo",
                        () => StartGame(_session.Difficulty), _session.IsFinished);
                    AddButton(_layout.FlagButton, _flagMode ? "Bandeira: sim" : "Bandeira: não", ToggleFlagMode, _flagMode);
                    break;
            }
        }

        void BuildMenuButtons()
        {
            int y = _layout.IsPortrait ? _layout.Height / 2 - 80 : 262;
            if (HasGameInProgress)
            {
                Button resume = AddButton(CenteredRow(y - 78, 400, 64), "Continuar partida", () => ChangeState(GameState.Playing), true);
                resume.Detail = _session.Difficulty.Label + "  -  " + FormatTime(_session.ElapsedSeconds);
            }

            foreach (Difficulty difficulty in Difficulty.All)
            {
                Button button = AddButton(CenteredRow(y, 400, 72), difficulty.Label, () => StartGame(difficulty));
                button.Detail = difficulty.Columns + " x " + difficulty.Rows + ", " + difficulty.Mines + " minas";
                if (_bestTimes.TryGetValue(difficulty, out double best))
                    button.Detail += "  -  melhor " + FormatTime(best);
                y += 86;
            }

            y += 8;
            int x = _layout.Width / 2 - 200;
            AddButton(new Rectangle(x, y, 194, 54), "Como jogar", () => ChangeState(GameState.Instructions));
            AddButton(new Rectangle(x + 206, y, 194, 54), _theme == Theme.Light ? "Tema escuro" : "Tema claro", ToggleTheme);
            if (CanExit)
                AddButton(CenteredRow(y + 66, 194, 48), "Sair", ExitGame);
        }

        Rectangle CenteredRow(int y, int width, int height) =>
            new Rectangle((_layout.Width - width) / 2, y, width, height);

        Button AddButton(Rectangle bounds, string label, Action action, bool primary = false)
        {
            var button = new Button(bounds, label, action) { IsPrimary = primary };
            _buttons.Add(button);
            return button;
        }

        protected override void Draw(GameTime gameTime)
        {
            UpdateLayout();
            RefreshButtons();
            if (_state == GameState.Playing)
                PrepareBoard();

            GraphicsDevice.Clear(_theme.Background);
            _painter.Begin();

            switch (_state)
            {
                case GameState.Menu:
                    DrawTitle();
                    break;
                case GameState.Instructions:
                    DrawInstructions();
                    break;
                case GameState.Playing:
                    DrawStatus();
                    DrawBoard();
                    break;
            }

            foreach (Button button in _buttons)
                DrawButton(button);

            _painter.End();
            base.Draw(gameTime);
        }

        void DrawTitle()
        {
            float x = _layout.Width / 2f;
            int top = _layout.IsPortrait ? _layout.Height / 2 - 390 : 14;
            _painter.Image(_mine, new Rectangle(_layout.Width / 2 - 48, top, 96, 96));
            _painter.Text("Campo Minado", new Vector2(x, top + 134), 68, _theme.Accent, true);
        }

        void DrawInstructions()
        {
            int top = _layout.Height / 2 - 330;
            _painter.FillRounded(new Rectangle((_layout.Width - 500) / 2, top, 500, 660), 18, _theme.Surface);

            float x = _layout.Width / 2f;
            _painter.Text("Como jogar", new Vector2(x, top + 48), 40, _theme.Accent, true);

            float y = top + 108;
            foreach (string line in Instructions)
            {
                if (line.Length > 0)
                    _painter.Text(line, new Vector2(x, y), 24, _theme.Text);
                y += line.Length > 0 ? 34 : 16;
            }

            y += 18;
            _painter.Text("Atalhos do teclado", new Vector2(x, y), 26, _theme.Accent, true);
            y += 40;
            foreach (string line in Shortcuts)
            {
                _painter.Text(line, new Vector2(x, y), 22, _theme.MutedText);
                y += 32;
            }
        }

        void DrawStatus()
        {
            Rectangle area = _layout.Status;
            _painter.FillRounded(area, 12, _theme.Surface);
            UpdateStatusText();

            float centerX = area.Center.X;
            Outcome outcome = _session.Field.Outcome;
            if (outcome == Outcome.Playing)
            {
                float y = area.Center.Y;
                float quarter = area.Width / 4f;
                _painter.Image(_mine, new Rectangle((int)(centerX - quarter) - 42, area.Center.Y - 17, 34, 34));
                _painter.Text(_minesText, new Vector2(centerX - quarter + 20, y), 36, _theme.Text, true);
                _painter.Text(_timeText, new Vector2(centerX + quarter, y), 36, _theme.Text, true);
                return;
            }

            bool won = outcome == Outcome.Won;
            _painter.Text(won ? "Vitória!" : "Derrota!", new Vector2(centerX, area.Y + area.Height * 0.34f), 32,
                won ? _theme.Accent : _theme.Danger, true);
            _painter.Text(_newBestTime ? "Melhor tempo: " + _timeText : "Tempo: " + _timeText,
                new Vector2(centerX, area.Y + area.Height * 0.77f), 21, _theme.MutedText);
        }

        void UpdateStatusText()
        {
            int seconds = (int)_session.ElapsedSeconds;
            if (seconds != _shownSeconds)
            {
                _shownSeconds = seconds;
                _timeText = FormatTime(seconds);
            }

            int mines = _session.Field.MineCount - _session.Field.FlagCount;
            if (mines != _shownMines)
            {
                _shownMines = mines;
                _minesText = mines.ToString();
            }
        }

        void PrepareBoard()
        {
            _painter.PrepareTile(_board.CellSize);
            for (int i = 0; i < Digits.Length; i++)
                _digitGlyphs[i] = _painter.Prepare(Digits[i], _board.CellSize * 0.8f, true);
        }

        void DrawBoard()
        {
            Minefield field = _session.Field;
            int hovered = -1;
            if (!_session.IsFinished && !_cursorVisible)
                _board.TryGetCell(_input.Pointer, out hovered);

            if (_cursorVisible && !_session.IsFinished)
            {
                Rectangle area = _board.AreaOf(_cursor);
                area.Inflate(3, 3);
                _painter.Tile(area, _theme.Cursor);
            }

            int inset = _cursorVisible ? 1 : 0;
            for (int cell = 0; cell < field.Count; cell++)
            {
                Rectangle area = _board.AreaOf(cell);
                if (cell == _cursor)
                    area.Inflate(-inset, -inset);
                _painter.Tile(area, CellColor(field, cell, cell == hovered));
            }

            for (int cell = 0; cell < field.Count; cell++)
            {
                int number = field.AdjacentMines(cell);
                if (number == 0 || field.StateOf(cell) != CellState.Revealed || field.IsMine(cell))
                    continue;
                Rectangle area = _board.AreaOf(cell);
                _painter.Draw(_digitGlyphs[number - 1], new Vector2(area.X + area.Width / 2f, area.Y + area.Height / 2f),
                    _theme.Numbers[number - 1]);
            }

            int margin = -Math.Max(2, _board.CellSize / 8);
            for (int cell = 0; cell < field.Count; cell++)
            {
                if (field.StateOf(cell) != CellState.Flagged)
                    continue;
                Rectangle area = _board.AreaOf(cell);
                area.Inflate(margin, margin);
                _painter.Image(_flag, area);
            }

            if (field.Outcome != Outcome.Lost)
                return;

            for (int cell = 0; cell < field.Count; cell++)
            {
                if (!field.IsMine(cell) || field.StateOf(cell) == CellState.Flagged)
                    continue;
                Rectangle area = _board.AreaOf(cell);
                area.Inflate(margin, margin);
                _painter.Image(_mine, area);
            }
        }

        Color CellColor(Minefield field, int cell, bool hovered)
        {
            if (cell == field.ExplodedCell)
                return _theme.Exploded;

            CellState state = field.StateOf(cell);
            if (state == CellState.Revealed)
                return _theme.Revealed;
            if (field.Outcome == Outcome.Lost)
            {
                if (state == CellState.Flagged && !field.IsMine(cell))
                    return _theme.WrongFlag;
                if (state == CellState.Hidden && field.IsMine(cell))
                    return _theme.Mine;
            }
            return hovered ? _theme.HiddenHover : _theme.Hidden;
        }

        void DrawButton(Button button)
        {
            bool hovered = button.Contains(_input.Pointer);
            Color fill = button.IsPrimary
                ? (hovered ? _theme.AccentHover : _theme.Accent)
                : (hovered ? _theme.SurfaceHover : _theme.Surface);
            Color text = button.IsPrimary ? _theme.OnAccent : _theme.Text;

            _painter.FillRounded(button.Bounds, 12, fill);

            Vector2 center = button.Bounds.Center.ToVector2();
            if (button.Detail == null)
            {
                _painter.Text(button.Label, center, 24, text, true);
                return;
            }

            float height = button.Bounds.Height;
            _painter.Text(button.Label, center - new Vector2(0, height * 0.16f), 28, text, true);
            _painter.Text(button.Detail, center + new Vector2(0, height * 0.27f), 20,
                button.IsPrimary ? _theme.OnAccent : _theme.MutedText);
        }

        static string FormatTime(double seconds)
        {
            var time = TimeSpan.FromSeconds(seconds);
            return time.TotalHours >= 1 ? time.ToString(@"h\:mm\:ss") : time.ToString(@"mm\:ss");
        }
    }
}
