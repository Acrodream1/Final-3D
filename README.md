# GDIM 31 Final: 3D
## Devlogs

### Milestone 1
In Milestone 1, the player mechanics, such as jumping and movement were added. The katamari is coded to properly collect and drop items depending on tags and size. The UI is made to update every time an item is added or removed from the katamari's collection. The world is built to fit a forest scenery with a couple of buildings and assets. There are also NPCs that roam around that inherit the NPC script component, allowing them to flee from the player.
I personally think that milestone 1 is (and know for sure) more difficult than milestone 2. Starting the milestone was hard because since there was so much to be added, it was difficult to decide and know where to start and how to progress.

A technical problem I encountered was the collisions with the Katamari. The katamari has a sphere that contains a sphere collider componnent and that is used to help detect triggers. The problem with this is that when enabling the "IsTrigger" property, the katamari falls through the map. The way I solved this problem was that I made a child of the sphere that only contained a collider for the sphere. Now, the katamari was able to detect triggers and still have collisions, preventing the katamari from clipping through the terrain.
(Note because this is milestone 1, I did not complete everything that the Final has to offer. Mainly the features described were implemented 100%)
### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)