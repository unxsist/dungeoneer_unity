# Dungeoneer (Unity experiment)

![Part of the test scene: a walled room inside a larger dungeon floor](docs/scene.png)

A short experiment from July 2023: trying the idea of [Dungeoneer](https://github.com/unxsist/dungeoneer), a small 2D tribute to Dungeon Keeper, in Unity instead of Godot.

## What is here

- One scene (`Assets/Scenes/SampleScene.unity`) with a floor and a wall layer on a tilemap.
- Rule tiles for the dungeon walls, so corners and edges pick the right piece by themselves (`Assets/Assets/DungeonWalls.asset`).
- A camera you move with the arrow keys or WASD (`Assets/CameraMovement.cs`).

There is no game in it yet: no creatures, no digging, nothing to win. It stopped at this first step, and the idea went on in Godot.

## How it grew

- **15 May 2023:** the first version of Dungeoneer, in Godot.
- **18 July 2023:** this test in Unity: the same kind of dungeon, built with rule tiles.
- **January and October 2026:** the idea came back in Godot as Hell, Inc., a separate project.

## Run it

Open the folder with Unity 2022.3 and open `Assets/Scenes/SampleScene.unity`. It has not been opened again since 2023. The picture above was drawn from the tile data in the scene file.

## Credits

- The gold piles and the treasure chest in `Assets/Assets/Tilemaps/sprites.png` are based on "Gold Treasure Icons" by Clint Bellanger ([OpenGameArt](https://opengameart.org/content/gold-treasure-icons)), licensed under [CC-BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/). They were placed on a floor tile, and those pictures keep that licence.

## Licence

No licence chosen yet: all rights reserved, except for the credited pictures above.

The history was tidied before publishing: times and personal details were left out.
