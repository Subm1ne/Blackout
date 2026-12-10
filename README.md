# Blackout

A short first-person horror game where the power is out and the player must find the fuse box in a dark house, guided mostly by what they hear.

## Team

| Name | Student No | GitHub | Role |
|------|------------|--------|------|
| _TODO_ | _TODO_ | [@Subm1ne](https://github.com/Subm1ne) | _TODO_ (e.g. Unity integration) |
| _TODO_ | _TODO_ | _TODO_ | _TODO_ (e.g. sound design & recording) |
| _TODO_ | _TODO_ | _TODO_ | _TODO_ (e.g. level & gameplay) |

**Engine:** Unity 6 (6000.6.12f1), Universal Render Pipeline

---

## 1. Concept

During a storm, the power goes out in an old two-storey house. The player wakes up in the dark with only a weak flashlight whose battery keeps draining. To turn the lights back on they must find three fuses hidden around the house and put them into the fuse box in the basement. Something else is moving in the house: the player can rarely see it, but they can always hear it, and has to listen to know when to hide and where to go.

## 2. Genre & Mood

- **Genre:** First-person horror / exploration
- **Mood:** Tense, lonely and uneasy. The player should feel that the house is alive and that silence is never fully safe. Relief comes only when the lights come back on at the end.

## 3. Core Loop

Listen → explore a room with the flashlight → find a fuse (or batteries) → avoid the creature by hiding or staying still → bring the fuse to the fuse box → the house reacts (new area opens, the creature gets more aggressive)

## 4. Controls

| Key | Action |
|-----|--------|
| WASD | Move |
| Mouse | Look around |
| Shift | Run (louder footsteps) |
| Ctrl | Crouch (quieter footsteps) |
| F | Flashlight on / off |
| E | Interact (doors, drawers, pick up, fuse box) |
| Esc | Pause menu |

## 5. Scope

- **Size:** One house (ground floor, upstairs and basement), about 10–15 minutes of play.
- **In the game:** Flashlight with battery, 3 fuses, 1 creature with simple patrol + chase behaviour, hiding spots (wardrobe, under the bed), one ending.
- **Not in the game:** Combat or weapons, inventory system beyond fuses/batteries, saving, multiple levels, cutscenes, dialogue trees, multiplayer.

## 6. Audio Vision

**What does the world sound like?**
Heavy rain and wind outside, with distant thunder. Inside, the house is quiet but never silent: old wood creaks, a clock ticks, pipes knock and water drips in the basement. Every room has its own ambience, so the player can tell where they are by ear. There is almost no music; low drones rise only when the creature is near.

**The 3 most important sounds**
1. **Creature footsteps and breathing (3D):** The main threat is heard before it is seen. Its position, distance and direction must be clear from sound alone.
2. **Player footsteps (by surface and speed):** Wood, carpet, tile and stairs each sound different. Running is loud and attracts the creature, crouching is quiet. This turns sound into a gameplay choice.
3. **Fuse box hum / electrical buzz (3D):** A buzzing sound that gets louder as the player gets closer to the fuse box. It works like a sound compass in the dark.

**How does sound help the player play?**
- Hearing where the creature is (left/right, upstairs/downstairs, near/far) tells the player when to hide and which way is safe.
- The fuse box hum and a quiet chime near hidden fuses guide the player without a map.
- The flashlight starts to flicker and click when the battery is low, so the player knows without looking at the UI.
- Player footsteps teach that noise has consequences: if they run, the creature reacts.

## 7. Sound List

Update this table as you work.

| # | Sound | Category | Trigger | Where / When | Source | Why | Status |
|---|---|---|---|---|---|---|---|
| 1 | Rain & wind outside | Ambience | Always on (2D loop) | Whole house, muffled indoors | Internet (Freesound – TBD) | Sets the storm mood, hides small sounds | Planned |
| 2 | Distant thunder | Ambience | Game state (random timer) | Whole game, every 30–60 s | Internet (Freesound – TBD) | Startles the player, breaks silence | Planned |
| 3 | Room tone per room (clock, pipes, drips) | Ambience | Enter area | Living room / kitchen / basement | Own recording | Player can tell the room by ear | Planned |
| 4 | Player footsteps – wood | Foley | Movement (animation event) | Wooden floors, stairs | Own recording | Tells the surface; louder when running | Planned |
| 5 | Player footsteps – carpet | Foley | Movement (animation event) | Bedrooms | Own recording | Quiet surface, safe to move on | Planned |
| 6 | Player footsteps – tile/concrete | Foley | Movement (animation event) | Kitchen, bathroom, basement | Own recording | Tells the surface | Planned |
| 7 | Floor creak | Foley | Movement (random on wood) | Hallway, upstairs | Own recording | Adds tension, can attract the creature | Planned |
| 8 | Door open / close | Foley | Key press (E) | All doors | Own recording | Interaction feedback | Planned |
| 9 | Drawer open / close | Foley | Key press (E) | Drawers, cupboards | Own recording | Interaction feedback while searching | Planned |
| 10 | Flashlight click | SFX | Key press (F) | Anytime | Own recording | Feedback for on/off | Planned |
| 11 | Flashlight flicker / low battery buzz | SFX | Game state (battery < 20%) | Anytime | AI (tool + prompt TBD) | Warns the player without UI | Planned |
| 12 | Battery pickup | SFX | Enter trigger | When picking up batteries | Internet (Pixabay – TBD) | Reward feedback | Planned |
| 13 | Fuse pickup chime | SFX | Enter trigger | When picking up a fuse | AI (tool + prompt TBD) | Reward, progress feedback | Planned |
| 14 | Fuse hint shimmer | SFX | Distance (3D) | Near a hidden fuse | AI (tool + prompt TBD) | Guides the player to fuses by ear | Planned |
| 15 | Fuse box electrical hum | SFX | Distance (3D loop) | Basement fuse box | Own recording / Internet – TBD | Sound compass to the goal | Planned |
| 16 | Fuse inserted + power surge | SFX | Key press (E) | At the fuse box | Internet (Freesound – TBD) | Progress feedback | Planned |
| 17 | Creature footsteps | SFX | Distance (3D) | When creature patrols | Own recording (processed) | Shows creature position & distance | Planned |
| 18 | Creature breathing / growl | Voice | Distance (3D) | When creature is near | Own recording (pitched down) | Warns the player to hide | Planned |
| 19 | Creature scream (chase start) | Voice | Game state (player spotted) | When chase begins | Own recording (processed) | Clear danger signal | Planned |
| 20 | Player heartbeat | SFX | Game state (creature near) | When creature is close | Internet (Pixabay – TBD) | Shows danger level, raises tension | Planned |
| 21 | Hiding (wardrobe door, cloth) | Foley | Key press (E) | Hiding spots | Own recording | Feedback for hiding | Planned |
| 22 | Tension drone | Music | Game state (creature near / chase) | During danger | AI – Suno, prompt TBD | Builds tension | Planned |
| 23 | Lights back on + ending music | Music | Game state (all fuses in) | Ending | AI – Suno, prompt TBD | Relief, end of the game | Planned |
| 24 | Menu hover / click | UI | UI click | Main & pause menu | Internet (Pixabay – TBD) | UI feedback | Planned |

**Category:** Ambience / Foley / SFX / UI / Music / Voice
**Trigger:** UI click · Distance (3D) · Enter area · Key press · Collision · Movement · Speed · Game state
**Source:** Own recording / Internet (link) / AI (tool + prompt)
**Status:** Planned / Implemented / Final

## 8. Credits & Licences

List every sound or asset we didn't make ourselves, with its link and licence.

| Asset | Author | Link | Licence |
|---|---|---|---|
| _None yet_ | | | |
