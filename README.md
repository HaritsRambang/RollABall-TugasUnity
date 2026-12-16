# Roll-a-Ball Unity Adaptation

Adaptation of a classmate-provided project for the Computer Graphics assignment, made for Unity 6.7 (6000.7.0f1).

## Included
- Rigidbody-based rolling player controller (WASD / arrow keys)
- Follow camera
- 10 collectible cubes and score UI
- Win message after collecting all pickups
- Custom modification: green Speed Boost pickup (1.8x speed for 5 seconds)
- Custom modification: elapsed-time HUD that freezes and reports the completion time
- Arena boundary walls
- Editor setup script that generates `Assets/Scenes/MainScene.unity` on first project open if it does not exist

## Source and contribution
This is an adaptation of a project provided by a classmate. The original author's name or source URL was not provided here; add the appropriate credit before submitting. My added contribution is the elapsed-time HUD and final completion time.

## First run
1. Open this folder from Unity Hub using Unity 6.7.
2. Wait for the first import/compilation to finish.
3. If the scene was not generated automatically, use **Tools > Roll-a-Ball > Generate Demo Scene**.
4. Open `Assets/Scenes/MainScene.unity`.
5. Press Play and use WASD or arrow keys.
6. If Unity reports that the old Input Manager is disabled, go to **Edit > Project Settings > Player > Other Settings > Configuration > Active Input Handling**, select **Both** (or Input Manager (Old)), then restart the Editor.

## GitHub
Upload the project root containing `Assets`, `Packages`, `ProjectSettings`, and `.gitignore`.
Do not upload `Library`, `Temp`, or `Logs`.

## Important
This project was not verified in Play Mode in the development environment: Windows Application Control blocked Unity's `NiceIO.dll` and IL post-processing runner. Resolve this with the device administrator or use an approved Unity Editor installation, then allow Unity to generate/import files and test Play Mode before submitting.
