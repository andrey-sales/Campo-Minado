# Campo Minado

![Campo Minado](CampoMinado.Blazor.GL/wwwroot/thumbnail.png)

Campo Minado para jogar no navegador, no celular e no desktop. Nasceu como um projeto em XNA (2013) e foi reescrito em C# com [KNI](https://github.com/kniEngine/kni), compatível com a API do MonoGame/XNA e com suporte a **web (WebAssembly + WebGL)** e **desktop**.

**Jogue em [andrey-sales.github.io/Campo-Minado](https://andrey-sales.github.io/Campo-Minado/)**

## Recursos

- Três dificuldades: Fácil (10 x 10), Médio (16 x 16) e Difícil (30 x 16)
- A primeira casa aberta nunca tem mina
- Bandeiras, contador de minas e cronômetro
- Tocar em um número com as bandeiras certas abre as casas em volta
- Tema claro e escuro
- Layout próprio para o celular na vertical
- Melhor tempo por dificuldade na sessão

## Controles

| Ação | Teclado | Mouse | Toque |
|---|---|---|---|
| Escolher a casa | Setas ou WASD | Mover | - |
| Abrir | Espaço ou Enter | Botão esquerdo | Tocar |
| Bandeira | F | Botão direito | Toque longo |
| Modo bandeira | B | Botão Bandeira | Botão Bandeira |
| Novo jogo | R | Novo jogo | Novo |
| Trocar o tema | T | Menu | Menu |
| Voltar ao menu | Esc | Menu | Menu |

## Estrutura

| Pasta | O que é |
|---|---|
| `CampoMinado.Game/` | Código do jogo, compartilhado por todas as plataformas |
| `CampoMinado.Blazor.GL/` | Versão web (Blazor WebAssembly) |
| `CampoMinado.SDL2.GL/` | Versão desktop |
| `CampoMinado.Tests/` | Testes automatizados (xUnit) |
| `CampoMinadoContent/` | Imagens, fontes e o arquivo `.mgcb` do pipeline de conteúdo |

## Como rodar

Requer o [.NET SDK 8](https://dotnet.microsoft.com/download) ou mais novo.

Web (abre em `http://localhost:5270`):

```bash
dotnet run --project CampoMinado.Blazor.GL
```

Desktop:

```bash
dotnet run --project CampoMinado.SDL2.GL
```

Testes:

```bash
dotnet test CampoMinado.Tests
```

## Contribuindo

O `master` é protegido: toda mudança entra por pull request, a partir de outra branch.

## Licenças

A fonte Roboto é distribuída sob a licença Apache 2.0 (`CampoMinadoContent/Fonts/LICENSE.txt`).
