# FINAL EXIT

Individual MOBILE DEV 002 brain game by Naz Aaron B. Ancheta (23-10715, BSIT 4A).

## Week 17 release candidate

Unity 6000.6.0f1; Android 1.0.17 (version code 17), ARM64, minimum API 26, landscape. Five-room puzzle loop, local profile/progress, instructions, credits, pause, retry and reset. No online account or cloud save.

Build source: `9fd0442` (credits attribution correction). Release tag and package verification are recorded after final readiness checks.

## Setup and controls

Open with Unity 6000.6.0f1 and Android Build Support, SDK/NDK/OpenJDK. Enabled scenes: MainMenuScene, LoadingScene, GameScene. Main Menu Play enters GameScene directly. Build Android using the enabled scenes.

Install the supplied APK on ARM64 Android 8 or later. Create a 2-20 character display name. Move using the four arrows, approach an answer door and tap CHOOSE. Wrong answers/timeouts cost lives. Pause/resume is restricted during memory phases. Retry resets the current run. RESET PROFILE deletes local saved name, best score and highest room.

## Verified evidence

Week 17 Editor release check: 28 functional checks PASS, including credits, full five-room completion, saved progress, loss/retry and profile reset; no runtime errors. Device/build verification remains recorded in the weekly package once complete.

Week 16 is completed and submitted; its package is preserved unchanged. Tag `week16`, commit `ebb2341919f22c44cd636bd4069e7ea9fa9ca608`. Reused results: door-overlap allocation count 20,000 to zero over 10,000 calls; matched Editor texture memory -5.88%, total memory -3.40%, main thread +0.48%, whole-frame GC +8.10%. No general speed-up claim.

## Credits and limitations

See `Documents/Week17_Asset_Attribution.txt`. Imported 2D Dungeon Pixel Art Tileset metadata verifies Zhivko Minchev/product 171343/version 1.0. This does not verify the separate gameplay background source/license. Blackspire and Brackeys assets, Unity template resources and TextMesh Pro are credited. Liberation Sans OFL notice is included in StreamingAssets.

Local PlayerPrefs are not encrypted or tamper-resistant; no cloud recovery. No audio, broad Android certification or external-participant usability validation is claimed. Week14's three tester records and original Week15 screenshots remain unavailable. Recovery files are preserved locally but excluded from Git.

AI assisted code review, optimization, testing/build automation and documentation. Reflections use student-provided words with grammar/formatting assistance only. Timed mock demonstration, original reflection/signature and independent live defense/E3 remain student/instructor activities.

RC build succeeded: zero errors, five warnings; APK SHA256 01d1bad9cfed9cb8d352c659375653ee680cb1b042c40c16f310d843aaf5d6e6; signature v2 verified. Student timed rehearsal and physical full-loop acceptance remain pending until confirmed.

## Week18 final artifact
Exact Week17 APK reused, SHA256 01d1bad9cfed9cb8d352c659375653ee680cb1b042c40c16f310d843aaf5d6e6. No new gameplay changes. Final tag week18. Student rehearsal, full device-loop acceptance, signature and live defense/E3 remain pending. See weekly package readiness records.

## Acceptance evidence update
Android student-performed checks now pass: four-direction movement, pause, five-room completion (1300 points), saved progress after reopening, Game Over and retry (Room1,3 lives,score0). Actual device screenshots and student confirmations recorded. Both reflections confirmed accurate by the student.

Originality declaration signature/date deferred by the student. No separate timed rehearsal duration was recorded; prior verified demonstrations are reused, without claiming the timed requirement complete. Classroom presentation, individual defense and E3 remain future student/instructor activities. Gameplay background source/license remains unverified. Historical Week14 participant records and Week15 original screenshots remain unavailable.
Original release tags and APK unchanged; see updated package manifests and verification records.
