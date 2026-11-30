# Release — the entitlement check

**Status:** now · flow · updated 2026-11-30 — before the 6 Dec build: a reusable entitlement check in
`_Modules/XR` (Meta Platform), dropped into `Game.unity`. The app quits if the user does not own it.

**Related:** [plans board](../README.md) · [release](../../design/release.md)

## Goal

Meet Meta's VRC.Quest.Security.1: within 10 s of launch the app checks that the user is entitled to
it, and quits if not, so a copied APK does not run. Built once in the modules submodule, so the
next game reuses it by dropping in one prefab.

## Where we are

- `MetaPlatformClient` (`Assets/_Modules/XR/Scripts/MetaPlatform/`) wraps `Core.AsyncInitialize`
  and two user fetches. **It is in no scene or prefab of this game**, so the platform is never
  initialised today.
- The app id is set (`Assets/Resources/OculusPlatformSettings.asset`, `ovrMobileAppID`).
- The boot scene is `Assets/_Game/Game.unity` (first in the build settings).

## Decisions

- **Module code, game wiring.** The component and its prefab live in `_Modules/XR` (namespace
  `DigitalLove.XR`, assembly `DigitalLove.XR.MetaPlatform`); the game only places the prefab.
- **The client owns the call.** `MetaPlatformClient.CheckEntitlement(Action<bool> onComplete)` runs
  after init (`RunAfterInit`), calls `Entitlements.IsUserEntitledToApplication()`, and reports
  `false` on an init error or a message error.
- **A small component acts on it.** `MetaEntitlementGate : MonoBehaviour` with a serialized
  `MetaPlatformClient`; in `Start` it calls the check and on `false` logs the error and calls
  `Application.Quit()`. One job, no game types.
- **Off in the editor.** The gate skips the check under `UNITY_EDITOR` (no store user there); a
  serialized `checkInEditor` bool is not needed.
- **No UI.** Meta's guidance is to quit silently; the store shows its own message.
- **A prefab, not loose components.** `Assets/_Modules/XR/Prefabs/MetaPlatform/MetaPlatform.prefab`
  holds the client and the gate, wired. `UserAgeCategoryEventHelper` can reference the same client
  later.

## Units

### U1 — the module (submodule commit)

- `MetaPlatformClient.CheckEntitlement`, `MetaEntitlementGate`, the prefab.
- A short README note in `Assets/_Modules/Docs~` (or the module's solutions) on how a game uses it:
  set the app id in `OculusPlatformSettings`, drop the prefab in the boot scene.
- Exit: compiles; commit in the submodule first.

### U2 — the game wiring (parent commit)

- Place the prefab in `Game.unity`; bump the submodule pointer in the same commit.
- Exit: Play mode in the editor starts with no error and no quit.

### U3 — the store build

- Upload to a release channel. Owned account: the game starts and plays. A build sideloaded on a
  headset whose account does not own the app: it closes within 10 s.
- Exit: both cases pass on the headset.

## Manual check (headset)

1. Store install, owning account: the game boots to the map as before, no delay.
2. Airplane mode, owning account: the game still starts (the entitlement is cached by the OS).
3. Sideloaded build, non-owning account: the app closes within 10 s, no crash dialog.
4. The logcat shows one entitlement result line, no repeated init.
