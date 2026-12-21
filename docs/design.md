# Design

The look of Stop the Convoy: neon shapes on a dark grid. I drew the mockups in a 390 × 844 phone frame; the game's UI is laid out for a panel 1080 px wide, so every mockup size is multiplied by 2.77 (1080 / 390) and rounded.

## Where it lives
| What | File | Used by |
| --- | --- | --- |
| UI colours, type sizes, letter spacing, spacing, radii, hit size, UI timings | `Assets/_Project/Content/UI/Tokens.uss` | every USS file, through `var(--…)` |
| World colours (HDR where they glow) | `Assets/_Project/Content/Configs/Palette/PaletteConfig.asset` (`PaletteConfig`) | world views |
| Design frame size, grid step, line width and extent, route samples | `Assets/_Project/Content/Configs/Field/FieldConfig.asset` (`FieldConfig`) | `CameraFit`, `GridView`, `RouteView` |
| Route shape, stroke widths and alphas | `Field/Route` in `Assets/_Project/Content/Scenes/Main.unity` (`SplineContainer`, `RouteView`) | the route's logic and drawing |
| Robot kinds in a convoy, armored share, spacing, speed, head start, hit flash time, hit swell, sway, core pulse | `Assets/_Project/Content/Configs/Level/LevelConfig.asset` (`LevelConfig`) | `ConvoyComposer`, `ConvoyChain`, `ConvoyPresenter` |
| Blast chain, ring time, drawn radius margin | `Assets/_Project/Content/Configs/Level/BlastConfig.asset` (`BlastConfig`) | `ConvoyBlast`, `ConvoyPresenter` |
| The balance, as the settings' defaults and ranges: convoy size, explosives, chain speed, robot HP multiplier, blast damage and reach, fire rate | `Assets/_Project/Content/Configs/Settings/TuningConfig.asset` (`TuningConfig`) | `ConvoyComposer`, `ConvoyChain`, `ConvoyBlast`, `ConvoyPresenter`, `TurretGun`, read at each restart |
| Hit-stop, shakes, hit haptic interval | `Assets/_Project/Content/Configs/Feel/FeelConfig.asset` (`FeelConfig`) | `FeelHooks` |
| Muzzle flash, recoil, tracers, impact pop, sparks, damage numbers, HP trail | `Assets/_Project/Content/Configs/Feel/ShotFxConfig.asset` (`ShotFxConfig`) | `ShotFx`, `TurretPresenter` |
| Shards, shock ring, blast ring | `Assets/_Project/Content/Configs/Feel/BlastFxConfig.asset` (`BlastFxConfig`) | `BlastFx` |
| Reactor tension, "IMPACT" label, alarm, win and loss moments | `Assets/_Project/Content/Configs/Feel/ReactorFxConfig.asset` (`ReactorFxConfig`) | `ReactorFx` |
| Robot kinds: HP, hit radius, view prefab | `Assets/_Project/Content/Configs/Robots/{Light,Armored,Explosive}.asset` (`RobotConfig`) | `ConvoyComposer`, `ConvoyView` |
| Robot shapes, HP bar, hit flash, blast radius | `Assets/_Project/Content/Prefabs/Robots/{RobotLight,RobotArmored,RobotExplosive}.prefab` | `ConvoyView` |
| Lead and target marks | `Assets/_Project/Content/Prefabs/{LeadMark,TargetMark}.prefab`, instances in `Dynamic/` in `Main.unity` | `MarksPresenter` |
| Lead badge offset, arc, clearance and easing | `Assets/_Project/Content/Configs/Level/LeadMarkConfig.asset` (`LeadMarkConfig`) | `LeadBadge`, `MarksPresenter` |
| Turret place, turn speed, barrel length, fire rate, bullet speed, hit radius and damage | `Assets/_Project/Content/Configs/Turret/TurretConfig.asset` (`TurretConfig`) | `TurretGun`, `Bullets`, `TurretPresenter` |
| Dial mode sensitivity: degrees per screen height of a horizontal drag | `Assets/_Project/Content/Configs/Turret/AimConfig.asset` (`AimConfig`) | `DialAim` |
| Turret and bullet shapes | `Assets/_Project/Content/Prefabs/{Turret,Bullet}.prefab` | `TurretView`, `BulletsView` |
| Aim line stroke and dashes | `Dynamic/AimLine` in `Main.unity` (`AimLineView`) | `TurretPresenter` |
| World shapes' shader and material | `Assets/_Project/Content/Art/Shaders/Shape.shader`, `Assets/_Project/Content/Art/Materials/Shape.mat` | `NeonShape`, `GridView` |
| Sorting bands | `Assets/_Project/Code/Game/Shapes/SortingBands.cs` | world views |
| Bloom | `Assets/_Project/Content/Settings/Volume/GlobalVolume.asset` | the global Volume in `Main.unity` |
| End-screen backdrop: saturation down, a cyan (win) or red (loss) colour filter, vignette | `Assets/_Project/Content/Settings/Volume/EndWin.asset`, `EndLoss.asset` | the two global Volumes of `EndVolume` in `Main.unity`, above the Bloom one |
| Fonts | `Assets/_Project/Content/UI/Fonts/` | USS `-unity-font-definition` |

