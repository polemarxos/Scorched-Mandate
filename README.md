# Scorched Mandate

A real-time strategy game for Windows. Seven countries, base building, ranks and powers, super vehicles, battles for up to eight players against the computer.

- `Assets/Scorched/Scripts`: `Data`, `Maps`, `Sim`, `SimUnits`, `AI` are the rules and use no Unity types. `Art`, `View`, `Game`, `Hud`, `Sfx`, `Txt` are the game around them.
- `Tools/Balance`: computer against computer without Unity (`dotnet run -c Release -- pairs 4`, `-- maps 1`).
- `Tools/UnityCheck`: quick compile check.
- Work happens on `dev` (builds a Linux version for picture tests), `main` builds Windows.

Ground pictures: Poly Haven (CC0). Fonts: Sofia Sans (OFL).
