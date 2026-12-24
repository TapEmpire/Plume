# Plume 3D: rebuilt Unity project (private study) — game code reconstructed

This is the Plume analogue of [BlockSplat's rebuilt project](../../BlockSplat/Unity/RebuildNotes/README.md), built the
same way from `com.plumeplus.plume` 1.12 (versionCode 19). It is **not** the original project; don't publish or
ship it. Source build and dumps are in `External/Plume_Build/` and `External/Plume_ghidra/` (both git-ignored).

> **Relocated.** This project was moved out of the BlockSplat pipeline repo into its own folder
> (`shady-room/Plume`). Its original reverse-engineering data now lives under `./External/`; the build
> pipeline, `tools/` and the sister `Unity/` (BlockSplat) project referenced below are in the sibling
> `../BlockSplat` repo.

**Status: game code reconstructed; compiles clean; runtime not yet tested.** The project opens in Unity and
compiles with **0 errors** against the real engine/render packages (URP/UGUI/TextMeshPro). All 108 game+meta
classes are now the **reconstructed C#** from the IL2CPP dump (no longer empty stubs), swapped in over the
AssetRipper stubs with their `.meta` GUIDs kept. It has NOT been run/played yet: expect runtime fixes and shims
(see "Known gaps and what's left"). Third-party/SDK code stays stubbed.

**Open:**
1. Use Unity **6000.3.19f1** (the build itself is 6000.3.11f1; opening in 19f1 is a same-line patch upgrade).
   In Unity Hub, Add project from disk and select this folder.
2. Open `Assets/Scenes/LoadingScene.unity` (the boot scene; `SampleScene.unity` is the other scene).
3. Press Play. The boot path (`LoadingScene` → `SampleScene`) is reconstructed, but runtime behaviour is
   untested — watch the Console for exceptions (the `// ?` spots and the known gaps below).
4. Keep Edit → Project Settings → Editor → "When entering Play Mode" on **Reload Domain and Scene**. It is set that
   way now; AssetRipper exports it set to skip both (see BlockSplat's notes for why that matters).

## How this was built

The pipeline and the general procedure are in [tools/unity_rebuild/README.md](../../BlockSplat/tools/unity_rebuild/README.md).
Plume-specific steps and results:

| Step | Result |
|---|---|
| Unzip APK | `base.apk` → `assets/bin/Data`; `split_config.arm64_v8a.apk` → `lib/arm64-v8a` (6 `.so`) |
| AssetRipper 2.0.0 export | `External/Plume_AssetRipper/ExportedProject`, 6231 assets, 2 scenes |
| `assets` + `shaders` phases | `External/Plume_Build/`: 333 textures, 209 sprites, 69 audio, 15 fonts, 7 text; **4 custom shaders** kept as GLSL |
| Packages | [setup_project_plume.py](../../BlockSplat/tools/unity_rebuild/setup_project_plume.py): **5 Unity registry packages** added (ugui 2.0.0, URP 17.3.0, Input System 1.19.0, Newtonsoft 3.2.2, Test Framework 1.6.0). **19 stub DLLs removed** (saved in `stub_guids.json`). The only git package, Unity Figma Bridge, was added later in place of a 20th stub (see "Runtime fixes so far"). |
| TMP Essential Resources | unpacked from the editor's built-in `com.unity.ugui` package (37 files) |
| Sprite padding | [restore_sprite_padding.py](../../BlockSplat/tools/unity_rebuild/restore_sprite_padding.py): **85 sprites** restored to the build's margins, 120 already matched |
| First Unity open | 48 packages resolved in 11 s; **0 compile errors** |
| `remap_refs.py` | **5937 script refs remapped in 155 files, 0 unresolved** (UGUI 4920, TMP 658, URP 345, Input System 14); **42 dummy shaders → real URP/TMP shaders** (59 material refs); 8 dummies kept, 3 tinted |
| Second Unity open | **0 compile errors**, no missing-script errors, `Assembly-CSharp.dll` builds |

## How Plume differs from BlockSplat

- **Different library stack.** No VContainer, UniTask, UniRx, BakingSheet or DOTween. Plume's tween library is
  `DigitalRuby.Tween`, compiled into Assembly-CSharp (so it is reconstructed/stubbed as game C#, not a package).
- **The SDKs here are Unity's own:** Unity IAP / Purchasing, Unity Services Core, Mobile Notifications (Android),
  Adaptive Performance (+ Google Android provider), Timeline. All left as stubs.
- **Third-party UI libraries with open-source packages:** Unity Figma Bridge is the real package now (see "Runtime
  fixes so far"). Coffee UIEffect and NativeGallery are left as stubs for now; they can be added the same way.
- **Boot scene is `LoadingScene`** (BlockSplat's was `TSPreloadScene`).
- **Only 4 custom shaders** to port (BlockSplat had 23 used).

## Pieces that exist only in the rebuild

- `RebuildNotes/stub_guids.json` — GUIDs of the 20 stub DLLs that were deleted (so references into them could be
  repointed at the real package scripts).
- `RebuildNotes/remap_report.json` — what `remap_refs.py` changed.

## Known gaps and what's left (to reach "playable")

1. **Game logic — reconstructed, runtime-untested.** All 108 game+meta classes in `Assets/Scripts/Assembly-CSharp/`
   are now the reconstructed C# from `External/Plume_Build/il2cpp_dump/reconstructed_cs/` (generated 2026-12-23 via
   `tools/reconstruct/BRIEF_plume.md`, 9 agents; swapped in over the AssetRipper stubs, `.meta` GUIDs kept). They
   compile with 0 errors in Unity but have **not been run**. ~345 `// ?` markers flag uncertain spots (mostly
   SIMD/geometry-heavy camera, gesture and layout math). Data/fidelity gaps still needing runtime fixups:
   `HapticService` vibration patterns (rodata placeholders),
   `Loc.Grow` (~780 lines, register-garbled — stubbed to `0f`, may affect text auto-sizing).
   (`heart_color_randomizer`'s palette was recovered from rodata — see "Fixes applied".) Likely original bugs flagged in place:
   `cam3dmanager.set_user_metal` writes `user_gloss`; `parameter_lerper` material read/write name mismatch
   (`_Smoothness` vs `_Smoothness_1`); `AppUpdateChecker` update-prompt
   branch dropped. The reconstruction brief and batch generator are in `tools/reconstruct/`.
2. **Custom shaders.** The two **PlumeAnd** shaders are now ported to URP HLSL and compile (see "Fixes applied"):
   `PlumeAnd/URPSimpleLit` (the 3D model, `model_vc.mat`) and `URPSimpleLit_Sky` (the sky). Still dummies
   (flat white / tinted, kept by `remap_refs.py`): the **Shader Graph** shaders — `Shader Graphs/painted_vc`,
   `look_Through`, `look_Through_no`, `sprite_hsv`, `painted_vc_lightbeam` — whose source was not captured as
   GLSL, plus `Hidden/UI/Default (UIEffect)`. The two **Figma** shaders now come from the real Unity Figma Bridge package.
3. **SDKs and paid/third-party code** (Unity IAP, Services, Notifications, Adaptive Performance, Timeline,
   Coffee UIEffect, NativeGallery) are empty stubs; their features won't run.
4. **Runtime fixes so far** (from play-testing; shims live in `Assets/RebuildShims/`, Editor-only):
   - `EditorTouchSimulation.cs` — makes sure `Touchscreen.current` is non-null from frame 1. The game reads it raw,
     with no null-check (it assumes a phone), so the Editor (no touch device) NRE'd on frame 1 — `cam3dmanager.Update`
     and the `model_menu_manager_2` startup preview path. The shim adds a `TouchSimulation` component and calls
     `MakeCurrent()` on its touchscreen, which would otherwise become current only on the first mouse event. It must not
     use `TouchSimulation.Enable()`: when Play reloads the domain, the package switches that instance off again right
     after the start, and the NRE is back. The Device Simulator has its own touchscreen, which is left alone. Mouse
     drag/press act as touch (rotate/pan/paint; single-touch).
   - **`IAPManager.InitializePurchasing` guarded** — Unity IAP is stubbed, so `StandardPurchasingModule.Instance()`
     returns null and `builder.AddProduct` NRE'd. Added a `module == null` → return bail (IAP stays inert; harmless
     on device). Marked `// REBUILD:` in the file.
   - **DigitalRuby.Tween reconstructed** — the thirdparty tween library was an empty stub, so `GameObjectTweenExtensions.Tween(...)`
     returned null and `.ContinueWith(...)` NRE'd (`cam3dmanager.tween_bouncescale`, and everywhere tweens are used).
     Reconstructed 10 classes into `Assets/Scripts/Assembly-CSharp/DigitalRuby/Tween/` (`.meta` GUIDs kept; record in
     `reconstructed_cs/DigitalRuby.Tween/`): `TweenFactory`/`GameObjectTweenExtensions`/`TweenScaleFunctions` + typed
     ctors from the pseudo-C, and the generic `Tween<T>` base + lerp funcs from the library's known MIT contract.

   - **IAP purchase surface guarded** — `BuySubscription` and the two private subscription-sync methods now
     bail via `IsInitialized()` (the price getters and `RestorePurchases` already did in the original), so a
     paywall / Buy / Restore tap stays inert instead of NRE-ing on the null `StoreController`.
   - **File-handle leaks fixed** — `p_model_info.loadinternalprogressdata` (`File.CreateText`) and
     `palette_library_user.loadinternalprogressdata` (`File.Create`) left the just-created JSON file open (the
     decompiler dropped the `Dispose`), causing `IOException: Sharing violation` on the next save (hit via
     `cam3dmanager.OnApplicationFocus`). Added `.Dispose()`. These were the only two undisposed file handles in
     the game code.

   - **Top offset of the main screens and settings fixed** — `discover_home.ExtraTop` (the extra inset for notches,
     shared by home, randomiser, My works, the model screen, settings and the coloring header) had lost the
     `Screen.safeArea` registers in the decompile and counted most of the screen width as an inset, so those screens
     started about a third of the way down. The arithmetic is now read from the ARM64 code. Same source, same pass:
     `tablet_scale.Offset` had the phone and tablet offsets swapped (`t_` = phone/телефон, `p_` = tablet/планшет, per
     the original tooltips), and `window_fit_i2.Awake` lacked the two assignments that keep popup contents at phone
     scale on tablets.
   - **Phone sizes always get the phone layout** (not in the original, marked `// REBUILD:`). `feel_tablet` treats a
     screen of 7 inches or more as a tablet, and in the Game view it reads the Mac's dpi. There 1080x2280 counted as a
     9.9 inch tablet, and the whole UI came out at half size, with the bottom bar over half of the width. A screen of
     9:16 or narrower now never counts as a tablet, whatever its dpi, so the bar fills the width on every upright phone,
     in the Game view and on a device. Wider screens still go by the original rule. To see the tablet layout, add a
     tablet size (e.g. 1536x2048) to the Game view's list.

   - **Figma shapes draw again** — `FigmaImage` (570 of them: rounded panels, buttons, popup and settings
     backgrounds, picture frames; the home model previews are created in code) came from the stub
     `UnityFigmaBridgeRuntime.dll`, which drew nothing. Replaced by the real package, Unity Figma Bridge 1.0.9
     (`com.simonoliver.unityfigma`, MIT, pinned to its tag in `Packages/manifest.json`); its members and its shader
     match the shipped build. 752 references in 9 scenes and prefabs were repointed by the same rule as
     `remap_refs.py` (570 `FigmaImage`, 153 `FigmaPrototypeFlowButton`, 29 `FigmaNodeObject`). The two dummy Figma
     shaders had to go as well: no material uses them, but the component looks its shader up by name and could have
     found the dummy. The package also adds a "Figma Bridge" menu, its importer, which the rebuild doesn't need.
   - **Colour space set to linear**, as in the shipped build (`m_ActiveColorSpace: 1` in its PlayerSettings). AssetRipper
     exported no `ProjectSettings.asset`, so the project ran on Unity's gamma default, which drew the 3D models darker
     and harsher. Against 24 unpainted previews shipped in the APK (`assets/previews/`), the average pixel difference
     fell from 24.3 to 6.9 (of 255), closer in all 24. `modelrender.renderTexture`, which the previews are drawn into,
     is back to the build's sRGB format (4; Unity had changed it to 8 in gamma). The textures' sRGB flags already match.
     In the two PlumeAnd shaders the paint, background and glow colours are declared as `Color` again, as in the build.
     AssetRipper had written `Vector`, which Unity doesn't convert in linear, so painted colours came out washed out.
     The game draws each model preview once and keeps it as a `.png` in the save folder, so previews saved before the
     switch keep the old look until those files are deleted.
   - **`[SerializeField]` restored on 24 private fields** — `cam3dmanager` (9), `MusicToggle` (4), `SaveToGalleryButton`
     (10), `ColorHintPanel` (1). The reconstruction had dropped it, so Unity ignored the values stored in the scene and
     used the code defaults: half-transparent message toasts, a music button that never changed its icon, other timings
     for the "magic" swing and a placeholder watermark on saved pictures. Compared field by field with AssetRipper's
     declarations (1293 fields in 153 scripts), nothing else is missing.
   - **Colour picker works** — four losses in the decompile, each read back from the ARM64 code:
     - `setcolorfromme_complicated` and `setcolorfrommesimple` had no EventSystems interfaces, so taps and drags never
       reached them. The real ones follow from the vtable slots; Il2CppDumper's interface lists are garbage.
     - `cam3dmanager.ColorFromHSV` takes the hue in degrees but passed it to `Color.HSVToRGB`, which expects 0–1, so
       every picked colour was black. The same function sets the ambient light of the Night and Sunset presets, which
       lost their sky and ground light.
     - The marker in the colour field was placed relative to its last position instead of the field's corner.
     - `sheet_swipe_close_i2`, which places the five sliding palette windows, had lost each window's own start position
       and measured the panel where it had already been moved to. The main picker opened below the screen, and the two
       palette libraries kept jumping by about 100 px.
   - **Bottom colour bar works** — more losses in the decompile, each read back from the ARM64 code:
     - `menu_move.OnDrag` had lost the bar's current position, so every drag threw it to the bottom edge. It then slid to
       the point where it decides between open and closed, not to one of its two ends, and lost its place when the screen
       size changed. The bar now starts low with only the two colour rows, follows the finger and ends open or closed.
       As in the shipped build, it opens only when pulled up about 80 % of the way.
     - In `cam3dmanager.FixedUpdateTouch` the tap check had slipped out of its "finger lifted" block, so every touch on
       the bar painted the last tapped part again, about 60 times a second, and filled the undo list. The long press sat
       in a branch that never ran in one-finger mode; dragging after it turns the model again.
     - `p_undo` and `p_redo` take two steps per tap, because a painted part has two entries (before and after). One
       deliberate difference: `p_addaction` cuts the redo entries right after the current one. The shipped formula
       takes back two parts at once after "undo, then paint".
     - `scene_container.cycle_lpreset` had the wrong order, so "Day" never changed. `set_night_sources` had lost its
       check for `material_default_set`, so that button gave every unpainted part a random colour, and so did every
       preview drawn from saved progress.
     - The search button (`help`) threw away the direction it had just computed and always turned the model the same way.
   - **Palette stars and the finish page** — more losses in the decompile, each read back from the ARM64 code:
     - `palette_library_element.CreateFavStar` had lost the minus sign of the margin, so the star hung over the card's
       right side and was cut off. It now sits as far from the right edge as the first circle does from the left one.
     - `unlock_card_fit_i2` made the Unlock button as wide as its card, right over the text. The button now fits its label,
       and the texts end before it.
     - `model_menu_manager_2.makebuttons` wrote into the six places under "More to color", which hold no text (hence the
       NRE on the finish page), instead of making a card in each of them. It also stored the number of cards as the
       purchase state, which would have built the list twice. `LockBadgeLook`, which draws the padlock on locked cards,
       was never called and had the wrong place and background.
     - In landscape, `openmodel_screen_manager.TilesGrid` placed the "More to color" heading left of its grid.

   More may surface as play-testing continues (stubbed-Graphic fixes, the `// ?` spots).

## Fixes applied after the AssetRipper export

- **Backslash in a mesh filename.** AssetRipper exported a mesh whose name contains a backslash as
  `Assets/Mesh/gvoad\.005.asset` (+ `.meta`). Unity's AssetDatabase refuses backslashes in a file path
  ("…will be ignored"), so the mesh and anything referencing it were dropped. Fixed by renaming the file and
  its `.meta` to `gvoad_.005.asset`, keeping the GUID (`a0d21dbc6ac1b604fba6b72c26a8bf29`), so the two
  GUID-based references (incl. `GameObject/R_flower_shop.prefab`) still resolve. Done in both this project and
  `External/Plume_AssetRipper`. The backslash left in the `m_Name` string of the mesh and of a GameObject in
  that prefab is harmless — Unity only rejects backslashes in file paths, not in object names.
- **`|` in four asset filenames.** Two clips and two meshes (`metarig|idle.anim`, `branch|leaf|Dupli|33.002.asset`,
  …) had `|` in their names. Unity accepts that but Windows does not, so the repo could not be checked out there.
  Renamed `|` → `_` together with their `.meta` files, keeping the GUIDs, so every reference still resolves. The
  `|` left in `m_Name` strings is harmless. Done in this project only, not in `External/Plume_AssetRipper`.
- **`heart_color_randomizer` palette recovered.** The ctor loads 11 `Color` constants via NEON from rodata
  (`_DAT_00e0XXXX`; ELF VA = Ghidra addr − 0x100000; each a 16-byte r,g,b,a block). Read out of `libil2cpp.so`
  and written into the `colors[]` initializer (project copy and `reconstructed_cs/`). A coherent pastel set + white;
  the heart button now cycles real colours instead of transparent black.
- **Two custom shaders ported** (per `tools/unity_rebuild/SHADER_PORT_BRIEF.md`). `PlumeAnd/URPSimpleLit` (3D model)
  and `PlumeAnd/URPSimpleLit_Sky` (sky) were translated from the shipped GLSL to single-file URP HLSL — custom
  stylized lighting with a `_worldpoint` paint-reveal blend (`_Color`↔`_Color_1`), ForwardLit + ShadowCaster
  passes; the model reads game-set globals `_CustomShadowMap`/`_CustomShadowMatrix` (driven by `ModelShadowCacher`;
  default white → no-shadow fallback). Installed over the dummy `.shader` files with their `.meta` GUIDs kept, so
  `model_vc.mat` and the sky material keep their references. Batch-compile on Metal: **0 shader errors**.
  (`ColorMask 15` copied from the dump was corrected to `ColorMask RGBA` — ShaderLab rejects a numeric mask.)

- **TMP SDF font atlases re-imported linear + uncompressed.** AssetRipper exported the 16 TMP SDF atlas
  textures (Poppins/Inter/Montserrat, the `Resources/locfonts` CJK/Arabic/Cyrillic fallbacks, and LiberationSans)
  with `sRGBTexture: 1` and `textureCompression: 2`. Both corrupt a signed-distance field — sRGB gamma-shifts the
  stored distances and block compression destroys the gradients — so glyphs rendered damaged. Set both to `0` on
  each atlas `.meta` (found via each TMP font asset's `m_AtlasTextures`); Unity reimports them on focus. That fixed
  the **prebaked** glyphs. A follow-up was needed for the **dynamic** glyphs (the fonts are `AtlasPopulationMode: 1`):
  the atlas imported as RGBA32, but the SDF is in the **alpha channel only** (RGB=0) and TMP's runtime glyph writer
  uses **Alpha8**, so newly-rasterized glyphs came out damaged/missing and multi-atlas overflow pages (Alpha8)
  rendered differently. Fixed by forcing `textureFormat: 1` (Alpha8), `overridden: 1` on each atlas — matches the
  alpha-channel SDF and TMP's dynamic format, so prebaked and runtime glyphs now agree. Source TTF/OTF were fine
  (`includeFontData: 1`, GUIDs match). (Editor fix via DefaultTexturePlatform; set per-platform for an actual build.)
  - **Cleared the stale dynamic seed.** The fonts are dynamic with `m_ClearDynamicDataOnBuild: 1`, so a device
    build wipes the baked tables and rebuilds the atlas from the TTF at runtime — but the Editor (not a build)
    used AssetRipper's frozen partial snapshot verbatim. The Poppins family carried ~20-glyph seeds whose
    glyph/used-rect bookkeeping was inconsistent, so runtime-added glyphs (e.g. `M` in "Menu" → "enu") landed
    wrong or vanished. Fix: emptied `m_GlyphTable`/`m_CharacterTable`/`m_UsedGlyphRects` and reset
    `m_FreeGlyphRects` to one full-atlas rect on all 14 dynamic font assets (backup in scratchpad), so TMP
    rebuilds cleanly from the TTF like the device build. Inter/Montserrat/locfonts/LiberationSans already had
    empty seeds (clean-dynamic) and rendered fine — which confirms dynamic rasterization works in the Editor.

## Known-benign

- Unity logs a duplicate-hint-path warning for `Assets/Plugins/UnityEngine.AdaptivePerformanceModule.dll`: the
  engine ships that module, so Unity ignores the stub. Harmless; left in place so no reference breaks.
