# Valorant kill-banner detection

Research reviewed on 2026-12-23 for the local highlight-reel tool.

## Observations

- The [VALORANT Wiki catalogue](https://wiki.playvalorant.com/en-us/Kill_Banners) describes the bottom-centre personal kill indicator, default skull and alternate content-setting artwork, upgraded skin banners and colour variants. Its in-game preview supports the bottom-centre starting region. A skin collection is not a unique fixed image: upgrades, variants and animation matter.
- The [wiki editing guide](https://wiki.playvalorant.com/en-us/VALORANT_Wiki:Editing_Guide) describes background ring, emblem, background frame and kill-pip components. Some components are reused. This supports testing structure and temporal appearance instead of one skull template.
- [Piotr Kopertowski's premium-banner design breakdown](https://www.behance.net/gallery/203839055/PREMIUM-CONTENT-KILL-BANNERS-Valorant-Patch-811) describes a technical template for consistency. The visual examples include different silhouettes and colours across collections. The portfolio also includes concepts; it is not evidence that every illustrated design shipped.

These references support a shared HUD region, not an invariant bounding box for every resolution, recording overlay or future game update. No downloaded game artwork or skin catalogue is bundled in the app. The tests use original geometric fixtures.

## Implementation

Personal kill banner is the default scan mode. Normalize the source to 1920 x 1080 and start with left 840, top 740, width 240, height 240. This is an adjustable starting area around the lower central badge, not an exact guaranteed extent of all animation particles. Keep the badge near the centre and avoid enlarging the region to include unrelated HUD widgets. Reset scan area restores this default. Feed fallback uses the existing saved feed rectangle, separately from the banner rectangle.

Stream a 96 x 96 RGB crop at four samples per second. Detect local contrast across any RGB channel, require spatially distributed central detail that persists within a one-pixel tolerance, and compare its concentration with the surrounding crop. No particular skull, symbol, skin, hue, weapon or upgrade level is required. Sensitivity changes contrast, persistence and structure thresholds. Disappearance rearms detection; changed structure can produce another cue, subject to a two-second cooldown. Cue counts are approximate activity counts, not kill totals. Default padding merges adjacent activity into one review window.

## Evidence and limits

Automated fixtures cover 144 geometric shape/colour/scale combinations, central icon changes, small animation, moving low-contrast backgrounds, disappearing/reappearing banners, flat bars, flashes, moving stripes, brief one-frame badges and sensitivity. Encoded 1080p/720p fixtures exercise decoding, resolution normalization and timestamps. They do not validate every real collection, upgrade or multikill animation.

Static scenery or an overlay in the same region can look like a banner. Spectator footage may show somebody else's indicator. Faint, fast, heavily compressed, displaced, unusually large or continuously changing banners may be missed. A hidden HUD offers no visual cue. All candidates remain unchecked until reviewed. Adjust the area/sensitivity, use Kill feed (fallback), or add a moment manually. Feed mode can include other players' activity. Representative real VOD evaluation remains outstanding; do not advertise universal detection accuracy.
