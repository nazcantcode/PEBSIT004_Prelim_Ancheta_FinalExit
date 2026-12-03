# FINAL EXIT

A single-player Android brain game built with Unity. Solve logic, memory and observation puzzles across five rooms by moving to an answer door and pressing **CHOOSE**.

**Developer:** Naz Aaron B. Ancheta | 23-10715 | BSIT 4A  
**Course:** MOBILE DEV 002, University of La Salette, Inc.  
**Theme:** Board Games or Brain Games

## Repository and releases

- [GitHub repository](https://github.com/nazcantcode/PEBSIT004_Prelim_Ancheta_FinalExit)
- [Week 17 source](https://github.com/nazcantcode/PEBSIT004_Prelim_Ancheta_FinalExit/tree/week17): `c0cb4cf5b67b654c838e23fbdad3a7e03d31ec7c`
- [Week 18 source](https://github.com/nazcantcode/PEBSIT004_Prelim_Ancheta_FinalExit/tree/week18): `3a9096dadb2a9c10c6998db7a90673fa9df52bb5`
- [Acceptance documentation](https://github.com/nazcantcode/PEBSIT004_Prelim_Ancheta_FinalExit/commit/277202b1770c9d853ebcb5aab3f21220f181dd13)

Week 18 reuses the verified Week 17 APK without gameplay changes. Weekly ZIPs contain the APK, documents, evidence and repository links, **not a complete Unity source checkout**. Reviewers need repository access to inspect or clone the source. Tags preserve release snapshots; later documentation updates are on `main`.

## Requirements and installation

| Item | Requirement |
|---|---|
| Unity Editor | 6000.6.0f1 (Unity 6.6) |
| Build modules | Android Build Support, SDK/NDK Tools, OpenJDK |
| Device | ARM64 Android 8 / API 26 or later |
| Orientation | Landscape |
| APK version | 1.0.17, version code 17 |
| Verified build | IL2CPP, ARM64, target API 36 |

Install `FINAL_EXIT_Week17_RC.apk` from the submission package. Allow installation from the file manager used to open it, launch the game and create a display name. Uninstalling or clearing app data removes local progress.

APK: 34,053,483 bytes; v2 signature verified; build succeeded with zero errors and five warnings.

SHA256:

```text
01d1bad9cfed9cb8d352c659375653ee680cb1b042c40c16f310d843aaf5d6e6
```

## Open and build

```sh
 git clone https://github.com/nazcantcode/PEBSIT004_Prelim_Ancheta_FinalExit.git
```

1. Add the cloned folder to Unity Hub and open with Unity 6000.6.0f1.
2. Allow package resolution and asset import to finish.
3. Select Android in Build Profiles, retaining IL2CPP, ARM64 and landscape settings.
4. Keep enabled scenes in order: MainMenuScene, LoadingScene, GameScene.
5. Build to a new APK filename. The menu Play action enters GameScene directly; LoadingScene is configured but not used by that action.

Editor-only utilities are in `Assets/Editor`. `FinalExitVerification.BuildAndroid` accepts `-finalExitApk` and `-finalExitOutput` and refuses to overwrite an existing APK. Verification utilities are not runtime gameplay scripts.

## Controls and gameplay

- Create a display name of 2-20 letters, digits or spaces; avoid sensitive information.
- Open **How To Play** for instructions or **Credits** for attribution.
- Move with the four arrows, approach an answer door, then press **CHOOSE**.
- Correct answers above 15 seconds award 200 points; at 15 seconds or below, 100. Wrong answers and timeouts cost a life.
- Pause/Resume freezes and continues the timer. Pause is intentionally restricted during memory/observation phases.
- Complete all five rooms to reach Game Clear. Losing all lives opens Game Over; Retry starts a new run.
- Main Menu shows saved progress. **RESET PROFILE** deletes the saved name, best score and highest room.

## Architecture and data

| Script | Responsibility |
|---|---|
| GameManager.cs | Rooms, puzzles, score, lives, timer, transitions and game states |
| PlayerMovement.cs | Movement, boundaries, door overlap and answer selection |
| MainMenuManager.cs | Navigation, instructions, credits, exit and profile reset |
| PlayerProfileUI.cs | Profile form and validation feedback |
| PlayerProfileManager.cs | Local profile and progress persistence |

PlayerPrefs stores `FE_PlayerName`, `FE_BestScore` and `FE_HighestRoom`. Best score/highest room retain maximum values. There is no account authentication or cloud save. Local data is not encrypted or tamper-resistant. Gameplay works offline; this does not assert that all bundled engine components lack network capability.

## Verification and optimization

- **Editor:** 28 release checks passed, including credits, all five rooms, persistence/reset, pause, loss and retry; no runtime errors during that run.
- **Android:** Samsung SM-A3050, Android 9/API 28. Installation and clean launch succeeded. Student-performed movement, pause, full completion (score 1,300), exit/reopen persistence, Game Over and retry passed. Actual screenshots and student confirmations are in `Evidence/Android_Acceptance` in updated packages.
- **Allocation:** reusable door-overlap buffers reduced native allocation counts from 20,000 to zero over 10,000 warmed calls. Positive controls and five overlap cases passed.
- **Texture:** historical Inspector storage decreased from 4.5 MB to 1.7 MB after Max Size 2048 to 1024: approximately 62.22%, using rounded values. Lower background resolution is the trade-off.
- **Matched Editor profiles:** texture memory -5.88%, total memory -3.40%, main-thread time +0.48%, whole-frame GC allocation +8.10%. One run per condition; no statistically established or general CPU/GC speed-up is claimed.

Week 16 is submitted and unchanged. Verified results are reused where relevant.

## Submission packages

Local output: `C:\Users\Acer\Documents\FINAL_EXIT_Submissions`

- `Week17_Submission.zip`: PT7, technical documentation, user guide, confirmed reflection, APK, CSVs, screenshots and supporting evidence.
- `Week18_Submission.zip`: PA2, reused documentation/APK/evidence, confirmed reflection, PPTX/PDF presentation and originality declaration awaiting signature.

Each package includes a SHA256 manifest; verification JSON files accompany the ZIPs. Previous ZIP versions are retained as backups. Unity caches, private profile backups and recovery scenes are excluded from submissions.

## Credits and licensing

See [asset verification](Documents/Week17_Asset_Attribution.txt) and in-game Credits.

- Blackspire: Medieval pixel art asset FREE.
- Brackeys: Free 2D Mega Pack.
- Zhivko Minchev: 2D Dungeon Pixel Art Tileset, product 171343, version 1.0. Local AssetOrigin metadata matches the listing; this does not verify the separate gameplay background source.
- Unity template resources and TextMesh Pro.
- Liberation Sans: Red Hat, SIL OFL 1.1; notice included in `Assets/StreamingAssets/LiberationSans-License.txt`.

Third-party assets retain their respective terms. No blanket redistribution license is asserted for the repository. The source/license of `Assets/Sprites/bg room.png` remains unverified and disclosed.

## Known limitations and student activities

- Broad Android compatibility is not established; no audio or cloud recovery.
- No separate timed mock-rehearsal duration was recorded. Prior demonstrations are reused without claiming the timed requirement complete.
- Week 14 participant records and original Week 15 screenshots remain unavailable.
- Both reflections were confirmed accurate. The originality declaration still requires the student's signature/date, deferred at their request.
- Classroom presentation, individual defense and E3 remain student/instructor activities, not completed in advance.

ChatGPT/Codex assisted troubleshooting, implementation, optimization, automated testing/builds and documentation. Reflection observations came from the student; AI assistance was limited to grammar/formatting. The student must understand and independently defend the implementation.
