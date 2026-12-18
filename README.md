<div align="center">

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

</div>

ALS-Unity brings the feel of [ALS-Community](https://github.com/PanicPetal/ALS-Community) (Advanced Locomotion
System V4 for Unreal Engine) to Unity. Movement, rotation, camera, mantle and animation logic were rewritten in C#
after studying the ALS-Community source. No Unreal content is used, and the project is not affiliated with ALS or
Epic Games.

## Features

| | |
|---|---|
| **Gaits and stances** | Walk, run, sprint and crouch, with spring-smoothed starts, stops and turns |
| **Locomotion profiles** | Swap a profile asset to change the feel; Responsive, Grounded and Heavy are included |
| **Rotation modes** | Looking direction, velocity direction and aiming, with turn in place |
| **Animation** | Speed-matched locomotion with foot IK on slopes, stairs and uneven ground, and stops that land on a planted foot |
| **Optional modules** | Foot locking, orientation warping and secondary motion (banking, sway, breathing) as separate components |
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

The controls are listed on screen while you play; `F1` hides the panels and `Esc` releases the mouse.

## Using it in your own project

Everything lives in `Assets/ALS`, and it only needs the **Universal Render Pipeline** and the **Input System**
packages. Input actions are created in code, so there is no input asset to set up.

1. Download `ALS-Unity-<version>.unitypackage` from the [latest release](https://github.com/schyro/ALS-Unity/releases/latest).
2. In your project, choose **Assets > Import Package > Custom Package** and import it.
3. Drop `Assets/ALS/Prefabs/ALSCharacter.prefab` into a scene, or open `Assets/ALS/Scenes/ALS_TestScene.unity` to
   see it set up.

The code compiles into the `com.schyro.als` assembly (namespace `ALSUnity`). Reference it from your own assembly
definitions to use the character from code.

### Tuning the feel

- **Movement:** assign a profile from `Assets/ALS/Settings/Locomotion` to the **Profile** field of `ALSCharacter`,
  or create your own with **Assets > Create > ALS > Locomotion Profile**. Profiles set gait speeds, how many
  seconds it takes to speed up and to stop, and how quickly the body turns. They are assets, so changes made in
  Play Mode are kept.
- **Modules:** the prefab carries `ALSFootLock`, `ALSOrientationWarp` and `ALSSecondaryMotion`. Each one is
  optional: disable or remove it to turn the feature off, and use its fields to scale it.

| Module | What it does |
|---|---|
| `ALSFootLock` | Keeps a planted foot where it touched the ground during stops, starts and turns in place |
| `ALSOrientationWarp` | Turns the hips and legs toward the actual movement direction between the directional clips |
| `ALSSecondaryMotion` | Banking into turns, a springy sway when speeding up or stopping, head and chest leading into turns, breathing |

## Project layout

```
Assets/ALS/
  Scripts/Runtime   Character, animation, mantle, ragdoll, camera, input and HUD (com.schyro.als)
  Art               CC0 character, animations, materials and shaders
  Animation         ALSCharacter Animator Controller
  Prefabs           ALSCharacter prefab
  Scenes            ALS_TestScene
  Settings          Locomotion profiles and the post-processing volume profile of the test scene
Tools/blender       Blender scripts used to convert and prepare the animation clips
Tools/build_unitypackage.py
                    Packs Assets/ALS into a .unitypackage without Unity
```

## Releasing

Pushing a version tag publishes a release. The [Release workflow](.github/workflows/release.yml) builds
`ALS-Unity-<tag>.unitypackage` from `Assets/ALS` and attaches it to a GitHub Release:

```bash
git tag v0.1.0
git push origin v0.1.0
```

## Known limitations

- Single player only. There is no AI, overlay states (weapons, items), first-person camera or footstep effects.
- The animations come from CC0 libraries rather than the original ALS set. Backward clips are the forward clips
  played in reverse, and leaning and the landing dip are procedural.
- There are no start, stop or pivot clips; stops end the current stride and blend to idle from a planted foot.
- Some crouch and side-step clips still slide slightly while moving.
- The high mantle is a jump followed by a climb clip, without hand IK.
- Entering ragdoll right after the character has been teleported can fling the body; a fix is planned.
- Standalone builds have not been tested yet.

## License and credits

- **Code:** MIT, see [LICENSE](LICENSE). Parts adapted from ALS-Community are listed in
  [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
- **Character and animations:** Quaternius *Universal Animation Library 1 / 2* and Mesh2Motion, all CC0 1.0. The
  sources are listed in the same notices file.
- The Unreal content of ALS-Community is under the Unreal Engine license and is not part of this project.
