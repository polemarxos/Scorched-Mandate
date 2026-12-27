# Scorched Mandate

A real-time strategy game for Windows. Seven countries, base building, ranks and powers, super vehicles, battles for up to eight players against the computer.

- `Assets/Scorched/Scripts`: `Data`, `Maps`, `Sim`, `SimUnits`, `AI` are the rules and use no Unity types. `Art`, `View`, `Game`, `Hud`, `Sfx`, `Txt` are the game around them.
- `Tools/Balance`: computer against computer without Unity (`dotnet run -c Release -- pairs 4`, `-- maps 1`).
- `Tools/UnityCheck`: quick compile check.
- Work happens on `dev` (builds a Linux version for picture tests), `main` builds Windows.

- `Tools/Art`: Blender and Python sources of the models (`det.py`, `export2.py`, `nature.py`, `tobin2.py`), surfaces (`layers.py`) and explosions (`boom.c`).

Music: "Five Armies", "The Complex", "Movement Proposition", "Long Note Two", "Volatile Reaction", "Clash Defiant", "Rynos Theme", "Impact Prelude" by Kevin MacLeod (incompetech.com), CC BY 4.0, shortened and re-encoded. Sound effects: Freesound, CC0 recordings, mixed. Voices are synthetic: Piper (rapunzelina, kristin, amir) and Chatterbox Multilingual by Resemble AI (MIT).

Surfaces, rocks and plants: Poly Haven (CC0). Flags: flag-icons by Panayiotis Lipiridis (MIT). Fonts: Sofia Sans (OFL).
