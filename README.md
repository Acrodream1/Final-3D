# GDIM 31 Final: 3D
## Devlogs

### Milestone 1
In Milestone 1, the player mechanics, such as jumping and movement were added. The katamari is coded to properly collect and drop items depending on tags and size. The UI is made to update every time an item is added or removed from the katamari's collection. The world is built to fit a forest scenery with a couple of buildings and assets. There are also NPCs that roam around that inherit the NPC script component, allowing them to flee from the player.
I personally think that milestone 1 is (and know for sure) more difficult than milestone 2. Starting the milestone was hard because since there was so much to be added, it was difficult to decide and know where to start and how to progress.

A technical problem I encountered was the collisions with the Katamari. The katamari has a sphere that contains a sphere collider componnent and that is used to help detect triggers. The problem with this is that when enabling the "IsTrigger" property, the katamari falls through the map. The way I solved this problem was that I made a child of the sphere that only contained a collider for the sphere. Now, the katamari was able to detect triggers and still have collisions, preventing the katamari from clipping through the terrain.
(Note because this is milestone 1, I did not complete everything that the Final has to offer. Mainly the features described were implemented 100%)
### Milestone 2
In Milestone 2, there was additional polishing to world building. The geckos were fixed, the obstacle hitboxes were updated, and a new muskrat prefab was created. An additional method was made in the NPC script that created knockback for the npc when discarded from the katamari.

A technical problem I encountered was the bugs with the geckos. The geckos did not run away from the player properly. They look like they are running in place and when ejected, the geckos explode in thin air (Check Milestone 1 for reference: ). After inspecting my obstacles, I decided to switch from box colliders to mesh colliders for more precise hitboxes. That fixed the geckos exploding in thin air. I solved the gecko movement bug by decreasing the "Interact Distance" variable from 50 to 5 and the "Run Distance" variable from 50 to 5.
## Playtesting Reports
### Milestone 1
#### Report 1
Reporter - David Robles

Loading into the game is pretty confusing as you are greeted with assumingly a deer with a ball that it pushes, leaving it up to the player to figure out the premise of the game. There were some bugs inside of the game such as the ball noclipping through hill slopes and the rarity of caught objects displaying incorrectly on the game over screen and the statistics on the top left of the screen. The only 4 objects that the player could catch inside the ball are only located in the small encampment, making world exploration non-necessary. I like the mechanic of objects bursting out of the ball when it crashes into an obstacle which gives the player a challenge every game needs. Some hitboxes are not precise as the deer, the character the player can play, can look like it's floating in the air although it's only walking on the hitboxes of a tree's leaves. This also applies to the lizard things that the player can pick up with the ball. Overall, for a game made in it's time, it's pretty decent, but the drop on TheFatRat - Xenogenesis music could've been added to make the experience more fun to enjoy.

#### Report 2
Reporter - Alphonse Aldana Navor

First starting the game was a little confusing, as I was just presented with a deer with a transparent ball in front of it. I explored around and eventually discovered that certain objects will be collected by the ball if ran over by it, and I found that these bizarre lizard things are "rare", which also showed me that objects had a rarity. I felt the lizards being rare was not very fitting given they were not hidden, but I could assume that perhaps the rarity is driven by the abundance of the object, of which the lizards are not abundant. I went on to discover that the objects that can be collected have to be able to fit within the ball, which grows as objects are collected. A frustrating part of this, however, is the only smaller objects that can be found are surrounded by two rocks which seem to pop the ball, cause it to drop items quickly, and shrink the ball's size. Perhaps some sort of cool down might make it feel more fair? A bug I discovered is sometimes the ball will bounce too high and completely disappear, rendering the game unplayable. The game is relatively well made, but, to me, it seems to lack any purpose and replayability because of its small scope.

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