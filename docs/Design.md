# Distant Echoes • listening target

Soften only the recurring Act III background cries in Sea of Sorrow. Keep the original game and Abyss untouched. Preserve forced and scripted events, bosses, combat, stats, difficulty, infection, story, progression, saves, game assets and global audio and color settings.

## Current decision • 0.1.4

The regional configuration experiment ended in favor of one maritime mix. The six [Sea of Sorrow] entries remain independently adjustable. No base-game controls, layout switches or presets. The original 0.1.2 listening trial supported a quieter cry, 70% duration and 35% vibration. The chosen 20% frequency is the maritime trial rate. The saved 100% in the old Act III section was used for testing. These are candidate defaults pending play.

| Frequency | Duration | Sound | Shake | Image | Vibration |
|---:|---:|---:|---:|---:|---:|
| 20% | 70% | 30% | 25% | 50% | 35% |

Preserve local scaling. The cry and rumble share a recording. Image applies only where the native fade exists. Do not introduce missing effects, filter the recording or change the music mixer.

Use the previously defined [maritime map zones](https://github.com/NikichMods/SilksongResearch/blob/main/docs/WorldRumble.md#map-zones-and-local-overrides) PHARLOOM_BAY, KELP_FOREST, BAY_FORT and UNDERSEA. Bay_04 follows SWAMP. Exclude unknown zones. Keep native eligibility. Each new gap and scheduled start checks its zone. Allow the game to finish an existing wait and continue any active cry with its onset settings through crossfades. A crossing cannot retroactively reschedule the previous draw.

Quick test remains an opt-in listening aid only in these zones. It uses a five-second pause on the next eligible draw, preserves the native clip clock and resets on restart.
