# FINAL EXIT completion tracker

Updated: 2026-12-02, Asia/Manila. Student verified from previous submissions: Naz Aaron B. Ancheta, 23-10715, BSIT 4A.

Authority: `Submission_References/MAD2-Laboratory-Module-Week-13-18-Individual-Thematic-Mobile-Game-Weekly-Task-Submission.docx`.
Sequence: Week 16 must be verified and packaged before Week 17; Week 17 before Week 18.
No weekly submission is currently being represented as complete.

## Reference audit

| Activity | Status | Actual result / evidence | Next action |
|---|---|---|---|
| Inventory every supplied file | PASS | 89 files, 792,251,024 bytes; `.utmp/reference_audit/Reference_Inventory.csv`; all supplied images/PDFs decoded, archives CRC checked | Preserve originals |
| Official module | PASS | DOCX XML extracted; general rules and Week 16 requirements reviewed | Map remaining requirements |
| Classmate reference | PASS | ZIP CRC, directory, PDF content and cover layout inspected; format reference only | Do not reuse game-specific content |
| Previous weeks | PASS (audit) | Identity verified; Week 14 and 15 APK hashes identical; installed phone APK also matches | Historical gaps remain explicit |
| Tool availability | IN PROGRESS | Unity 6000.6.0f1 open; Python 3.13 and Android SDK located | Finish document-library access check |
| Android device | IN PROGRESS | Samsung SM-A3050, Android 9/API 28, 720x1560 portrait / 1560x720 landscape; user connected and unlocked it | Controlled profiling and final APK checks |

## Week 16 — SA6 and AS3

| Required activity | Status | Actual result / evidence | Commit / next action |
|---|---|---|---|
| Preserve baseline | PASS | Baseline capture and prior APKs present; originals unchanged | Starting commit `3a7100e` |
| Gameplay background optimization | PASS (source inspection) | Default max texture size is 1024; existing optimization retained | `3a7100e`; verify imported texture and build |
| Main Menu texture analysis | PASS | Unity confirms 1400x400 ETC2_RGBA8, normal compression, bilinear/clamp, no Android override; retained unchanged | `Documents/Week16_Development/Unity_Asset_Audit.json` |
| Door overlap allocation optimization | PASS | Unity GC.Alloc recorder: 20,000 to 0 allocations over 10,000 warmed calls; positive allocation control passed in both runs | `46cca63`; before/after CSVs in `Documents/Week16_Development/` |
| Baseline raw Profiler decoding | PASS | 2,000 retained frames decoded using installed Unity; full-session averages cannot be inferred | `.utmp/week16/before/Raw_Capture_Frames.csv` |
| Post-optimization profile | IN PROGRESS | Editor and Android automation prepared; interrupted/failed trial runs are not counted as PASS | Collect valid sustained captures |
| Regression | IN PROGRESS | 5/5 executed rectangle-overlap cases PASS; full gameplay runner in progress | Week 15 results retained separately as historical student reports |
| Android APK | NOT RUN | No newly built Week 16 APK | Build and verify size, signature, SHA256, identity |
| SA6 / AS3 PDFs and CSVs | NOT RUN | Reference audit underway | Generate from verified results |
| Reflection | IN PROGRESS | Student supplied own notes: CPU/texture risks; 2048-to-1024 background change; 4.5-to-1.7 MB; lower-resolution trade-off; Android verification remains a limitation at time of writing | Format faithful grammar-only revision as one-page PDF |
| Commit / push / week16 tag | NOT RUN | Existing local optimization commit preserved | Commit verified changes and release metadata |
| Verified ZIP | BLOCKED | Dependent on completed evidence, build and reflection | Do not label a partial archive submission-ready |

### Historical gaps and rejected measurements

- Week 14 PDF exports were not in the supplied folder (DOCX originals exist); three independent participant records are explicitly absent in the existing PT6 report.
- Original detailed Week 15 case descriptions and dedicated Week 15 gameplay/Console images remain unavailable; older Week 14 images and student-reported summaries are labeled as such. The old README identifies the Week 15 reflection as an AI-assisted draft, so its final student authorship is unverified.
- The initial .NET `GC.GetAllocatedBytesForCurrentThread` read returned zero despite allocations. That experiment is rejected; only the validated Unity `GC.Alloc` recorder results are used.
- Phone launch timing attempts that tapped before the Main Menu was visible failed. No timing result is claimed from those attempts; the corrected routine waits for the Play button to render.
- Unity startup forced an additional assembly reload after entering Play Mode, interrupting the first test runners. The runner now restarts after reload and restores the backed-up Editor profile.
- Device `stay_on_while_plugged_in` was temporarily changed from **0** to USB-on to prevent lock interruptions. **Restore to 0 after testing.**

## Week 17 — PT7

DEFERRED until Week 16 is complete. Required: integration and feature freeze, credits, repository hygiene, unique RC APK, clean-device run, technical documentation, user guide, evidence index, mock demonstration, student reflection, commit/tag and verified ZIP.

## Week 18 — PA2 and E3

