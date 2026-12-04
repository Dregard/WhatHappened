# Tutorials

## Wiring
- `Assets/Game/Tutorial/Triggers/TutorialsData.asset` lists tutorials: `Id` (saved completion key), prefab, trigger config. Entries: `FirstSearch` (level-start trigger, level 1), `Photo` (booster-unlock FreezeTimer), `Hint` (booster-unlock Compass); trigger assets sit beside it.
- `Assets/Game/Tutorial/Triggers/TutorialSystem.cs` queues activated tutorials in activation order, skips ids completed in `Assets/Game/Tutorial/TutorialProfileController.cs` (profile key `Tutorials`), shows one at a time after `LevelsManager.CheckTutorial` (called after unlock windows close), saves the profile on completion and destroys the running tutorial on level unload (unfinished stays unsaved).
- `Assets/Game/Tutorial/Triggers/BoosterUnlockTutorialTriggerController.cs` fires on `BoosterUnlocked` and at every level start for boosters already unlocked, so old saves get unfinished tutorials.

## Guided tutorials
- `Assets/Game/Tutorial/Guided/GuidedTutorialController.cs` waits invisibly until no window is open and the target action is available, then grants one unit via `BoosterSystem.Add` if stock is 0 (booster tutorials), shows `Assets/Game/Tutorial/Guided/TutorialOverlay.cs` and completes only on success.
- Overlay: nested canvas above the HUD with a blocker whose `ICanvasRaycastFilter` passes taps only inside the live target rect and the pause button rect; finger uses the hint finger sprite from `CompassBooster.FingerPresentation`.
- Guide fingers (tutorial overlay and the level start finger) are drawn at `AnomalyHintData.GuideScale` (1.5x) of the authored size. The start finger is the `Finger` child of the `Ready` button in `Assets/Game/Anomalies/AnomalySearch.prefab`, driven by `AnomalySearchView`: hidden, appears after `AnomalyPresentationData.StartFingerDelay` (5 real seconds), hidden for good after the start tap, cancelled on view disable.
- Search: random unfound stage-0 anomaly, `AnomalySearchSystem.RestrictedAnomalyId` limits finding; completes on `Found`. Photo/Hint complete on `BoosterUsed` of their kind (rejected taps do not).
- Photo tutorial target is the live HUD thumbnail (`PhotoThumbnailRect`) and counts as available only while it is displayed (after the start photo sequence). The thumbnail is not a child of `AnomalySearchView`, so `Assets/Game/Anomalies/PhotoThumbnailTap.cs` on the clone forwards its tap to the view's `RequestPhoto` gate (started, not paused/photographing/open) and on to the regular `HudModelProcessor` booster path.
- Messages and plate area are serialized on the prefabs in `Assets/Game/Tutorial/Guided/`.

## Verification state
- Compiles; asset references checked in Editor. Runtime behavior requires manual Play Mode check.
