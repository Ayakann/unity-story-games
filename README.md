# Unity story games

Two story games made in Unity with the Fungus storytelling tool. This repository has the C# scripts and artwork, not the full Unity projects.

## The Price of a Choice: An Evergreen Story

![Start screen](evergreen/start.jpg)

You help run the small city of Evergreen. Each decision changes four scores: economy, healthcare, education and public trust. The hospital story is playable so far: you either invest in medical supplies or save the budget.

| City map | Hospital |
| --- | --- |
| ![City map](evergreen/city-map.jpg) | ![Hospital](evergreen/hospital.jpg) |

- `CityStatsUI.cs` reads the scores from Fungus and animates them on screen
- `LocationManager.cs` switches between the map and a location, and starts its dialogue
- `SceneNavigation.cs` starts the game from the main menu

## Escape Room

![Start screen](escape-room/start.jpg)

You wake up in a locked room. Find the clues on the desk, work out the three-digit code, open the safe and use the key to escape. The dialogue has voice-over.

| The room | The ending |
| --- | --- |
| ![Room](escape-room/room.jpg) | ![Ending](escape-room/escaped.jpg) |

The puzzles and dialogue are built with Fungus flowcharts. `MainMenuController.cs` starts the game.

## Made with

Unity, C#, Fungus and TextMesh Pro. The artwork was made with AI image tools.
