using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace CampoMinado.Input
{
    public enum PointerAction
    {
        None,
        Primary,
        Secondary,
    }

    public sealed class InputState
    {
        readonly HashSet<Keys> _queuedKeys = new HashSet<Keys>();
        readonly Queue<(Vector2 Position, PointerAction Action)> _queuedPresses =
            new Queue<(Vector2 Position, PointerAction Action)>();

        KeyboardState _previousKeyboard;
        KeyboardState _keyboard;
        readonly HashSet<Keys> _activeKeys = new HashSet<Keys>();
        MouseState _mouse;
        Vector2? _externalPointer;

        public bool UsesExternalPointer { get; set; }

        public Vector2 Pointer { get; private set; }

        public PointerAction Press { get; private set; }

        public void QueueKeyPress(Keys key)
        {
            if (!_keyboard.IsKeyDown(key))
                _queuedKeys.Add(key);
        }

        public void QueuePointerPress(Vector2 screenPosition, PointerAction action)
        {
            _externalPointer = screenPosition;
            _queuedPresses.Enqueue((screenPosition, action));
        }

        public void MovePointer(Vector2 screenPosition) => _externalPointer = screenPosition;

        public void Update(Func<Vector2, Vector2> toVirtual) =>
            Update(Keyboard.GetState(), Mouse.GetState(), toVirtual);

        public void Update(KeyboardState keyboard, MouseState mouse, Func<Vector2, Vector2> toVirtual)
        {
            _previousKeyboard = _keyboard;
            _keyboard = keyboard;
            _activeKeys.Clear();
            _activeKeys.UnionWith(_queuedKeys);
            _queuedKeys.Clear();

            MouseState previousMouse = _mouse;
            _mouse = mouse;
            Press = PointerAction.None;

            if (!UsesExternalPointer)
            {
                Pointer = toVirtual(new Vector2(mouse.X, mouse.Y));
                if (IsNewPress(mouse.LeftButton, previousMouse.LeftButton))
                    Press = PointerAction.Primary;
                else if (IsNewPress(mouse.RightButton, previousMouse.RightButton))
                    Press = PointerAction.Secondary;
            }
            else if (_externalPointer.HasValue)
            {
                Pointer = toVirtual(_externalPointer.Value);
            }

            if (Press == PointerAction.None && _queuedPresses.Count > 0)
            {
                (Vector2 position, PointerAction action) = _queuedPresses.Dequeue();
                Pointer = toVirtual(position);
                Press = action;
            }
        }

        public bool WasPressed(Keys key) =>
            _activeKeys.Contains(key) || (_keyboard.IsKeyDown(key) && _previousKeyboard.IsKeyUp(key));

        public bool WasPressed(Keys first, Keys second) => WasPressed(first) || WasPressed(second);

        static bool IsNewPress(ButtonState current, ButtonState previous) =>
            current == ButtonState.Pressed && previous == ButtonState.Released;
    }
}