Code and USS refer to a colour or size by its name. A few values have copies the engine or the OS reads before any of these files loads; they change together with their source:

| Value | Source | Copies |
| --- | --- | --- |
| Background `#060a17` | `--color-bg` | `PaletteConfig` `Background` (and its default in `PaletteConfig.cs`); the camera background in `Main.unity`; `convoy_launch_background` in `Assets/Plugins/Android/LaunchSplash.androidlib/res/values/dimens.xml` |
| Every world colour | `PaletteConfig.asset` | the field defaults in `PaletteConfig.cs` |

## Palette
| Role | Colour | Token | Palette field |
| --- | --- | --- | --- |
| Background | `#060a17` | `--color-bg` | `Background` |
| Grid lines | `#0e1730` | `--color-grid` | `Grid` |
| Panels and plates | `#0b1428` | `--color-panel` | — |
| Player: turret, route, aim line, buttons | `#1de9ff` | `--color-player` | `Player` |
| Aim line dots | `#c9fbff` | — | `AimDot` |
| Robots | `#ff3df2` | `--color-robot` | `Robot` |
| Robot HP bar track | `#2a0f35` | — | `HpTrack` |
| Explosive module | `#ffd23f` | `--color-explosive` | `Explosive` |
| Explosive core, hot centre | `#fffbe0` | — | `CoreHot` |
| Danger: lead robot, reactor, defeat | `#ff4d4d` | `--color-danger` | `Danger` |
| "IMPACT" label over the reactor | `#ffb3b3` | `--color-impact-label` | — |
| Text | `#e8f6ff` | `--color-text` | — |
| Secondary text | `#a9c4e6` | `--color-text-secondary` | — |
| Dim: destroyed slots, inactive | `#4b5a78` | `--color-dim` | `Dim` |
| Slider and bar tracks, separators | `#1d2a48` | `--color-track` | — |
| Settings toggle track | `#0f1b33` | `--color-toggle-track` | — |
| Text on a filled button | `#04121a` | `--color-button-text` | — |
| Start hint pill | `#0b1428` at 90 % (token 87.8 %) | `--color-hint-plate` | — |
| Start hint finger: outer ring, inner ring | `#ffffff` at 25 %, 45 % (tokens 6.3 %, 19.1 %) | `--color-hint-ring-outer`, `--color-hint-ring-inner` | — |
| Start hint finger: disc, its edge | `#ffffff` at 18 % (token 10.4 %), `#ffffff` | `--color-hint-finger`, `--color-hint-finger-edge` | — |
| HUD and gear plates | `#0b1428` at 85 % (token 82.4 %) | `--color-plate` | — |
| HUD and gear plate borders | `#1de9ff` at 45 % (token 21 %) | `--color-plate-border` | — |
| HUD module icon fill, robot and explosive (outline opaque) | `#ff3df2`, `#ffd23f` at 90 % over the plate (tokens 98 %: the mockup's glow brightens the fill) | `--color-hud-module-robot`, `--color-hud-module-explosive` | — |
| End title | `#ffffff` | `--color-title` | — |
| Veil under the loss screen | `#3a0008` at 50 % (token 33.4 %) | `--color-veil-loss` | — |
| Stats card | `#0b1428` at 92 % (token 91 %) | `--color-card` | — |
| Stats card border, win and loss; the Settings panel's border | `#1de9ff`, `#ff4d4d` at 60 % over the card or panel (tokens 37 %, 35 %) | `--color-card-border-player`, `--color-card-border-danger` | — |
| End screen caption, "OR TAP ANYWHERE" | `#a9c4e6` at 80 % (token 63 %) | `--color-caption` | — |
| Dial hint: dashed track, arrow shafts, arrow heads | `#ffffff` at 25 %, 60 %, 70 % (tokens 6.3 %, 33 %, 46 %) | `--color-hint-track`, `--color-hint-arrow`, `--color-hint-arrow-head` | — |
| Settings: CLOSE button outline | `#ffffff` at 55 % over the panel (token 28 %) | `--color-button-outline` | — |
| Settings: "RESET TO DEFAULTS" link | `#1de9ff` at 85 % over the panel (token 72 %) | `--color-link` | — |
| Settings: toggle border | `#1de9ff` at 50 % over the toggle's track (token 28 %) | `--color-toggle-border` | — |
| Hit flash | `#ffffff` | — | `HitFlash` |
| Bullets and tracers | `#c9fbff`, stored as (0.18, 1.46, 1.6) | — | `Bullet` |

The aim dots, the HP bar and the explosive core move with the world, so their colours are in `PaletteConfig`; the "IMPACT" label is text, so it is a UI token. Glowing world colours are stored at twice their mockup value with alpha 1, so they pass the Bloom threshold.

Shapes have a dark body and a bright outline: robot body `#12051c`, reactor body `#1a0610`, turret body `#061a24` (`PaletteConfig` body fields). Plates and panels sit at 85–92 % opacity with a player-colour border at 45–60 %. The veil under Settings is `#02040a` at 62 % (`--color-veil`, token 67 %, worked out over the background, not yet measured), under the end screens at 45 % after a win (`--color-veil-end`, token 50.5 %) and `#3a0008` at 50 % after a loss (`--color-veil-loss`, token 33.4 %).

The game renders in linear colour space and UI Toolkit blends there, while the mockups blend in sRGB: white at 25 % over the background shows as (137, 138, 139) instead of (68, 71, 81). `PanelSettings.forceGammaRendering` doesn't help an overlay panel in 6000.3 (it works only for a panel drawn into a UNORM render texture). So a translucent token's alpha is tuned until the linear blend renders the mockup's colour over `--color-bg`; the table above gives the mockup's alpha next to the token's. One alpha can't match all three channels of white over a blue-black background, so the rendered colour is within 6 levels per channel. The disc is the exception: the mockup's glow filter brightens its 18 % fill to (88, 91, 99), so its token matches that visible colour, not the plain 18 % blend. The HUD's module icons sit on the plate, so their alpha is tuned over the plate's colour; their glow brightens them too, so they match the visible (253, 61, 240) and (253, 208, 64), not the plain 90 % blend. The end screen's card and caption are tuned over the veiled background, and the card's border over the card. The Settings panel is opaque, so the colours on it are worked out over its fill. Opaque colours need no tuning.

## World
The mockup frame of 390 × 844 px is a design frame of 4.62 × 10 world units centred at the origin: a mockup point (x, y) sits at ((x − 195) / 84.4, (422 − y) / 84.4), so 1 mockup px is 1/84.4 u, about 2.77 px on a 1080 px wide screen. The camera fits the frame by "contain": its orthographic size is max(5, 2.31 / aspect), so every screen shows the whole frame. A screen narrower than the mockup (a 1080 × 2400 phone) shows more above and below, a wider one more grid at the sides.

The grid has a line every 26 px (0.308 u), 1 px wide (0.0118 u), in the `Grid` colour. One vertical and one horizontal line pass through the frame's top-left corner, as in the mockup, and the lines cover 12 × 20 u, enough for any portrait screen.

World shapes are meshes drawn with one unlit material, `Shape.mat`. Each shape bakes its `PaletteConfig` colour into its vertex colours. Unity passes vertex colours to the shader as they are, so I convert them to linear myself: a colour within 0..1 goes through the gamma curve, an HDR colour converts its hue and keeps its authored intensity, so a ×2 outline stays ×2 and glows as much as I set it to.

The route is a Unity spline on `Field/Route`, which I edit in the Scene view. It is baked into a polyline of `FieldConfig`'s route samples (256), about 18.2 u long; the robots move along that polyline and the strokes follow it. The route has three strokes in the `Player` colour: a glow band 34 px wide (0.403 u) at alpha 0.08, a line 1.5 px wide (0.0178 u) at alpha 0.35, and dashes 2 px wide (0.0237 u), 7 px on and 9 px off (0.083 u of a 0.19 u period), at alpha 0.8. The mockup blends alpha in sRGB and Unity in Linear colour space blends in linear, so the same alpha comes out far brighter in the game. The glow band and the line therefore use the colour without its HDR intensity and an alpha solved so that their blend over the background matches the mockup's; both end in round caps, as the mockup's strokes do. The dashes keep the ×2 colour, so they feed Bloom.

The convoy is a chain of 6 to 8 robots on the route. A light robot is a hexagon of radius 14 px (to its corners), an armored one 16 px with a second hexagon outline of radius 10 px inside it, a double outline; both have a 9 × 9 px square in the middle. Each robot has a dark `RobotBody` fill, a 2.5 px outline and 1.6 px inner strokes in the `Robot` colour, and one Sorting Group in the Robots band, so its body and strokes sort as one shape. Robots sit 34 px apart along the route, the head starts 300 px along it, and a corner of each hexagon points along the route. The speed, 0.365 u/s on the 18.16 u route, brings the head from its start to the reactor in about 40 s; the tuning's chain speed of 0.7 stretches that to about 57 s.

The reactor sits at mockup (58, 758), (−1.62, −3.98) u, on `Field/Reactor`, where the route ends at the top edge of its core; a robot that reaches the end loses the run. I draw its calm state from the mockup: a `Danger` radial glow of radius 62 px fading from alpha 0.25 at the centre to 0, a 34 px core filled with `ReactorBody` and outlined 2.5 px in `Danger`, an inner `Danger` ring of radius 22 px, 1.5 px wide at alpha 0.5, and a `Danger` dot of radius 7 px. The glow and the inner ring take the solved sRGB-matching alpha, as the route's faint strokes do; the outline and the dot keep the ×2 colour and glow. The reactor's shapes share one Sorting Group in the Reactor band.

The turret sits at (0, −2.5) u, on `Field/Turret`. From the back: a `Player` ring of radius 28 px, 1 px wide at alpha 0.25 (the solved sRGB-matching alpha), the barrel, a body of radius 18 px filled with `TurretBody` and outlined 2.5 px in `Player`, and a `Player` dot of radius 6 px. The barrel is a `Player` bar 30 × 9 px with 3 px round corners that starts 6 px from the centre, so its tip is 36 px out; it turns, the rest doesn't. The turret's shapes share one Sorting Group in the Turret band, over everything else in the world.

While a finger is down, the aim line runs from the barrel's tip through the finger to the edge of the screen: a `Player` stroke 1.5 px wide, dashed 6 px on and 7 px off, at alpha 0.55 as the mockup's sRGB blend, so it doesn't glow. It draws in the AimLine band, under the robots.

A bullet is a `Bullet` dot of radius 3 px, the same radius it hits with. It draws in the Bullets band, under the robots, so a hit looks like the robot swallowing the dot. `AimDot` at ×2 clipped to white under Bloom, so a bullet has its own colour: the aim dots' cyan with the red channel cut and the others raised, which stays cyan in its glow. Bullets leave the field when a run ends; the shot and hit counts stay for the end screen.

A hit robot shows its HP bar from the first hit until it is destroyed: a track 36 × 4 px with round ends in `HpTrack`, and over it a fill in the robot's colour (`Robot`, or `Explosive` for an explosive module) that keeps its left end and shrinks from the right as the HP goes. The bar's top edge is 33 px above the robot's centre, and it stays level whatever way the robot turns. Each bar has its own Sorting Group in the RobotHud band, so no robot draws over another robot's bar. Each hit also flashes the robot white for 0.08 s (`LevelConfig`): a `HitFlash` hexagon over the robot at alpha 0.85, with a 2.5 px `HitFlash` outline over its own outline.

By default one module in each convoy is explosive, never the head. It is a light robot's hexagon, radius 14 px, with its outline in `Explosive` instead of `Robot` and no inner square: in the middle sits a glowing core, an `Explosive` radial glow of radius 9 px under a `CoreHot` glow of radius 5 px, both fading out to the rim, and a `CoreHot` dot of radius 3.5 px. Around it I draw how far its blast reaches: a circle of radius (reach + 0.3) × the spacing, 44 px for a reach of 1, so it ends just past the centres of the neighbours it hits. It is a faint `Explosive` disc at alpha 0.06 under a dashed `Explosive` ring 1.5 px wide, 5 px on and 5 px off, at alpha 0.7. The radius stays level, follows its module and goes with it when it is destroyed. It has its own Sorting Group in the BlastRadius band, under every robot and over the bullets.

The lead robot, the living one closest to the reactor, carries a `Danger` ring of radius 22 px, 2.5 px wide, and a `Danger` badge of radius 10 px with a white "!" drawn as shapes: a bar 2.5 × 7 px and a dot of radius 1.4 px under it, both in the `HitFlash` colour. The ring and the badge glow. The mockup puts the badge at (+22, +24) px from the robot's centre, about 32.6 px away at 47.5° from the right. There it would cover the robot's own HP bar, which sits right above the robot. I keep the badge at the mockup's distance and always on the upper arc around the robot, between 15° and 165°, and it stays upright. A spot is clear when the badge is at least 0.03 u from the lead's HP bar (its box, read from the robot prefab) and from every other robot's hit circle. That leaves two clear stretches, about 15–37° on the right and 143–165° on the left, so the badge's home is 30°, on the right. The guard checks that this spot misses every robot prefab's HP bar. The badge keeps its spot while that spot stays clear. When a robot covers it, as in a bend, I try 61 angles across the arc (every 2.5°) and move to the clear one nearest to 30°, or to the one with the most room when none is clear. This usually sends it from the right stretch to the left one, crossing over the bar on the way. A displaced badge heads back to 30° only after that spot has stayed clear for 0.25 s, so it doesn't twitch at the end of a bend. It moves with `SmoothDampAngle` (smooth time 0.35 s, at most 200° per second), easing in and out with no sudden starts or stops, and it never jumps or flips across the ring. A run's first lead puts its badge straight at its spot, as the mark appears there. When the lead is destroyed, the badge keeps its angle and glides to the new lead's spot while the mark flies to the next living robot in 0.25 s along an arc that bows 0.35 u up, eased in and out (`LeadMarkConfig`).

When an explosive module goes, its blast is a ring that grows from its centre to the drawn radius in 0.3 s (`BlastConfig`), linearly; a neighbour in reach takes the blast damage when the ring gets to it, so the nearer one goes first and a chain runs outward. The run is won only when the last module is gone, so a win that comes from a blast waits for its ring. A restart drops the rings still growing.

## Effects
Effects that come and go (flashes, tracers, sparks, shards, rings, numbers, the reactor's tension) draw into one mesh rebuilt every frame (`FxCanvas` on `Effects` in `Main.unity`, the Effects band), with `Shape.mat` and palette colours, so they take no objects and no allocations. Numbers and the "IMPACT" label are drawn with a stroke font of my own, seven-segment style, in that same mesh: a TextMeshPro text per number would cost an object each and wouldn't sort with the world.

A shot: a muzzle flash of radius 0.14 u for 0.06 s at the barrel's tip, the barrel kicked back 0.035 u and eased home in 0.1 s, and a tracer 0.3 u long behind each bullet, fading to its tail. Each shot sound picks a pitch within the audio config's range, so a burst doesn't drone.

A hit: the white flash, the robot's body swelling by 14 % and settling in 0.12 s, a white pop at the hit point (a disc that shrinks and a ring that grows to 0.2 u, in 0.1 s), 11 glowing spark streaks thrown back toward the turret within 60°, living up to 0.35 s, a "-N" number that rises 0.3 u and fades in 0.55 s, and a white trail on the HP bar that waits 0.25 s and then runs down to the new HP. The hit haptic plays at most every 0.1 s. Robots sway a little on the route (0.012 u, 4°), each out of step with the next, and an explosive's core pulses, faster as its HP goes.

A destroyed module: 14 shards in its colour, a white shock ring that grows to 0.45 u in 0.3 s, a 40 ms hit-stop and a 0.05 u camera shake for 0.2 s. A blast takes the place of that: 1.6 × the shards in `Explosive`, the blast sound, a 0.12 u shake for 0.35 s and its ring, `Explosive` with a soft glow, growing as the damage spreads. An explosive that doesn't explode (destroyed by a blast with the chain off) goes like any module. The shake is an offset over the fitted camera each frame, so it never drifts, and it holds while the game is paused.

A few choices here are mine rather than the first plan's. The numbers and the label use the stroke font, not TextMeshPro, for the reasons above. The danger at the screen's edges is mesh bands in the effects canvas, not a post-processing Volume: a Volume's vignette can't be red only at the edges without tinting the field, and the bands cost nothing extra. The effects are split by moment, `ShotFx`, `BlastFx` and `ReactorFx`, each with its own config, instead of one effects class. The win's slow motion lives in `ReactorFxConfig` with the other end-of-run moments, not in `FeelConfig`.

The reactor's tension starts 12 s before the lead would reach it, at the current speed: its glow and a pulse ring grow and quicken (0.6 → 4 pulses a second), and red bands come in at the screen's edges with the danger's square, so they stay faint until the last seconds. In the last 6 s an "IMPACT 5S" label counts the whole seconds beside the reactor and an alarm beeps, from once a second to every 0.25 s. The time to impact is the one the HUD's warning reads (`IReactorDanger`): the lead's distance left over the speed the chain moves at in this run. The label starts when the HUD's timer starts to warn; the content guard checks that `ReactorFxConfig`'s label time equals `ScreensConfig`'s warning time.

A win slows time to 0.3 for 0.6 s and bursts white shards where the last module went; a loss bursts red at the reactor, flashes it and shakes the camera 0.25 u for 0.7 s.

While a finger is down, the first robot the aim line crosses gets four corner brackets: L marks with their corners 20 px out from its centre on each axis, arms 7 px long and 2.5 px wide, in `Player`, glowing. The brackets follow the robot, switch when the aim moves to another one, and go when the finger lifts. Both marks stay level, show only during a run, and draw over the HP bars and under the turret.

Shapes draw back to front by their Order in Layer, in bands:

| Band | Order |
| --- | --- |
| Grid | −100 |
| Route glow | −60 |
| Route | −50 |
| Reactor | −40 |
| Aim line | −30 |
| Bullets | −20 |
| Blast radius | −10 |
| Robots | 0 |
| Robot HP bars | 10 |
| Lead mark | 12 |
| Target brackets | 14 |
| Effects | 16 |
| Turret | 20 |

## Type
Convoy Display everywhere: my renamed and subset build of Orbitron (SIL OFL 1.1), four static weights cut from the variable font (SemiBold 600, Bold 700, ExtraBold 800, Black 900) and cut down to the game's characters. The licence reserves the name Orbitron, so the modified files carry their own name. Orbitron has no `·` or `±`, so I drew them into each weight: `·` is the period raised to half the cap height, `±` is the plus raised to cap height over a bar as thick as its crossbar. There are no arrows; text avoids `←` and `→`. Text is upper case. The font is wide and its small digits read worse than its letters, so every number is one step larger than the mockup (+2 px at 1080) and one letter-spacing step wider than the mockup's: on the steps 3, 4, 6, 8 px, the mockup's spacing rounded to a step (3 at least), then the next step up (3 → 4, 4 → 6 px).

| Style | Mockup px | 1080 px | Weight | Letter spacing (px at 1080) | Token |
| --- | --- | --- | --- | --- | --- |
| End title | 24 (21 for a long title) | 66 (58) | Black | 4.15 | `--tracking-end-title` (`-long`) |
| Settings title | 20 | 55 | ExtraBold | 8.31 | `--tracking-settings-title` |
| HUD timer (digits) | 17 | 49 | Bold | 6.00 | `--tracking-hud-timer` |
| Stat value (digits) | 17 | 49 | ExtraBold | 4.00 | `--tracking-stat-value` |
| Reactor countdown, "6s" (digits) | 17 | 49 | ExtraBold | 4.00 | `--tracking-impact-value` |
| Button | 16 | 44 | Black | 5.54 | `--tracking-button` |
| HUD counter (digits) | 14 | 41 | ExtraBold | 4.00 | `--tracking-hud-counter` |
| Start hint | 14 | 39 | Bold | 3.32 | `--tracking-hint` |
| Settings value (digits) | 13 | 38 | ExtraBold | 4.00 | `--tracking-settings-value` |
| Damage number, "-1" (digits) | 13 | 38 | ExtraBold | 4.00 | `--tracking-hit` |
| Secondary button | 13 | 36 | Bold | 5.54 | `--tracking-button-secondary` |
| Lead mark, "!" | 13 | 36 | Black | 1.38 | `--tracking-lead-mark` |
| Small filled button, "OK · RESTART" | 12 | 33 | ExtraBold | 3.32 | `--tracking-button-small` |
| Stat label, subtitle | 11 | 30 | SemiBold | 4.15 | `--tracking-label` |
| Settings label | 11 | 30 | Bold | 4.15 | `--tracking-label` |
| Link | 10 | 28 | SemiBold | 4.15 | `--tracking-link` |
| Caption | 9 | 25 | SemiBold | 5.54 | `--tracking-caption` |
| "IMPACT" label | 8 | 22 | Bold | 2.77 | `--tracking-impact-label` |

Sizes are the `--text-*` tokens and spacing the `--tracking-*` tokens, one of each per style; the weights are the `--font-*` tokens' files.

Convoy Display's digits are proportional (a 1 is half as wide as a 0), and UI Toolkit in 6000.3 has no tabular figures. So a number that counts (the HUD timer and counter) sets each character in a cell of its own, every digit's cell as wide as the widest digit with its letter spacing (`DigitText`), and its digits don't shift as they change.

The table's letter spacing is what renders: the mockup's SVG letter spacing × 2.769 (1080 / 390; 0.5 where the mockup sets none), to two decimals, and for digits the step above it. UI Toolkit in 6000.3 reads a USS `letter-spacing` as hundredths of the font size, not px: the gap between letters grows by value × size / 100 (measured on the start hint). So each `--tracking-*` token holds 100 × the table's px / the style's size, rounded to one decimal: the start hint's 3.32 px at 39 is 8.5, the HUD timer's 6 px at 49 is 12.2. A style's size and its spacing change together.

## Glow
The world glows through Bloom: a colour meant to glow is an HDR colour above the Bloom threshold (0.9), so the bright outline bleeds and the dark body doesn't. Bloom is on the camera's post-processing and in the global Volume, the only effect there for now. If Bloom costs too much in a mobile browser, the fallback is a soft sprite behind each glowing shape.

I keep the halo tight, like the mockup's blur: Bloom intensity 0.5, scatter 0.3, at most 2 iterations from a half-resolution start, threshold 0.9. High-quality filtering is off: in a mobile browser it cost about 15 fps on average and about 20 fps in the 1 % lows. At 1080 × 2400 the haze fades into the background within about 7 px of a stroke, a robot's body stays dark (about (37, 7, 41) between its strokes), and the route's glow band keeps its colour. Wider settings (4 iterations from a quarter-resolution start, scatter 0.6) washed the robot bodies mauve and spread a haze about 70 px across the field.

UI text and plates glow with a coloured shadow, no offset: 4 px blur for small elements, 8 px for headings and buttons, 17 px for the end titles (mockup blurs of 1.6, 3 and 6 px; `--glow-m` holds the 8, `--glow-l` the 17). The Settings title takes 8 px. UI Toolkit in Unity 6000.3 has `text-shadow` but no `box-shadow` (it comes in 6000.7), so for now only text glows; plates, buttons and the start hint's finger don't. A text's shadow is limited by the font's SDF padding, so the end title doubles its halo with a second label behind it in the accent colour, and the end button gets a flat translucent plate 30 px past its edge in place of a glow (`--color-button-glow-win`, `--color-button-glow-loss`).

## Spacing, radii, hit size
- Spacing steps: 22, 44, 88 px (8, 16, 32 in the mockup); the HUD sits 39 px (14) from the safe-area edges.
- Radii: 8 px for the HUD's module icons (3, `--radius-xs`), 33 px for HUD plates and small buttons (12), 44 px for the stat card (16), 55 px for the Settings panel (20), 64 px for pills (23), 80 px for the 160 px high end-screen button (29 on a 58 high button: a full pill).
- Strokes: 4 px for the borders of the start hint's pill, the stat card and the Settings panel and for the hint's rings (1.5 in the mockup), 5.5 px for icons and the hint's disc (2) (`--stroke-m`, `--stroke-l`). The HUD plates and the gear button have thinner borders: 3 px (1.2 in the mockup, `--stroke-s`), as do the stats card's separators (1). The HUD's module icons have a 4 px outline (1.3); a destroyed module's is dashed, 8 px dashes with 6 px gaps (3 and 2, `--dash-s`, `--dash-gap-s`). The dial hint's track is dashed 11 px with 14 px gaps (4 and 5, `--dash-m`, `--dash-gap-m`), 5.5 px thick.
- Sliders: an 11 px track (4, `--stroke-track`) with round ends, the knob's border middle on a 50 px circle (r 9, `--size-knob`) with a 5.5 px border.
- Screens sit inside the safe area. Phones differ in height, so a screen's vertical places are fractions of the safe area's height, measured on the 390 × 844 mockup (the start hint's pill centre at 695 / 844 = 82.3 %); horizontal places and sizes are px of the 1080 panel. These layout values stay literals in each screen's USS; only shared values (colours, type, spacing, radii, strokes, timings) are tokens.
- A screen whose parts stack, such as the end screen's title, card and button, places one column by a fraction (its centre at 398 / 844 = 47.1 %) and keeps the mockup's gaps inside it in px, so on a shorter phone the parts don't run into each other.
- I set the `safe-area` element's insets to the safe rect, and every layer inside it fills it. A part of a screen that bleeds to the screen's edges, such as a veil, I put in a layer outside `safe-area`, before it in the document so it draws under the HUD.
- A layer that has to draw over the HUD, such as Settings with its veil, comes after `safe-area` and has a `safe-area` of its own inside it for its content.
- Every touch target is at least 122 px (44 pt). The one exception is the Settings "RESET TO DEFAULTS" link: 107 px high, all the room between the toggle's row and the buttons.
- A press up to 24 px outside a button still counts as a press on it, and not as a tap on the game (`--press-margin`).

## Motion
| What | Time |
| --- | --- |
| Screen fade in and out | 0.3 s |
| Start hint finger pulse: grows to 112 % and back, each way | 0.6 s (`--duration-hint-pulse`, `--scale-hint-pulse`) |
| Dial hint finger slides along its track, each way | 1.2 s (`--duration-hint-slide`) |
| Settings toggle thumb moves to the picked mode | 0.15 s (`--duration-toggle`) |
| End-screen Volume weight 0 → 1, on real time | 0.3 s (`ScreensConfig`) |
| End-screen title scales 1.25 → 1 and fades in, ease-out-back | 0.35 s (`--duration-end-title`, `--scale-end-title-from`) |
| End-screen subtitle fades in, 0.1 s after the title | 0.25 s (`--duration-end-subtitle`, `--delay-end-subtitle`) |
| End-screen card slides up 60 px and fades in, 0.15 s after the title | 0.3 s (`--duration-end-card`, `--delay-end-card`, `--translate-end-card-from`) |
| End-screen button scales 0.8 → 1 and fades in, ease-out-back, 0.3 s after the title | 0.3 s (`--duration-end-button`, `--delay-end-button`, `--scale-end-button-from`) |
| End-screen numbers count up from 0 once the card has landed, on real time, ease-out | 0.6 s after 0.45 s (`ScreensConfig`) |
| A button shrinks to 94 % while it is pressed | 0.08 s (`--duration-press`, `--scale-press`) |
| HUD timer turns red once the lead is 6 s from the reactor | 0.15 s (`--duration-timer-danger`; the 6 s in `ScreensConfig`) |
| HUD timer beat: grows to 115 % and back, each way; a beat every 0.8 s at 6 s to impact, every 0.3 s at impact, on game time | 0.12 s (`--duration-timer-beat`, `--scale-timer-beat`; the rhythm in `ScreensConfig`) |
| A destroyed module's icon pops to 135 % at once and eases back | 0.25 s (`--duration-module-pop`, `--scale-module-pop`) |
| The modules counter pops to 125 % and takes the accent colour at once, then eases back | 0.2 s (`--duration-counter-pop`, `--scale-counter-pop`) |
| Start hint pill rises 40 px into place as the hint comes in | 0.3 s (`--duration-hint-in`, `--translate-hint-from`) |
| Start hint leaves on the first touch | 0.15 s (`--duration-hint-out`) |
| Settings panel grows in from 90 %, ease-out-back | 0.25 s (`--duration-settings-in`, `--scale-settings-hidden`) |
| Settings panel shrinks back to 90 % and fades as the settings close | 0.15 s (`--duration-settings-out`) |
| Hit flash on a robot | 0.08 s (`LevelConfig`) |
| Hit-stop on a destroyed module | 40 ms (30–50, `FeelConfig`) |
| Camera shake: destroyed module, blast | 0.2 s, 0.35 s (`FeelConfig`) |
| Muzzle flash, recoil | 0.06 s, 0.1 s (`ShotFxConfig`) |
| Hit swell | 0.12 s (`LevelConfig`) |
| Impact pop | 0.1 s (`ShotFxConfig`) |
| Damage number, HP trail delay | 0.55 s, 0.25 s (`ShotFxConfig`) |
| Blast ring | 0.3 s (`BlastConfig`) |
| Lead mark's flight | 0.25 s (`LeadMarkConfig`) |
| Win slow motion | 0.6 s at 0.3 (`ReactorFxConfig`) |
| Restart guard: a press this soon after the end doesn't restart | 0.35 s (`SessionConfig`) |

Easings are the USS keywords written in each rule (`ease-out`, `ease-out-back`, `ease-in-out`), not tokens: I kept them out of `Tokens.uss` because they pair with a property in one rule and never change on their own.

A restart is instant: no transition between runs. The hit-stop and the slow motion set the time scale through one owner, and a pause resumes to whatever scale it holds.

## Balance
The brief gives a light robot about 3 HP and an armored one about 6, and a win in 25–35 s. With those, an accurate player won in 6–8 s, so I raised the HP: light 31, armored 62, explosive 17, at 1 damage a bullet and 6 shots a second, and a blast that takes 5 HP. The chain runs at 0.7 of the level's speed, so a convoy left alone reaches the reactor in about 57 s.
I doubled the HP over my first pass (16, 32, 9, with wins in 18–24 s) because a level must last 30–60 s, and slowed the chain so the convoy can't reach the reactor first; then I took about a fifth of the HP back, because at double HP an accurate bot won less than a second before the impact. Now an accurate bot (almost every shot lands, aim is instant) wins in 37–41 s, about 16 s before the impact.
The settings' defaults in `TuningConfig` are the balance: the convoy's size and explosives, the chain's speed, the blast's damage and reach and the fire rate live there alone, and the game reads them at each restart.
