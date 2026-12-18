# ALS-Unity

**A third-person locomotion system for Unity 6, inspired by the Advanced Locomotion System.**

[![Unity 6.7 LTS](https://img.shields.io/badge/Unity-6.7%20LTS-black?logo=unity)](https://unity.com/releases/editor/archive)
[![URP](https://img.shields.io/badge/Render%20Pipeline-URP-blue)](https://docs.unity3d.com/Manual/urp/urp-introduction.html)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

<table>
  <tr>
    <td align="center"><img src="Docs/media/locomotion.gif" alt="Walk, run and sprint" width="280"><br><sub>Walk, run, sprint</sub></td>
    <td align="center"><img src="Docs/media/mantle.gif" alt="Mantling a 1.5 m ledge" width="280"><br><sub>Mantle</sub></td>
    <td align="center"><img src="Docs/media/ragdoll.gif" alt="Ragdoll and get-up" width="280"><br><sub>Ragdoll and get-up</sub></td>
  </tr>
</table>

ALS-Unity brings the feel of [ALS-Community](https://github.com/PanicPetal/ALS-Community) (Advanced Locomotion
System V4 for Unreal Engine) to Unity. Movement, rotation, camera, mantle and animation logic were rewritten in C#
after studying the ALS-Community source. No Unreal content is used, and the project is not affiliated with ALS or
Epic Games.

## Features

| | |
|---|---|
| **Gaits and stances** | Walk, run, sprint and crouch with ALS-style movement curves |
| **Rotation modes** | Looking direction, velocity direction and aiming, with turn in place |
| **Animation** | Speed-matched locomotion with foot IK on slopes, stairs and uneven ground |
| **Air and landing** | Jump, fall and land, with a breakfall roll or ragdoll on hard landings |
| **Mantle** | Low and high ledge climbs, plus an in-air ledge grab |
| **Ragdoll** | Physics ragdoll with get-up animations from front and back |
| **Camera** | Third-person camera with shoulder switching and wall collision |
| **Test scene** | Ramps, stairs, mantle blocks, a crouch tunnel, uneven ground and drop platforms |

## Getting started

You need **Unity 6.7 LTS (6000.7.0f1)** and [Git LFS](https://git-lfs.com); the models and media are stored
with LFS.

```bash
git lfs install
git clone https://github.com/schyro/ALS-Unity.git
```

1. Add the cloned folder in Unity Hub and open it with 6000.7.0f1.
2. Open `Assets/ALS/Scenes/ALS_TestScene.unity` and press **Play**.

The on-screen panel lists the controls; `F1` hides it.

## Controls

| Action | Keyboard / mouse | Gamepad |
|---|---|---|
| Move | `W A S D` | Left stick |
| Camera | Mouse | Right stick |
| Jump / mantle / get up | `Space` | A |
| Sprint (hold) | `Left Shift` | Left stick press |
| Toggle walk / run | `Left Ctrl` | D-pad down |
| Crouch (double tap: roll) | `C` or `Left Alt` | B |
| Roll | `Q` | X |
| Ragdoll on / off | `X` | Y |
| Aim (hold) | Right mouse button | Left trigger |
| Rotation mode | `1` / `2` | D-pad left / right |
| Switch shoulder | `V` | Right stick press |
| Reset | `R` | Select |

`F1` toggles the on-screen panels and `Esc` releases the mouse.

## Using it in your own project

Everything lives in `Assets/ALS`, and it only needs the **Universal Render Pipeline** and the **Input System**
packages. Input actions are created in code, so there is no input asset to copy.

1. Copy the `Assets/ALS` folder, with its `.meta` files, into your project's `Assets` folder.
2. Drop `Assets/ALS/Prefabs/ALSCharacter.prefab` into a scene, or open the test scene to see it set up.

The code compiles into two assemblies: `com.schyro.als` for runtime code (namespace `ALSUnity`) and
`com.schyro.als.editor` for the editor builders. Reference `com.schyro.als` from your own assembly definitions to
use the character from code.

## How it is built

The scene, character prefab and Animator Controller are generated from code, so they stay reproducible. After
changing a builder or an import setting, regenerate them from the **ALS** menu:

- **ALS > Rebuild Everything** runs every step in order.
- **ALS > Build Steps** runs a single step.

```
Assets/ALS/
  Scripts/Runtime   Character, animation, mantle, ragdoll, camera, input and HUD (com.schyro.als)
  Scripts/Editor    Model import, Animator, prefab and scene builders (com.schyro.als.editor)
  Art               CC0 character, animations, materials and shaders
  Animation         Generated Animator Controller
  Prefabs           ALSCharacter prefab
  Scenes            ALS_TestScene
Tools/blender       Blender scripts used to convert and prepare the animation clips
```

## Known limitations

- Single player only. There is no AI, overlay states (weapons, items), first-person camera or footstep effects.
- The animations come from CC0 libraries rather than the original ALS set. Backward clips are the forward clips
  played in reverse, and leaning and the landing dip are procedural.
- Foot IK is basic (no foot locking), so some crouch and side-step clips slide slightly.
- The high mantle is a jump followed by a climb clip, without hand IK.
- Entering ragdoll right after the character has been teleported can fling the body; a fix is planned.
- Standalone builds have not been tested yet.

## License and credits

- **Code:** MIT, see [LICENSE](LICENSE). Parts adapted from ALS-Community are listed in
  [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
- **Character and animations:** Quaternius *Universal Animation Library 1 / 2* and Mesh2Motion, all CC0 1.0. The
  sources are listed in the same notices file.
- The Unreal content of ALS-Community is under the Unreal Engine license and is not part of this project.
