# Blackout

A short first-person horror game where the player is locked in a dark mansion and has to bring the power back to get out, guided mostly by what they hear.

## Team

| Name | Student No | GitHub | Role |
|------|------------|--------|------|
| Muhammed Can Ablay | 230404038 | [@Subm1ne](https://github.com/Subm1ne) | Solo developer: sound design & recording, Unity integration, level & gameplay |

**Engine:** Unity 6 (6000.6.12f1), Universal Render Pipeline

**Gameplay video:** [docs/blackout_gameplay.mp4](docs/blackout_gameplay.mp4) (2 min 58 s, headphones recommended)

---

## 1. Concept

During a storm, the power goes out in an old two-storey Victorian mansion. The front door runs on an electric lock, so the player is trapped inside with only a weak flashlight whose battery keeps draining. To open the door they must find three fuses hidden around the mansion and put them into the fuse box in the security room, next to the kitchen. Something else is moving in the house: the player can rarely see it, but they can always hear it, and has to listen to know when to hide and where to go.

## 2. Genre & Mood

- **Genre:** First-person horror / exploration
- **Mood:** Tense, lonely and uneasy. The player should feel that the house is alive and that silence is never fully safe. Relief comes only when the front door opens at the end.

## 3. Core Loop

Listen → explore a room with the flashlight → find a fuse (or batteries) → avoid the creature by hiding or staying still → bring the fuses to the fuse box in the security room → when all three are in, the lights come back and the front door unlocks, but the creature hears it and gets faster → run to the front door and leave

**Getting caught:** the player has 3 chances. After a catch they wake up in the entrance hall and keep their fuses, and the creature gets a little faster. The third catch ends the game.

**Screens:** main menu, short intro text, in-game display (goal, fuses, chances, battery, what E does), pause, settings (overall, music, effects and ambience volume, mouse speed), controls, game over, ending.

## 4. Controls

| Key | Action |
|-----|--------|
| WASD | Move |
| Mouse | Look around |
| Shift | Run (louder footsteps) |
| Ctrl | Crouch (quieter footsteps; the creature cannot hear you) |
| F | Flashlight on / off |
| E | Interact (doors, drawers, fuse box, front door, hide / leave a hiding spot). Doors swing away from the player |
| Walk over | Pick up fuses and batteries |
| Esc | Pause menu |

## 5. Scope

- **Size:** One mansion (20 rooms on two floors), about 10–15 minutes of play.
- **In the game:** Flashlight with battery, 3 fuses, 1 creature with simple patrol + chase behaviour, 21 hiding spots (wardrobes and curtains), 3 chances, one ending, menus and settings.
- **Not in the game:** Combat or weapons, inventory system beyond fuses/batteries, saving, multiple levels, cutscenes, dialogue trees, multiplayer.

## 6. Audio Vision

**What does the world sound like?**
A low wind hums outside, with distant thunder. Inside, the house is quiet but never silent: old wood creaks, a clock ticks, water runs in the pipes and a tap drips in the kitchen. Every room has its own ambience, so the player can tell where they are by ear. There is almost no music: low drones rise only when the creature is near, and real music plays only in the main menu, on the final run to the front door and after the escape.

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
| 1 | Wind hum outside | Ambience | Always on (2D loop) | Whole house, quiet, heard through the walls | Internet: [Mixkit, "Wind cold interior" (1172)](https://mixkit.co/free-sound-effects/wind/) | Sets the storm mood, the house never goes fully silent | Implemented |
| 2 | Distant thunder | Ambience | Game state (random timer) | Whole game, every 30–60 s | Internet: [Mixkit, "Distant thunder storm explosion" (1292)](https://mixkit.co/free-sound-effects/thunder/) | Startles the player, breaks silence | Implemented |
| 3 | Wall clock | Ambience | Distance (3D loop) | Grandfather clocks in the hall and the salon | Internet: [Mixkit, "Wall clock tick tock" (1060)](https://mixkit.co/free-sound-effects/clock/) | Player can tell the room by ear | Implemented |
| 4 | Muffled wind | Ambience | Enter area | Salon and parlor | Own recording (Muhammed Can Ablay) | Player can tell the room by ear | Implemented |
| 5 | Water in the pipes | Ambience | Distance (3D loop) | Kitchen wall | Internet: [BigSoundBank, "Water flow #3" (1219)](https://bigsoundbank.com/water-flow-3-s1219.html) | Player can tell the room by ear | Implemented |
| 6 | Dripping tap | Ambience | Distance (3D loop) | Kitchen sink | Own recording (Muhammed Can Ablay) | Leads to the kitchen by ear, breaks the silence | Implemented |
| 7 | Player footsteps – wood | Foley | Movement (distance walked) | Wooden floors, stairs | Own recording (Muhammed Can Ablay) | Tells the surface; louder when running | Implemented |
| 8 | Player footsteps – carpet | Foley | Movement (distance walked) | Bedrooms, rugs, corridor runner | Own recording (Muhammed Can Ablay) | Quiet surface, safe to move on | Implemented |
| 9 | Player footsteps – tile | Foley | Movement (distance walked) | Entrance hall, kitchen | Own recording (Muhammed Can Ablay) | Tells the surface | Implemented |
| 10 | Floor creak | Foley | Movement (random on wood) | Wooden floors | Internet: [BigSoundBank, "Squeaking parquet #1" (3051)](https://bigsoundbank.com/squeaking-parquet-1-s3051.html) | Adds tension, can attract the creature | Implemented |
| 11 | Door open | Foley | Key press (E) | All doors | Own recording (Muhammed Can Ablay) | Interaction feedback | Implemented |
| 12 | Door close | Foley | Key press (E) | All doors | Own recording (Muhammed Can Ablay) | Interaction feedback; the latch lands as the door shuts | Implemented |
| 13 | Drawer open | Foley | Key press (E) | Bedroom dressers | Own recording (Muhammed Can Ablay) | Interaction feedback while searching | Implemented |
| 14 | Drawer close | Foley | Key press (E) | Bedroom dressers | Own recording (Muhammed Can Ablay) | Interaction feedback while searching | Implemented |
| 15 | Wardrobe doors open | Foley | Key press (E) | Stepping into or out of a wardrobe | Own recording (Muhammed Can Ablay) | Feedback for hiding | Implemented |
| 16 | Wardrobe doors shut | Foley | Key press (E) | The doors closing behind the player | Own recording (Muhammed Can Ablay) | Feedback for hiding | Implemented |
| 17 | Curtain enter | Foley | Key press (E) | Hiding behind a curtain | Own recording (Muhammed Can Ablay) | Feedback for hiding | Implemented |
| 18 | Curtain exit | Foley | Key press (E) | Leaving a curtain | Own recording (Muhammed Can Ablay) | Feedback for hiding | Implemented |
| 19 | Flashlight click | SFX | Key press (F) | Anytime | Own recording (Muhammed Can Ablay) | Feedback for on/off | Implemented |
| 20 | Low battery buzz | SFX | Game state (battery < 20%) | Anytime | Internet: [Freesound, "Flickering Fluorescent Light with Background Hum" by kentspublicdomain (777053)](https://freesound.org/people/kentspublicdomain/sounds/777053/) | Warns the player without UI | Implemented |
| 21 | Battery pickup | SFX | Enter trigger | When picking up batteries | Own recording (Muhammed Can Ablay) | Reward feedback | Implemented |
| 22 | Fuse pickup | SFX | Enter trigger | When picking up a fuse | Own recording (Muhammed Can Ablay), same clip as the battery | Reward, progress feedback | Implemented |
| 23 | Fuse hint shimmer | SFX | Distance (3D loop) | Near a hidden fuse | Internet: [BigSoundBank, "Cluster Chimes #1" (2687)](https://bigsoundbank.com/cluster-chimes-1-s2687.html) | Guides the player to fuses by ear | Implemented |
| 24 | Fuse box electrical hum | SFX | Distance (3D loop) | Security room fuse box | Internet: [BigSoundBank, "Electric transformer #1" (0064)](https://bigsoundbank.com/electric-transformer-1-s0064.html) | Sound compass to the goal | Implemented |
| 25 | Fuse inserted | SFX | Key press (E) | At the fuse box | Own recording (Muhammed Can Ablay) | Progress feedback | Implemented |
| 26 | Power surge | SFX | Game state (all fuses in) | At the fuse box | Internet: [BigSoundBank, "Industrial switch #1" (3061)](https://bigsoundbank.com/industrial-switch-1-s3061.html) | The house comes back to life | Implemented |
| 27 | Creature footsteps | SFX | Distance (3D) | When the creature moves | Internet: [Mixkit, "Quest game heavy stomp v" (3049)](https://mixkit.co/free-sound-effects/stomp/) | Shows creature position & distance | Implemented |
| 28 | Creature breathing | Voice | Distance (3D loop) | Around the creature, faster in a chase | Own recording (Muhammed Can Ablay) | Warns the player to hide | Implemented |
| 29 | Creature growl | Voice | Distance (3D), random timer, game state | While the creature searches, and when it hears the player | Own recording (Muhammed Can Ablay) | Shows where the creature is and that it heard something | Implemented |
| 30 | Creature scream | Voice | Game state (player spotted) | It sees the player: it stops, roars for 1.5 seconds, then runs | Internet: [Mixkit, "Angry monster scream" (1963)](https://mixkit.co/free-sound-effects/scream/) | Tells the player to run | Implemented |
| 31 | Player heartbeat | SFX | Game state (creature near) | When the creature is close | Internet: [Mixkit, "Slow heartbeat" (494)](https://mixkit.co/free-sound-effects/heartbeat/) | Shows danger level, raises tension | Implemented |
| 32 | Caught sting | SFX | Game state (creature reaches the player) | When caught | Internet: [Mixkit, "Horror impact" (773)](https://mixkit.co/free-sound-effects/impact/) | Shock, marks the lost chance | Implemented |
| 33 | Front door locked | SFX | Key press (E) | Entrance hall, before the power is back | Own recording (Muhammed Can Ablay) | Says why the player cannot leave | Implemented |
| 34 | Front door unlocks | SFX | Game state (all fuses in) | Entrance hall | Internet: [BigSoundBank, "Barn lock, unlocking" (1539)](https://bigsoundbank.com/barn-lock-unlocking-s1539.html) | Heard across the hall, points to the way out | Implemented |
| 35 | Front door opens | SFX | Key press (E) | Entrance hall | Internet: [Mixkit, "Creaking door open and close" (199)](https://mixkit.co/free-sound-effects/door/) | The way out | Implemented |
| 36 | Menu music | Music | Game state (main menu) | Main menu and intro text | Internet: [Kevin MacLeod, "SCP-x5x (Outer Thoughts)"](https://incompetech.com/music/royalty-free/index.html?isrc=USUAN2000011) | Sets the mood before the game starts | Implemented |
| 37 | Tension drone | Music | Game state (creature near / chase) | During danger, until the power is back | Internet: [Kevin MacLeod, "SCP-x2x (Unseen Presence)"](https://incompetech.com/music/royalty-free/index.html?isrc=USUAN2000008) | Builds tension | Implemented |
| 38 | Final run music | Music | Game state (all fuses in) | From the lights coming back until the front door | Internet: [Kevin MacLeod, "Chase Pulse"](https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1100383) | Pushes the player to run | Implemented |
| 39 | Escape music | Music | Game state (front door opened) | Ending | Internet: [Kevin MacLeod, "Bittersweet"](https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1700004) | Relief, end of the game | Implemented |
| 40 | Menu click | UI | UI click | All menus | Own recording (Muhammed Can Ablay) | UI feedback | Implemented |
| 41 | Menu hover | UI | UI hover | All menus | Own recording (Muhammed Can Ablay) | UI feedback | Implemented |

**Category:** Ambience / Foley / SFX / UI / Music / Voice
**Trigger:** UI click · Distance (3D) · Enter area · Key press · Collision · Movement · Speed · Game state
**Source:** Own recording / Internet (link) / AI (tool + prompt)
**Status:** Planned / Implemented / Final

**Own recordings** were made with a phone, then cut, cleaned of background noise and levelled to −1 dB. Extra processing:
- **Door open:** one take, only trimmed, cleaned and limited.
- **Door close:** two takes of the same door. The creak comes from a quiet take with the low hum filtered out, slowed down a little; the shut comes from an earlier take.
- **Creature growl and breathing:** my own voice, pitched down; the breathing has its peaks limited so it stays above the wind; the growls also have an octave-down layer, distortion and a short room.
- **Muffled wind:** wind recorded outside, low-passed and smeared with a reverb so it sounds heard through the walls, then crossfaded into a loop.
- **Dripping tap:** the recorded drops placed at uneven times, so the loop does not sound like a clock.
- **Menu click and hover:** the press and the release of one button.

**Internet sounds** were converted to 48 kHz 16-bit WAV, cut and levelled to −1 dB. Extra processing:
- **Wind hum:** the take forwards, then backwards, crossfaded into a 44-second loop.
- **Thunder:** two clips from one file, the whole strike and its far rolling end.
- **Wall clock:** hiss removed, 20 ticks looped, with the reverb of a big hall.
- **Water in the pipes:** high end and splashes taken down, so it sounds like it runs inside the wall.
- **Floor creak:** one creak turned into three by changing pitch and length.
- **Low battery buzz:** low rumble removed.
- **Fuse hint:** a calm 20-second part of the chimes, softened with a reverb.
- **Fuse box hum:** a very quiet recording raised and looped on the mains tone.
- **Front door unlocks:** only the end of the file, where the bolt gives way. It plays 1.5 seconds after the power surge and carries far, because the fuse box is 19 metres away.
- **Creature footsteps:** one stomp turned into four by changing pitch and tone; the middle range is raised so small speakers can play it.
- **Heartbeat:** slight distortion, so it is also heard on laptop speakers.
- **Front door opens:** only the opening half of the file, slowed down for a heavier door.
- **Music (CC BY 4.0, changed):** all four tracks are shortened, the first three into loops. In "Chase Pulse" the bass is also lowered.

## 8. Unity Setup

Open `Assets/Scenes/Mansion.unity`. Every sound has an empty slot; drag the clip into the field below. For doors, drawers and hiding spots, select all of them in the Hierarchy first, then drag the clip once. A missing clip never breaks the game.

| # | Sound | Object in the scene | Field |
|---|---|---|---|
| 1 | Wind hum outside | `Game/Audio_Wind` | AudioClip (stereo loop) |
| 2 | Thunder | `Game` → Thunder | Clips (several; the lightning flash comes first) |
| 3 | Wall clock | `Gameplay/Audio_Clock_Hall`, `Audio_Clock_Salon` (3D) | AudioClip (loop) |
| 4 | Muffled wind | `Gameplay/Room_Salon` → `Audio_Room_Salon` (level: RoomAmbience → Volume) | AudioClip (stereo loop) |
| 5 | Water in the pipes | `Gameplay/Audio_Pipes` (3D) | AudioClip (loop) |
| 6 | Dripping tap | `Gameplay/Drip/Audio_Drip` (3D) | AudioClip (loop) |
| 7–9 | Player footsteps | `Player` → Footsteps | Wood / Carpet / Tile (several each) |
| 10 | Floor creak | `Player` → Footsteps | Creaks |
| 11–12 | Door | `Gameplay/Doors/Door_*` (28) → Door | Open Clip / Close Clip |
| 13–14 | Drawer | `Drawer_1` to `Drawer_9` (search "Drawer_") → Door | Open Clip / Close Clip |
| 15–18 | Hiding | `Curtain_*` and `Wardrobe_*` (21, search "t:HidingSpot") → HidingSpot | Enter Clip / Exit Clip, for wardrobes also Shut Clip |
| 19 | Flashlight click | `Player/View/Audio_FlashlightClick` | AudioClip |
| 20 | Low battery buzz | `Player/View/Audio_FlashlightBuzz` | AudioClip (loop) |
| 21 | Battery pickup | `Gameplay/Battery_*/Audio_Pickup` | AudioClip |
| 22 | Fuse pickup | `Gameplay/Fuse_*/Audio_Pickup` | AudioClip |
| 23 | Fuse hint | `Gameplay/Fuse_*/Audio_Hint` | AudioClip (loop) |
| 24 | Fuse box hum | `Gameplay/FuseBoxAudio/Audio_Hum` | AudioClip (loop) |
| 25–26 | Fuse inserted, power surge | `Gameplay/FuseBoxAudio/Audio_Insert`, `Audio_Surge` | AudioClip |
| 27 | Creature footsteps | `Creature` → CreatureAudio | Step Clips |
| 28 | Creature breathing | `Creature/Audio_CreatureBreath` | AudioClip (loop) |
| 29–30 | Creature growl, scream | `Creature` → CreatureAudio | Growls / Scream |
| 31 | Heartbeat | `Game/Audio_Heartbeat` | AudioClip (loop) |
| 32 | Caught sting | `Game/Audio_Caught` | AudioClip |
| 33–35 | Front door | `Gameplay/FrontDoor` → FrontDoor | Locked Clip / Unlock Clip / Open Clip |
| 36 | Menu music | `Game/Audio_MenuMusic` | AudioClip (loop) |
| 37 | Tension drone | `Game/Audio_Tension` | AudioClip (loop) |
| 38 | Final run music | `Game/Audio_EndingMusic` | AudioClip (loop) |
| 39 | Escape music | `Game/Audio_WinMusic` | AudioClip |
| 40 | Menu click | `Game/Audio_UIClick` | AudioClip |
| 41 | Menu hover | `Game` → Menu | Hover Clip |

**Mixer:** `Assets/Audio/Main.mixer` with Music, SFX and Ambience groups. Every AudioSource is routed to one of them, and the settings screen moves the three group volumes. Sounds in the world are 3D; wind, thunder, heartbeat, the caught sting, music and UI are 2D.

**Distance:** every world sound has its own rolloff curve: full level close by, about half with every doubling of the distance, silent at its limit.

| Sound | Full level up to | Silent at |
|---|---|---|
| Creature breathing | 3 m | 18 m |
| Creature footsteps | 4.5 m | 32 m |
| Creature growl and scream | 7 m | 45 m |
| Fuse box hum | 1.5 m | 16 m |
| Fuse hint | 2 m | 14 m |
| Clock | 3 m | 18 m |
| Dripping tap / pipes | 1.5 m / 2 m | 12 m / 13 m |
| Doors | 2 m | 22 m |
| Drawers, hiding spots | 1.5 m | 12 m |
| Front door | 10 m | 45 m |

**Walls:** `Muffle.cs` draws a line from the player to each playing 3D sound. One wall halves the volume and cuts the treble with a low-pass filter. A floor or a second wall takes away more, a closed door less, so the player can hear whether the creature is in the same room. The front door is left out, because its unlocking has to be heard from the fuse box.

**Variation:** footsteps, creaks, thunder, creature steps and growls pick a random clip (never the same one twice in a row) and a random pitch. Footsteps are quieter when crouching or on carpet and louder when running.

**Creature model:** the Creep from the Asset Store, with its own idle, walk and fast-walk animations blended by speed in `Assets/Animation/Creature.controller`.

## 9. Credits & Licences

List every sound or asset we didn't make ourselves, with its link and licence.

| Asset | Author | Link | Licence |
|---|---|---|---|
| Sounds 1, 2, 3, 27, 30, 31, 32 and 35 in the sound list | Mixkit | https://mixkit.co/free-sound-effects/ | [Mixkit Sound Effects Free License](https://mixkit.co/license/#sfxFree) |
| Sounds 5, 10, 23, 24, 26 and 34 in the sound list | BigSoundBank | https://bigsoundbank.com | CC0 |
| Sound 20 in the sound list | kentspublicdomain | https://freesound.org/people/kentspublicdomain/sounds/777053/ | CC0 |
| Music 36–39: "SCP-x5x (Outer Thoughts)", "SCP-x2x (Unseen Presence)", "Chase Pulse", "Bittersweet" | Kevin MacLeod | https://incompetech.com | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| Mansion building, garden, curtains, fireplaces | Muhammed Can Ablay | Own work, reused from my earlier project [RobNight](https://github.com/Subm1ne/RobNight) | Own work |
| Mansion furniture, ornaments and textures | Poly Haven | https://polyhaven.com | CC0 |
| IM FELL English SC (titles) | Igino Marini | https://fonts.google.com/specimen/IM+Fell+English+SC | SIL Open Font License 1.1 |
| Old Standard (text) | The Old Standard Project Authors | https://fonts.google.com/specimen/Old+Standard+TT | SIL Open Font License 1.1 |
| Wasteland Cabin (furniture) | Asset Store publisher | https://assetstore.unity.com/packages/slug/94865 | Free, Standard Unity Asset Store EULA |
| Abandoned Asylum (doors, windows, bath, beds, shelves, lamps, wall and tile textures) | Asset Store publisher | https://assetstore.unity.com/packages/slug/49137 | Free, Standard Unity Asset Store EULA |
| Creep Horror Creature (creature model and animations) | Asset Store publisher | https://assetstore.unity.com/packages/slug/244853 | Free, Standard Unity Asset Store EULA |
| Sockets and Fuse Box Pack (fuse box) | Asset Store publisher | https://assetstore.unity.com/packages/slug/148620 | Free, Standard Unity Asset Store EULA |
| CultureSeoulStation284 (wallpaper and dark wood textures) | Asset Store publisher | https://assetstore.unity.com/packages/slug/302333 | Free, Standard Unity Asset Store EULA |