DEFERRED until Week 17 is complete. Required: final build verification, report, user guide, evidence portfolio, presentation, originality declaration awaiting student signature, disclosure, student reflection, final commit/tag and verified ZIP. Live demonstration, defense and E3 are student/instructor-controlled and must not be marked complete without confirmation.

## Preservation and disclosure

- Pre-existing `.gitignore` modification adding `/Submission_References/` is preserved.
- Pre-existing untracked `Assets/Scripts/README.md`, its meta file and `ProfilerCaptures/` are preserved.
- No prior APK, reference, recovery scene or submission has been removed or overwritten.
- AI assistance in inspection, reference-code changes, automation and documentation must be disclosed. Student verification and understanding remain required.
- Reflection text, personal experiences, missing measurements and instructor outcomes must never be invented.

## Resumed execution update (authoritative over older process notes)
- HEAD f6c5155: landscape-only settings, version 1.0.16 / code 16 and Editor verification harness committed.
- Completed run: 25 gameplay checks PASS. Profiling produced 3,899 samples over 64.9968788 seconds. Original final FAIL is an overly strict >=65-second harness assertion; module minimum >=60 seconds is met. Original result preserved; subsequent reset check was not reached. Assertion corrected in source without repeating completed tests.
- First two frame counters are zero; exclude them. Remaining 3,897 samples average main thread 16.637 ms, total memory 2,067,511,929 bytes, texture 228,443,063 bytes. Editor overhead applies; original baseline scenario is unknown, so no controlled whole-game improvement claim.
- Required SA6, AS3 and student-authored reflection PDFs generated in Submission_Output/Week16_Submission. All four pages parsed/rendered and visually reviewed. Generation script .utmp/prepare_week16.py. Package remains IN PROGRESS.
- Unity Android build launched PID 24044, log .utmp/week16_build.log; expected APK .utmp/week16/build/FINAL_EXIT_Week16.apk. Check process/result before any new Unity launch. Build uses current working tree, including pre-existing dynamic TMP font changes; source commit alone does not describe that modification. Record working-tree hashes in build provenance.
- ADB reconnected successfully. No new device tests yet. Restore original stay-awake 0, accelerometer_rotation 1, user_rotation 0 after testing.
- Next: inspect Build_Result.txt, hash/signature/version verification, install and test Android, resolve remaining mandatory evidence gaps, update reports, then verify ZIP. Weeks 17/18 remain deferred.
Result: Succeeded
Errors: 0
Warnings: 5
Duration: 00:02:25.2851893
Build GUID: 928a7e25b9c44bac95ab4f2afac672ad
APK: C:\Users\Acer\Documents\Unity Projects\PEBSIT004_Prelim_Ancheta_FinalExit\.utmp\week16\build\FINAL_EXIT_Week16.apk
Unity: 6000.6.0f1
Version: 1.0.16
Version code: 16

Android verification completed: install -r SUCCESS; landscape menu screenshot verified; saved profile preserved. Three template-based launch checks PASS: 2.424, 2.379, 3.907 seconds (ADB/screenshot transport included; not engine-only loading). Idle Room 1 capture completed for 65 seconds; end-to-end capture 67.000335 seconds. PSS samples and real start/end screenshots staged under Evidence/Android. No FATAL EXCEPTION, NullReferenceException or ANR match in captured app log. Temporary phone settings restored to stay-awake 0, auto rotation 1, user rotation 0.
Remaining mandatory gap: original baseline scenario/settings are not sufficiently documented for same-condition full-session comparison. User asked in one batch for baseline procedure and missing historical records. Week16 ZIP not finalized; no Week17/18 started. Do not rerun completed functional tests or build. Existing reports must be updated with new device results before final packaging. Need review raw Android screenshots and final data, record source/tag accurately, finish archive checks after resolving comparison gap.

## Week16 completed and packaged (2026-12-03)
Matched profiling: baseline PASS 3895 samples/64.996s; optimized PASS 3880 samples/65.004s; no runtime errors; both profile-reset checks PASS. Mean texture memory -5.88%, total Editor memory -3.40%, main-thread duration +0.48%, whole-frame GC allocation +8.10%; no global CPU/GC improvement claimed. Controlled method allocation benefit remains 20000 to 0.
Release commit ebb2341919f22c44cd636bd4069e7ea9fa9ca608; annotated tag week16; remote main and dereferenced tag verified. APK 1.0.16/code16, 34048196 bytes, SHA256 965ef3907435c2e4754a908e99db334a932fe1941c6f08dda6edc0ab78b71505.
Verified output: C:/Users/Acer/Documents/FINAL_EXIT_Submissions/Week16_Submission.zip; 491688085 bytes; 55 entries; SHA256 871f29d7c536461db2637c148f4f6f7683a36038a7a28eb8c3f6d553b4b6573c. CRC, nonempty files, CSV structure, PNG decoding, APK integrity and signature, PDF rendering/readability passed. Separate Week16_Verification.json saved beside archive. Original references and failed-run records preserved. Prior-week gaps are disclosed (Week14 participants; Week15 original screenshots).
Week17 now authorized to proceed. Week18 remains deferred until Week17 package is complete.
