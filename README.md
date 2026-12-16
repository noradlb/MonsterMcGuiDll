# monstermcGui

[![NuGet](https://img.shields.io/nuget/v/monstermcGui.svg)](https://www.nuget.org/packages/monstermcGui/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/monstermcGui.svg)](https://www.nuget.org/packages/monstermcGui/)

![monstermcGui welcome / activation screen](./FormsImage/Weclome.png)

**monstermcGui** is a commercial, hand-built control library for **VB.NET WinForms** applications targeting **.NET Framework 3.5 and newer**. Every control is written from scratch (no third-party UI toolkit underneath), follows a single consistent architecture, and is designed to drop straight into the Visual Studio WinForms designer — drag it from the Toolbox, set its properties in the Properties window, and it just works.

The library currently ships **120+ controls and components**, covering buttons, inputs, containers, data display, dialogs, window chrome/effects, animation helpers, and a full runtime localization/translation system.

> Designed and programmed entirely from scratch by **MONSTERMC** — [t.me/MONSTERMC](https://t.me/MONSTERMC)

---

## Table of contents

- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Quick start](#quick-start)
- [Architecture](#architecture)
- [Licensing model](#licensing-model)
- [Localization / translation system](#localization--translation-system)
- [Live design showcase](#live-design-showcase)
- [Controls reference](#controls-reference)
- [Support](#support)
- [License](#license)

---

## Features

- **120+ custom controls** — buttons, inputs, pickers, panels/containers, charts, data grids, progress/gauges, dialogs, window chrome (borderless forms, shadows, resize/drag), animated effects, and more.
- **One consistent design language** — every visual control shares the same base class, the same animation engine, and the same rounded/shadowed drawing helpers, so your whole UI looks like it belongs together without extra styling work.
- **Fully usable from the Toolbox** — every public control carries a `<ToolboxItem>` attribute and standard design-time property categories, so it behaves like any built-in WinForms control inside Visual Studio.
- **Smooth, lightweight animation** — hover states, expand/collapse, reveal-on-load, pulse/notification badges, etc. are all driven by a single shared ~60 fps animation engine rather than per-control timers.
- **Built-in runtime localization system** — scan every piece of text on a form, let the *end user of your compiled application* translate it from inside a nicely-styled window (no Visual Studio or source code required on their side), and export/import simple `.lang` files so the translation only has to be done once. See [Localization / translation system](#localization--translation-system).
- **.NET Framework 3.5 target** — works in older WinForms projects without requiring a framework upgrade.

## Requirements

- Visual Studio 2010 or newer (for the designer experience; any VB.NET-capable IDE works for pure code usage)
- A VB.NET WinForms project targeting **.NET Framework 3.5** or newer
- Windows (WinForms is a Windows-only UI framework)

## Installation

### Option A — NuGet (recommended)

Package page: **https://www.nuget.org/packages/monstermcGui/**

```powershell
Install-Package monstermcGui
```

or, with the .NET CLI:

```bash
dotnet add package monstermcGui
```

After installing, build your project once — the controls then appear automatically in the Visual Studio Toolbox (or add them manually via *Toolbox → right-click → Choose Items... → .NET Framework Components → Browse* to `monstermcGui.dll` inside your `packages` folder if they don't show up right away).

### Option B — Clone from source

```bash
git clone https://github.com/noradlb/MonsterMcGuiDll.git
```

Then add `src/monstermcGui.vbproj` as a project reference inside your solution, or build it and reference the resulting `monstermcGui.dll` directly.

## Quick start

A minimal `Program.vb` that starts a WinForms app the way this library expects (sharp rendering on scaled/4K screens, global error handling):

```vb
Imports System.Windows.Forms
Imports monstermcGui

Module Program

    <STAThread()>
    Public Sub Main()
        MGui.EnableHighDpi()   ' sharp drawing on 4K / scaled screens - call this FIRST
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Dim f As New MainForm()
        Application.Run(f)
    End Sub

End Module
```

Using a few controls purely in code (every control also works perfectly well dropped from the Toolbox with no code at all):

```vb
Imports System.Drawing
Imports System.Windows.Forms
Imports monstermcGui

Public Class MainForm
    Inherits Form

    Public Sub New()
        Text = "monstermcGui demo"
        ClientSize = New Size(420, 220)

        Dim card As New MCard()
        card.Location = New Point(20, 20)
        card.Size = New Size(380, 160)
        Controls.Add(card)

        Dim saveBtn As New MButton()
        saveBtn.Text = "Save"
        saveBtn.Location = New Point(20, 20)
        saveBtn.Size = New Size(120, 36)
        AddHandler saveBtn.Click, Sub(sender As Object, e As EventArgs)
                                       MessageBox.Show("Saved!")
                                   End Sub
        card.Controls.Add(saveBtn)
    End Sub

End Class
```

## Architecture

All visual controls share a small, consistent foundation:

- **`MControl`** — the shared `MustInherit` base class almost every visual control inherits from. It wires up tooltip support, click-animation hooks, the license-gate check, and a `WakeAnimation()` pattern that animated controls override to start themselves on the shared animation clock.
- **`Core.AnimationEngine`** — a single shared ~60 fps timer that drives every animated control's `IAnimatable.Advance(dtMs)` call, instead of each control running its own `Timer`. Inside the Visual Studio designer, animations fast-forward synchronously so controls still preview correctly without actually animating in the designer surface.
- **`Core.Easing`** — shared easing curves (e.g. `EaseInOutCubic`) and linear interpolation (`Lerp`) used by every animated control for consistent, natural-feeling motion.
- **`Core.GraphicsHelper`** / **`Core.GradientPainter`** — shared rounded-rectangle path building, drop-shadow rendering, and gradient painting, so every card/button/panel in the library is drawn with the same visual language.
- **`Diag`** — every control's `OnPaint` is wrapped in a try/catch that calls `Diag.PaintError`, so a drawing bug in one control shows an inline error instead of crashing your whole application.

You never need to touch any of the `Core` namespace directly — it's all wired up automatically by the controls that use it.

## Licensing model

monstermcGui uses a **design-time only** licensing model — it never blocks or disables anything at runtime in your compiled, shipped application:

- The first **7 days** after installing in a Visual Studio project are a **free trial** with full access to every control in the Toolbox.
- After the trial, an **activation code** (tied to your computer) is required to keep **adding new controls** to forms inside the designer.
- **Controls you've already placed on a form keep working forever**, trial or not, activated or not — nothing you've already built is ever disabled, and nothing license-related runs inside your compiled `.exe` unless you explicitly query it.
- You can optionally read the current license state from your own code if you want to show it somewhere (e.g. an About box): `MLicense.Status`, `MLicense.IsActivated`, `MLicense.StatusText`, `MLicense.DeviceId`.

To purchase or renew an activation code, contact **[t.me/MONSTERMC](https://t.me/MONSTERMC)**.

## Localization / translation system

monstermcGui ships a complete, self-contained localization system built from two pieces:

- **`MLanguageManager`** — a non-visual component (drop it on a form like a `Timer` or `ErrorProvider`) that uses reflection to find every translatable piece of text on your form (anything ending in `Text`, `Title`, `Description`, `Caption`, `Message`, `Header`, `Label`, `SubText`, `TimeText`, including nested custom collections such as an `MAccordion`'s sections), tracks each distinct string once, and can re-apply a translated version to every control that uses it.
- **`MLanguageSwitcher`** — a small visual control (pill buttons or a dropdown, your choice) that lets the user switch between the languages registered on an `MLanguageManager`.

The key idea: **your end user can translate the whole application themselves, from inside the compiled `.exe`, with no Visual Studio and no source code.** `MLanguageSwitcher` includes a small settings icon that opens a full, nicely-styled translation window (listing every piece of text found on the form, which control it belongs to, and an editable translation box per language) and lets them add new languages, edit translations, and export/import `.lang` files — all at runtime.

### Setting it up

```vb
Imports monstermcGui

Public Class MainForm
    Inherits Form

    Private ReadOnly langManager As New MLanguageManager()
    Private ReadOnly langSwitcher As New MLanguageSwitcher()

    Public Sub New()
        InitializeComponent()

        ' 1) Point the manager at this form and register the languages you support.
        langManager.TargetForm = Me
        langManager.Languages.Add("en", "English", isRightToLeft:=False)
        langManager.Languages.Add("ar", "العربية", isRightToLeft:=True)

        ' 2) Scan the form once - this finds every translatable string.
        langManager.Scan()

        ' 3) Drop the switcher anywhere on the form and point it at the manager.
        langSwitcher.LanguageManager = langManager
        langSwitcher.Location = New Point(12, 12)
        langSwitcher.Size = New Size(160, 30)
        Controls.Add(langSwitcher)
    End Sub

End Class
```

That's it — at runtime, the user clicks the switcher to change languages, or clicks its settings icon to open the translation editor and type translations for every piece of text themselves. Once they've translated everything, they can export a `.lang` file and you (or they) can ship it alongside the application so it's never re-translated from scratch again:

```vb
' Save the current set of translations for one language to a plain-text .lang file
langManager.ExportLanguage("ar", "arabic.lang")

' Load a previously exported (or hand-edited) .lang file back in
langManager.ImportLanguage("arabic.lang")

' Automatically load/save translations from a folder next to the app on every run
langManager.AutoLoad = True
langManager.AutoSave = True
```

Each language can independently be marked right-to-left (`MLanguageDefinition.IsRightToLeft`) — when the user switches to one, the manager sets the form's `RightToLeft` / `RightToLeftLayout` accordingly.

See the [`MLanguageManager`](#mlanguagemanager) and [`MLanguageSwitcher`](#mlanguageswitcher) entries in the controls reference below for the full property list.

## Live design showcase

The best way to see what monstermcGui actually looks like in a real application is the included demo solution, **[`monstermcGui Test Desgin Libary`](./monstermcGui%20Test%20Desgin%20Libary)**, shipped right in this repository alongside the library source. It's a single Visual Studio solution containing ~20 complete, realistic forms, each built entirely with monstermcGui controls to show off a different style and use case — dashboards, chat UIs, admin tools, a POS screen, a sign-in screen, and more.

| Form | What it demonstrates |
|---|---|
| `FormAuroraSignIn` | A modern animated sign-in / login screen |
| `FormChatMessenger` / `FormPulseChat` | Chat/messenger-style UIs (message bubbles, avatars, input bar) |
| `FormCleanPulse` | A clean, minimal dashboard layout |
| `FormLinkForge` | A tools/utility-style layout with linked actions |
| `FormLuminaWalls` | Gradient panels, glow and background-effect components in action |
| `FormNetTools` | A network/diagnostics utility layout |
| `FormNovaBrowser` | A browser-style shell UI (address bar, nav buttons, content area) |
| `FormNovaDashboard` / `FormSysDashboard` / `AccountingDashboardForm` | Data-heavy dashboards (charts, grids, KPI cards) |
| `FormPrismShowcase` | A general component gallery/showcase layout |
| `FormProjectHub` | A project/task hub-style layout |
| `FormRemoteAdminTool` / `FormRemoteTool` | Admin/remote-management tool UIs |
| `FormSandwichPOS` | A point-of-sale (POS) screen example |
| `FormSunsetStudio` | A themed creative/studio-style layout |
| `FormTaskManager` | A task/to-do management UI |
| `FormTopRanking` | A leaderboard/ranking-style layout |
| `Forms Viewer` | A simple launcher to browse between all of the demo forms above |

Screenshots of these forms are also available in the [`FormsImage`](./FormsImage) folder of this repository.

**To run the showcase yourself:**

```bash
git clone https://github.com/noradlb/MonsterMcGuiDll.git
```

Then open `monstermcGui Test Desgin Libary.sln` in Visual Studio, build, and run — start from `Forms Viewer` to jump between every demo form, or open any individual form listed above directly from Solution Explorer.

## Controls reference

Every public control and component in the library, in alphabetical order by source file. Internal/design-time-only support files are noted briefly rather than given a full entry.

### MAccordion

A FAQ-style collapsible accordion: a stack of headers that expand to reveal body text, with optional single-expand behavior and an animated height transition. Sections are managed through a `Sections` collection of `MAccordionSection` (`HeaderText`, `BodyText`, `Expanded`) items.

**Inherits:** `MControl`

**Key properties:**
- `Sections As MAccordionSectionCollection` — the list of sections (add with `Sections.Add(header, body)`)
- `SingleExpand As Boolean` — only one section open at a time (default True)
- `Animate As Boolean` — animate expand/collapse (default True)
- `AnimationDuration As Integer` — animation length in ms (default 220)
- `HeaderHeight As Integer` — height of each header row (default 42)
- `Spacing As Integer` — gap between sections (default 6)
- `CornerRadius As Integer` — corner rounding (default 8)
- `HeaderColor As Color` — header background
- `HeaderHoverColor As Color` — header background on hover
- `HeaderExpandedColor As Color` — header background when expanded
- `HeaderTextColor As Color` — header text color
- `HeaderTextColorExpanded As Color` — header text color when expanded
- `BodyColor As Color` — body background
- `BodyTextColor As Color` — body text color
- `BorderColor As Color` — border color
- `ChevronColor As Color` — chevron arrow color

**Example:**
```vb
Dim acc As New MAccordion()
acc.Sections.Add("What is monstermcGui?", "A light WinForms control library.")
acc.Sections.Add("Is it free?", "Check the license terms.")
acc.SingleExpand = True
acc.Expand(0)
```

### MAvatarGroup

A row of overlapping circular avatars, Slack/Discord-style, with an overflow bubble showing a "+N" count when there are more avatars than fit. Avatars are managed through an `Avatars` collection of `MAvatarItem` (`Name`, `Image`, `Color`, `Tag`) items.

**Inherits:** `MControl`

**Key properties:**
- `Avatars As MAvatarItemCollection` — the avatars to display
- `AvatarSize As Integer` — diameter of each avatar (default 36)
- `Overlap As Integer` — pixel overlap between avatars (default 12)
- `MaxVisible As Integer` — how many avatars to show before overflowing (0 = show all)
- `RingColor As Color` — ring around each avatar
- `RingWidth As Integer` — ring thickness (default 2)
- `OverflowBackColor As Color` — background of the "+N" bubble
- `OverflowTextColor As Color` — text color of the "+N" bubble
- `AutoSizeToContent As Boolean` — control resizes itself to fit (default True)
- `HoverLift As Boolean` — avatar lifts slightly on hover (default True)

**Key events:**
- `AvatarClick As EventHandler(Of MAvatarClickEventArgs)` — raised when an avatar is clicked (`Avatar`, `Index`)
- `OverflowClick As EventHandler` — raised when the "+N" overflow bubble is clicked

**Example:**
```vb
Dim grp As New MAvatarGroup()
grp.Avatars.Add(New MAvatarItem() With {.Name = "Ann"})
grp.Avatars.Add(New MAvatarItem() With {.Name = "Bob"})
grp.MaxVisible = 3
AddHandler grp.AvatarClick, Sub(s, e) MessageBox.Show(e.Avatar.Name)
```

### MBadge

A small notification badge that anchors itself to the corner of another control and automatically repositions when that control moves, resizes, or changes visibility.

**Inherits:** `MControl`

**Key properties:**
- `AnchorControl As Control` — the control this badge is attached to
- `Corner As MBadgeCorner` — which corner to sit on (TopRight/TopLeft/BottomRight/BottomLeft, default TopRight)
- `OffsetX As Integer` / `OffsetY As Integer` — fine position offset (default 0)
- `Value As Integer` — the number shown (default 0)
- `MaxValue As Integer` — values above this show "99+"-style text (default 99)
- `ShowZero As Boolean` — show the badge when Value is 0 (default False)
- `Dot As Boolean` — show a plain dot instead of a number (default False)
- `Text As String` — overrides Value with free text when set
- `RingColor As Color` — border ring around the badge
- `RingWidth As Integer` — ring thickness (default 2)
- `PulseAnimation As Boolean` — animated pulsing highlight (default False)

**Example:**
```vb
Dim badge As New MBadge()
badge.AnchorControl = btnInbox
badge.Corner = MBadgeCorner.TopRight
badge.Value = 5
badge.Visible = True
```

### MBubbleTypes (enum/support types)

This file defines no control of its own; it only holds public enums used to configure a bubble/particle-emitter effect elsewhere in the library, plus an internal `MBubbleShapes` path-cache helper (excluded as internal support):
- `MBubbleShape` — Heart, Circle, Bubble, Star, Sparkle, Diamond, Square, Triangle, Flower, Mixed, Image
- `MBubbleMotion` — Auto, Up, Down, Left, Right, Burst, Fountain, Spiral
- `MBubbleTargetEdge` — Top, Bottom, Left, Right, Center, Inside
- `MBubbleFill` — Solid, Outline, Glow, Glass
- `MBubbleColorMode` — Fixed, Palette, Random, Rainbow, Fade
- `MBubblePreset` — Custom, Love, Bubbles, Confetti, Fireworks, Snow, Stars, Embers, Sakura

### MButton

A modern flat button with rounded corners, hover/press color and scale animation, optional image, and an optional soft drop shadow (built asynchronously off the UI thread).

**Inherits:** `MControl`

**Key properties:**
- `BorderRadius As Integer` — corner rounding (default 8)
- `BorderThickness As Integer` — border width (default 0)
- `FillColor As Color` — normal fill color
- `HoverColor As Color` — fill color on hover
- `PressedColor As Color` — fill color while pressed
- `BorderColor As Color` — border color
- `DisabledFillColor As Color` / `DisabledTextColor As Color` — colors when disabled
- `ShadowSize As Integer` — soft shadow size, 0 = none (default 0)
- `ShadowColor As Color` — shadow color
- `AnimationDuration As Integer` — hover/press animation time in ms (default 150)
- `Image As Image` — optional icon
- `ImageSize As Integer` — icon size (default 20)
- `ImageSpacing As Integer` — gap between icon and text (default 8)
- `TextAlign As HorizontalAlignment` — text alignment (default Center)
- `DialogResult As DialogResult` — result returned when used on a dialog form
- ...and more.

**Example:**
```vb
Dim btn As New MButton()
btn.Text = "Save"
btn.BorderRadius = 10
btn.FillColor = Color.FromArgb(37, 99, 235)
AddHandler btn.Click, Sub(s, e) MessageBox.Show("Saved")
```

### MButtonHoverEffect

A flat, modern button whose border/underline/corners are drawn by a border-trace style animation on hover, with a configurable rolling text effect; implements full button semantics (Click, keyboard, mnemonics, DialogResult).

**Inherits:** `MControl`

**Key properties:**
- `Text As String` — button text (default "BUTTON")
- `BackColor As Color` — overridden, default Transparent
- `ColorNone As Color` / `ColorHover As Color` — border colors, idle/hover
- `TextHoverColor As Color` — text color on hover
- `FillHoverColor As Color` — fill color on hover
- `DisabledColor As Color` — color when disabled
- `HoverEffect As MHoverEffectStyle` — None, LineDraw, BorderTrace, Underline, Corners, SideBars, SlideFill, CenterFill (default LineDraw)
- `TextEffect As MHoverTextEffect` — None, Fade, RollUp, RollDown, Zoom (default RollUp)
- `LineThickness As Integer` — border line thickness (default 2)
- `BarLength As Integer` — length of the side bars effect (default 20)
- `ShowSideBars As Boolean` (default True), `ShowBorder As Boolean` (default False)
- `CornerRadius As Integer` — corner rounding (default 0)
- `AnimationDuration As Integer` — animation time in ms (default 450)
- `Selected As Boolean` — "active" toggle state (default False)
- `TextAlign As ContentAlignment` — text alignment (default MiddleCenter)
- `DialogResult As DialogResult`

**Example:**
```vb
Dim btn As New MButtonHoverEffect()
btn.Text = "Continue"
btn.HoverEffect = MHoverEffectStyle.Underline
btn.TextEffect = MHoverTextEffect.RollUp
```

### MButtonHoverEffectPlus

The "Plus" version of MButtonHoverEffect: 15 hover effects, 6 text effects, 8 built-in color presets, gradient fills, an icon/arrow, glow and spotlight effects, and a press effect.

**Inherits:** `MControl`

**Key properties:**
- `Text As String` — button text
- `Preset As MHoverPreset` — Custom, Pink, Neon, Ocean, Sunset, Mint, Gold, Mono, Candy (default Pink)
- `ColorNone As Color` / `ColorHover As Color` — border colors
- `TextHoverColor As Color`, `FillHoverColor As Color`, `FillHoverColor2 As Color` — hover/gradient colors
- `GlowColor As Color` — glow effect color
- `HoverEffect As MHoverPlusStyle` — e.g. LineDraw, Orbit, GlowBorder, Pulse, Ripple, Spotlight, Shine (default LineDraw)
- `TextEffect As MHoverPlusText` — None, Fade, RollUp, RollDown, Zoom, Shrink, Slide (default RollUp)
- `FillDirection As MFillDirection` — Auto, FromLeft, FromRight, FromTop, FromBottom
- `LineThickness As Integer` (default 2), `BarLength As Integer` (default 20)
- `CornerRadius As Integer` (default 0), `GlowSize As Integer` (default 6), `SpotlightSize As Integer` (default 90)
- `ShowArrow As Boolean`, `Image As Image`, `ImagePlacement As MImagePlacement` (Start/End)
- `PressEffect As Boolean` (default False)
- `AnimationDuration As Integer` (default 450), `AnimationEasing As MEasing`
- `Selected As Boolean`, `TextAlign`, `DialogResult`
- ...and more.

**Example:**
```vb
Dim btn As New MButtonHoverEffectPlus()
btn.Text = "Get started"
btn.Preset = MHoverPreset.Ocean
btn.HoverEffect = MHoverPlusStyle.GlowBorder
btn.ShowArrow = True
```

### MCard

A rounded, shadowed "product card" / profile card with an optional top image, bold title, dimmer description text, and an optional action button; lifts and deepens its shadow on hover.

**Inherits:** `MControl`

**Key properties:**
- `Title As String` — card title (default "Title")
- `Description As String` — body text (default "A short description goes here.")
- `Image As Image` — optional top image
- `ImageHeight As Integer` — height of the image area (default 120)
- `ShowButton As Boolean` — show the action button (default True)
- `ButtonText As String` — button label (default "Learn more")
- `ButtonColor As Color` / `ButtonHoverColor As Color` / `ButtonTextColor As Color`
- `CardColor As Color` — card background
- `TitleColor As Color` / `DescriptionColor As Color`
- `BorderColor As Color` / `BorderWidth As Integer` (default 1)
- `CornerRadius As Integer` (default 14)
- `ShadowColor As Color`
- `HoverLift As Boolean` — lift + deeper shadow animation on hover (default True)

**Key events:**
- `ButtonClick As EventHandler` — raised instead of Click when the action button area is clicked

**Example:**
```vb
Dim card As New MCard()
card.Title = "Pro Plan"
card.Description = "Everything you need to get started."
card.ButtonText = "Choose plan"
AddHandler card.ButtonClick, Sub(s, e) MessageBox.Show("Chosen")
```

### MChart

A line/area/bar/pie/donut chart with an entrance animation and hover tooltips. Data is supplied as named series via a `Series` collection of `MChartSeries` (`Name`, `Color`, `Values`).

**Inherits:** `MControl`

**Key properties:**
- `Series As MChartSeriesCollection` — the chart's data series (`Series.Add(name, ParamArray values)`)
- `CategoryLabels As String()` — labels for the x-axis/categories
- `ChartType As MChartType` — Line, Area, Bar, Pie, Donut (default Bar)
- `Preset As MChartPreset` — Custom, Light, Dark, Ocean, Sunset (default Light)
- `CornerRadius As Integer` (default 12)
- `Title As String` (default "Chart"), `ShowTitle As Boolean` (default True)
- `ShowGrid As Boolean` (default True), `ShowValueLabels As Boolean` (default False)
- `Smooth As Boolean` — smoothed line/area curves (default False)
- `DonutHoleRatio As Single` — donut hole size (default 0.55)
- `GridColor As Color`, `AxisColor As Color`, `TextColor As Color`
- `ShowLegend As Boolean` (default True), `LegendPosition As MChartLegendPosition` — None, Bottom, Right (default Bottom)
- `Animate As Boolean` (default True), `AnimationDuration As Integer` (default 650)

**Example:**
```vb
Dim chart As New MChart()
chart.ChartType = MChartType.Donut
chart.Series.Add("Sales", 10, 25, 15, 30)
chart.CategoryLabels = New String() {"Q1", "Q2", "Q3", "Q4"}
```

### MCheckBox

A modern animated check box with a rounded or circular box, animated tick mark, hover halo, three-state support, and keyboard interaction.

**Inherits:** `MControl`

**Key properties:**
- `Checked As Boolean`
- `CheckState As CheckState` — Unchecked/Checked/Indeterminate (default Unchecked)
- `ThreeState As Boolean` (default False)
- `AutoCheck As Boolean` (default True)
- `BoxSize As Integer` (default 20)
- `BoxShape As MCheckShape` — Rounded or Circle (default Rounded)
- `BoxRadius As Integer` (default 5)
- `BorderThickness As Integer` (default 2)
- `BorderColor As Color` / `HoverBorderColor As Color`
- `BoxBackColor As Color`, `CheckedColor As Color`, `CheckMarkColor As Color`
- `CheckMarkThickness As Single` (default 2.4)
- `HoverHalo As Boolean` (default True)
- `DisabledColor As Color` / `DisabledTextColor As Color`
- `AnimationDuration As Integer` (default 140)
- `BoxSide As MBoxSide` — Left or Right (default Left)
- `TextGap As Integer` (default 8)
- `AutoFit As Boolean` (default False)

**Key events:**
- `CheckedChanged As EventHandler`
- `CheckStateChanged As EventHandler`

**Example:**
```vb
Dim cb As New MCheckBox()
cb.Text = "I agree to the terms"
cb.BoxShape = MCheckShape.Circle
AddHandler cb.CheckedChanged, Sub(s, e) btnSubmit.Enabled = cb.Checked
```

### MChip

A chip/tag component: pill shape, optional leading icon, optional selectable "filter chip" state with a check tick, and an optional close button. Inherits colors, shadow, click animation and text alignment from `MButton`.

**Inherits:** `MButton`

**Key properties:**
- `Checkable As Boolean` — enables Selected toggling (default False)
- `Selected As Boolean` (default False)
- `SelectedFillColor As Color` / `SelectedTextColor As Color`
- `ShowTick As Boolean` — show a check tick when selected (default False)
- `ShowClose As Boolean` — show a close "x" button (default False)
- `CloseButtonSize As Integer` (default 16)
- `CloseColor As Color` / `CloseHoverColor As Color`
- `RemoveOnClose As Boolean` — remove the chip from its parent when closed (default False)
- `AutoFit As Boolean` (default False)

**Key events:**
- `SelectedChanged As EventHandler`
- `CloseClicked As EventHandler`

**Example:**
```vb
Dim chip As New MChip()
chip.Text = "VB.NET"
chip.Checkable = True
chip.ShowClose = True
AddHandler chip.CloseClicked, Sub(s, e) CType(s, MChip).Parent.Controls.Remove(chip)
```

### MCircleButton

A circular avatar-style button that always stays a perfect circle; shows a clipped picture, an optional gradient ring with a gap, hover/press overlays, an initials fallback, and a status badge with optional progress ring.

**Inherits:** `MImageButton`

**Key properties:**
- `KeepSquare As Boolean` — forces Width = Height (default True)
- `RingThickness As Integer` (default 3), `RingGap As Integer` (default 3)
- `RingColor As Color` / `RingColor2 As Color` — ring gradient colors
- `HoverRingColor As Color` / `HoverRingColor2 As Color`
- `RingGradientAngle As Single` (default 45.0)
- `PlaceholderColor As Color`
- `ShowInitials As Boolean` (default True) — initials fallback when no image
- `HoverOverlay As Boolean` / `PressOverlay As Boolean`
- `BadgeVisible As Boolean` (default False), `BadgeColor As Color`, `BadgeBorderColor As Color`
- `BadgeSize As Integer` (default 0 = auto), `BadgeCorner As BadgePosition` (default BottomRight)
- `ShowProgress As Boolean` (default False), `Progress As Single` (0-100), `ProgressColor As Color`
- `IsBusy As Boolean` (default False)
- `CheckOnClick As Boolean` / `Checked As Boolean` (default False)
- `BadgeText As String`, `BadgePulse As Boolean` (default False)
- ...and more.

**Key events:**
- `CheckedChanged As EventHandler`

**Example:**
```vb
Dim avatar As New MCircleButton()
avatar.Image = My.Resources.Profile
avatar.RingThickness = 3
avatar.BadgeVisible = True
avatar.BadgeColor = Color.LimeGreen
```

### MCircleComboBox

A round combo box: a circle (showing a picture, initials or text of the chosen item) with a ring, an arrow badge, and an animated drop-down list; inherits all item/filter/keyboard functionality from `MComboBox`.

**Inherits:** `MComboBox`

**Key properties:**
- `ContentMode As MCircleContent` — Auto, Image, Initials, Text (default Auto)
- `RingThickness As Integer` (default 3), `RingColor As Color`, `RingGradientColor As Color`, `RingGap As Integer` (default 3)
- `FaceColor As Color` / `FaceGradientColor As Color`
- `AvatarColor As Color`
- `ShowShadow As Boolean` (default False)
- `GlowWhenOpen As Boolean` (default False)
- `ShowFocusRing As Boolean` (default True)
- `BadgePosition As MBadgePosition` — BottomRight, Bottom, BottomLeft, None (default BottomRight)
- `BadgeColor As Color` / `BadgeBorderColor As Color`
- `BadgeSize As Integer` (default 0)
- `ShowCaption As Boolean` (default False), `CaptionGap As Integer` (default 4)
- `HoverScale As Single` (default 0.0)
- `SelectionEffect As MCircleSelectEffect` — None, Pop, Spin
- `DropDownAlign As HorizontalAlignment` (default Center)

**Example:**
```vb
Dim cc As New MCircleComboBox()
cc.Items.Add("Alice")
cc.Items.Add("Bob")
cc.ContentMode = MCircleContent.Initials
cc.SelectionEffect = MCircleSelectEffect.Pop
```

### MCirclePictureBox

A round avatar/profile picture control that keeps itself square and adds a solid or gradient ring (optionally spinning), story-style ring segments with a "seen" state, a progress ring, and an initials fallback. Inherits all picture, blur, crop and caching features from `MPictureBoxPlus`.

**Inherits:** `MPictureBoxPlus`

**Key properties:**
- `KeepSquare As Boolean` (default True)
- `RingThickness As Integer` (default 0), `RingGap As Integer` (default 3)
- `RingColor As Color` / `RingGradientColor As Color`
- `RingSpin As Boolean` (default False), `RingSpinSpeed As Single` (default 120.0)
- `RingSegments As Integer` (default 0) — "story" style ring segments
- `RingSegmentGap As Single` (default 10.0)
- `RingSeenSegments As Integer` (default 0), `RingSeenColor As Color`
- `ShowProgress As Boolean` (default False), `ProgressValue As Single` (0-100), `ProgressColor As Color`
- `ShowProgressText As Boolean` (default False)
- `PersonName As String` (default "") — used to derive initials/auto-color
- `InitialsColor As Color` / `InitialsTextColor As Color`

**Example:**
```vb
Dim pic As New MCirclePictureBox()
pic.PersonName = "Jane Doe"
pic.RingThickness = 3
pic.RingSegments = 4
pic.RingSeenSegments = 2
```

### MCircleProgressBar

A circular progress bar / radial gauge with a smoothly animated value, configurable start angle and sweep, clockwise/counter-clockwise direction, round caps, gradient fill, color-by-value thresholds, a buffer arc, segments and ticks, an end knob, glow, center text with subtext, and an indeterminate spinner mode.

**Inherits:** `MControl`

**Key properties:**
- `Value As Single`, `Minimum As Single` (default 0.0), `Maximum As Single` (default 100.0)
- `BufferValue As Single` — secondary "buffered" arc
- `AnimationDuration As Integer` (default 400)
- `StartAngle As Single` (default -90.0), `SweepAngle As Single` (default 360.0)
- `ReverseDirection As Boolean` (default False)
- `Thickness As Integer` (default 12), `RoundCaps As Boolean` (default True)
- `TrackColor As Color`, `BarColor As Color`, `BarGradientColor As Color`
- `ColorByValue As Boolean` (default False) with `LowColor As Color` / `MidColor As Color` / `HighColor As Color`
- `SegmentCount As Integer` (default 0), `TickCount As Integer` (default 0)
- `ShowKnob As Boolean` (default False), `GlowSize As Integer` (default 0)
- `Indeterminate As Boolean` (default False)
- `Interactive As Boolean` — allow dragging/keyboard to change the value (default False)
- `ShowText As Boolean` (default True), `TextFormat As String` (default "{0}%"), `SubText As String`
- `Percentage As Single` (ReadOnly)
- ...and more.

**Key events:**
- `ValueChanged As EventHandler`
- `Completed As EventHandler`
- `UserValueChanged As EventHandler`

**Example:**
```vb
Dim ring As New MCircleProgressBar()
ring.Maximum = 100
ring.Value = 0
ring.Increment(25)
AddHandler ring.Completed, Sub(s, e) MessageBox.Show("Done!")
```

*MClickAnimation.vb — internal support file, not used directly by consumers.* (It is a `NotInheritable` settings/property-bag class — not `Inherits Control/UserControl/Component/Form` and has no `ToolboxItem` attribute — used as a configuration object by button-like controls' click-effect system. It does define the public enums `MClickEffectKind`, `MClickTrigger`, `MClickOrigin` and `MEasing`, referenced by the click/hover animation systems throughout the library.)

### MCloseForm

A component (drop it in the component tray, like a Timer) that plays one of 17 closing animations on a target form, then closes it, hides it, or exits the application.

**Inherits:** `Component`

**Key properties:**
- `TargetForm As Form` — the form to animate
- `Style As MCloseStyle` — Fade, Shrink, Pop, ZoomOut, SlideDown, SlideUp, SlideLeft, SlideRight, Collapse, Iris, Blinds, Tiles, Drop, Flip, Spin, Wipe, Pixelate (default Fade)
- `Duration As Integer` — ms, clamped 100-5000 (default 450)
- `Ease As MCloseEase` — Auto, Linear, EaseIn, EaseOut, EaseInOut (default Auto)
- `Action As MCloseFormAction` — CloseForm, HideForm, ExitApplication (default CloseForm)
- `InterceptClosing As Boolean` — hook the form's normal Closing to play the animation first (default False)
- `AccentColor As Color` (default White)
- `IsRunning As Boolean` (ReadOnly)

**Key events:**
- `Starting As CancelEventHandler`
- `Finished As EventHandler`

**Example:**
```vb
Dim closer As New MCloseForm()
closer.TargetForm = Me
closer.Style = MCloseStyle.ZoomOut
closer.Action = MCloseFormAction.CloseForm
closer.Start()
```

### MColorDialog

A drop-in replacement for `System.Windows.Forms.ColorDialog`: place it in the component tray like a Timer, then call `ShowDialog` to let the user pick a color, which is returned in `.Color`.

**Inherits:** `Component`

**Key properties:**
- `Color As Color`
- `Title As String`
- `SolidColorOnly As Boolean` (default False)
- `AllowFullOpen As Boolean` (default True)
- `AnyColor As Boolean` / `FullOpen As Boolean` / `ShowHelp As Boolean` — kept for ColorDialog compatibility, ignored
- `SavedColors As String`
- `CustomColors As Integer()` — ColorDialog-compatible custom color slots
- `Theme As MColorTheme` — Default, Light, Midnight, Ocean, Sunset, Mint (default Default)
- `AccentColor As Color`
- `CornerRadius As Integer` (default 12)
- `ShowApplyButton As Boolean` (default False)
- `Animation As Boolean` (default False)
- `ShowShadow As Boolean` (default False)
- `Texts As MColorDialogTexts` (ReadOnly) — translatable button/tab text bag

**Key events:**
- `ColorChanging As EventHandler(Of MColorChangingEventArgs)`
- `Apply As EventHandler(Of MColorChangingEventArgs)`

**Example:**
```vb
Dim dlg As New MColorDialog()
dlg.Color = Color.Red
If dlg.ShowDialog(Me) = DialogResult.OK Then
    lblSample.BackColor = dlg.Color
End If
```

### MColorLab

A color-tool control that works off a current `Color`: Harmony (7 color-wheel schemes), Shades, Mixer (RGB/Light/HSL/Lab/Paint with 8 blend modes), Contrast (WCAG), Vision (color-blindness simulation), Names (48 named colors with nearest-name lookup), and Palettes. Clicking a swatch sets `Color` and raises `ColorChanged`; double-click copies the hex code.

**Inherits:** `Control`

**Key properties:**
- `Color As Color`
- `Page As Integer` — selects the active tool page, 0-6 (Harmony, Shades, Mixer, Contrast, Vision, Names, Palettes)

**Key events:**
- `ColorChanged As EventHandler`

**Example:**
```vb
Dim lab As New MColorLab()
lab.Color = Color.SteelBlue
lab.Page = 2 ' Mixer
AddHandler lab.ColorChanged, Sub(s, e) lblPreview.BackColor = lab.Color
```

### MColorManager

A component that scans every color used by a form and its controls (via reflection, counting only explicitly-set colors), lists each distinct color once, and live-updates every place that color is used when you change it — a reusable theming/dark-mode engine.

**Inherits:** `Component`

**Key properties:**
- `TargetForm As Form`
- `Enabled As Boolean` (default True)
- `Items As MColorItemCollection` (ReadOnly) — the discovered colors, as `MColorItem` (`Name`, `Original`, `Color`, `Enabled`, `Usage`, `UsageCount`, `IsChanged`)
- `LiveUpdate As Boolean` (default True)
- `ExcludedNames As String` — comma-separated list of colors to skip
- `SettingsFile As String`
- `AutoLoad As Boolean` / `AutoSave As Boolean` (default False)
- `IncludeSystemColors As Boolean` (default True)
- `IncludeLibraryDefaults As Boolean` (default True)
- `Scope As MColorScope` — ThisForm or AllOpenForms

**Key events:**
- `ColorsApplied As EventHandler`
- `Scanned As EventHandler`

**Example:**
```vb
Dim mgr As New MColorManager()
mgr.TargetForm = Me
mgr.Scan()
mgr.ApplyPreset(MColorPreset.Dark)
```

### MColorPicker

A complete color chooser in a single control: a color wheel with a brightness bar, a palette, a recent/saved colors list, an eyedropper (screen pixel pick), RGB/HSL/Alpha sliders with live gradients, a hex box, and numeric boxes. A companion `MColorPickerDialog.Pick(owner, color, allowAlpha, onChange)` shared helper also exists, wrapping this control plus `MColorLab` in a ready-made OK/Cancel dialog with Picker/Mixer tabs.

**Inherits:** `Control`

**Key properties:**
- `Color As Color`
- `OriginalColor As Color` — shown in a strip, click to revert
- `AllowAlpha As Boolean` (default True)
- `ShowHsl As Boolean` (default True)
- `ShowPalette As Boolean` (default True)
- `ShowSaved As Boolean` (default True)
- `SavedColors As String`

**Key events:**
- `ColorChanged As EventHandler`

**Example:**
```vb
Dim picker As New MColorPicker()
picker.Color = Color.Orange
AddHandler picker.ColorChanged, Sub(s, e) pnlPreview.BackColor = picker.Color

Dim chosen As Color = Color.White
If MColorPickerDialog.Pick(Me, chosen, True, Nothing) = DialogResult.OK Then
    pnlPreview.BackColor = chosen
End If
```

### MColorSettingsPanel

Drop this on a form and it fills itself with a ready-made "color settings" page: every distinct color used in the target form listed as a row (checkbox, click-to-pick swatch, name, usage, hex, Reset link), plus one-click presets (Dark, Light, Invert, Grayscale, Sepia, Warm, Cool, HighContrast) with optional Hue/Saturation/Brightness sliders. Internally wraps an `MColorManager`.

**Inherits:** `Control`

**Key properties:**
- `Items As MColorItemCollection` (ReadOnly) — delegates to the internal manager
- `TargetForm As Form`
- `Scope As MColorScope` — ThisForm or AllOpenForms (default ThisForm)
- `LiveUpdate As Boolean` (default True)
- `ExcludedNames As String`
- `IncludeLibraryDefaults As Boolean` (default True)
- `IncludeSystemColors As Boolean` (default True)
- `SettingsFile As String`
- `AutoLoad As Boolean` / `AutoSave As Boolean` (default False)
- `ShowPresets As Boolean` (default True)
- `ShowAdjust As Boolean` — show Hue/Saturation/Brightness sliders (default False)
- `ShowButtons As Boolean` (default True)
- `RowHeight As Integer` (default 36)
- `Style As MColorPanelStyle` — Classic, Cards, Tiles, Gradient, Glow, Minimal (default Classic)
- `AccentColor As Color`
- `CornerRadius As Integer` (default 10)
- `ShowUsage As Boolean` (default True)
- `Manager As MColorManager` (ReadOnly) — the underlying color manager

**Example:**
```vb
Dim panel As New MColorSettingsPanel()
panel.Dock = DockStyle.Fill
panel.TargetForm = Me
panel.Style = MColorPanelStyle.Cards
Me.Controls.Add(panel)
```

### MComboBox

A light, modern combo box: a rounded field (outlined, underlined or filled) with an optional floating label, and an animated drop-down list supporting images, descriptions, group headers, separators, smooth scrolling, a gliding hover highlight, type-to-filter, a clear button and full keyboard support. Items are `MComboItem` objects (`Text`, `Description`, `Image`, `Accent`, `Enabled`, `IsHeader`, `SeparatorBefore`, `Tag`) held in an `Items` collection.

**Inherits:** `MControl`

**Key properties:**
- `Items As MComboItemCollection` — the list's items
- `ItemsText As String` — items as plain text, one per line (`Text|Description`, `#Title` for a header)
- `SelectedIndex As Integer` (default -1)
- `SelectedItem As MComboItem`
- `SelectedValue As Object` (ReadOnly) — the `Tag` of the selected item
- `DroppedDown As Boolean` (ReadOnly)
- `ComboStyle As MComboStyle` — Outlined, Underlined, Filled (default Outlined)
- `ArrowStyle As MComboArrow` — Chevron, Triangle, None (default Chevron)
- `PlaceholderText As String`
- `LabelText As String` — floating label text
- `ShowImages As Boolean` (default True)
- `ItemHeight As Integer` (default 32)
- `MaxDropDownItems As Integer` (default 8)
- `DropDownWidth As Integer` (default 0 = same as field)
- `ShowDescriptions As Boolean` (default True)
- `TypeToFilter As Boolean` (default False)
- `AllowClear As Boolean` (default False)
- ...and more (border/field/drop-down colors, `BorderRadius`, `AnimationDuration`, `DropDownAnimation`, etc.).

**Key events:**
- `SelectedIndexChanged As EventHandler`
- `SelectionChangeCommitted As EventHandler`
- `DropDownOpened As EventHandler`
- `DropDownClosed As EventHandler`

**Example:**
```vb
Dim combo As New MComboBox()
combo.PlaceholderText = "Choose a country"
combo.Items.Add("Italy", "Europe")
combo.Items.Add("Japan", "Asia")
AddHandler combo.SelectedIndexChanged, Sub(s, e) MessageBox.Show(combo.Text)
```

*MComboBoxDesigner.vb — internal support file, not used directly by consumers.* (Contains `MComboBoxDesigner`/`MComboBoxActionList`, the design-time smart-tag support for `MComboBox`, and a `Friend` "Edit items" dialog form; none are meant to be used directly from code.)

### MContainer

A container control, like a Panel or GroupBox, that you drop other controls into: rounded corners, border (solid/dashed/dotted), gradient or pattern background, a drop shadow, a colored accent bar on any side, and an optional header with title, image and a collapse button that animates the container's height. Child controls are laid out below the header automatically.

**Inherits:** `Panel`

**Key properties:**
- `FillColor As Color` / `FillGradientColor As Color` / `GradientAngle As Single` (default 90)
- `BorderRadius As Integer` (default 12), `BorderThickness As Integer` (default 1), `BorderColor As Color`, `BorderDash As DashStyle`
- `BackgroundPattern As MContainerPattern` — None, Dots, Grid, Lines, Diagonal
- `PatternColor As Color` / `PatternSpacing As Integer` (default 16)
- `ShowShadow As Boolean` (default False), `ShadowSize As Integer` (default 8), `ShadowColor As Color`
- `ShowAccentBar As Boolean` (default False), `AccentSide As MAccentSide` (Left/Top/Right/Bottom), `AccentColor As Color`, `AccentThickness As Integer` (default 4)
- `ShowHeader As Boolean` (default False), `HeaderText As String`, `HeaderHeight As Integer` (default 40)
- `HeaderStyle As MHeaderStyle` — Filled or Plain
- `HeaderColor As Color` / `HeaderTextColor As Color` / `HeaderFont As Font` / `HeaderImage As Image`
- `AllowCollapse As Boolean` (default False), `Collapsed As Boolean`, `CollapseDuration As Integer` (default 260)

**Key events:**
- `CollapsedChanged As EventHandler`
- `HeaderClick As EventHandler`

**Example:**
```vb
Dim box As New MContainer()
box.ShowHeader = True
box.HeaderText = "Settings"
box.AllowCollapse = True
box.ShowShadow = True
Me.Controls.Add(box)
```

### MMenuItem

A `ToolStripMenuItem` used inside `MContextMenuStrip` that adds extra drawing: a coloured accent dot, a small badge pill (e.g. "NEW" or a count), a red "danger" look, or a non-selectable section-header look. Use it instead of a plain `ToolStripMenuItem` when you want these visual extras in a themed menu.

**Inherits:** `ToolStripMenuItem`

**Key properties:**
- `AccentColor As Color` — small coloured dot in front of the text (when no image)
- `BadgeText As String` — small pill at the end of the item (e.g. "NEW" or "3")
- `BadgeColor As Color` — colour of the badge; empty uses the menu's accent colour
- `Danger As Boolean` — red text and red hover, for actions like Delete
- `IsHeader As Boolean` — small grey, non-selectable group title

**Example:**
```vb
Dim menu As New MContextMenuStrip()
Dim item As New MMenuItem("Delete")
item.Danger = True
item.BadgeText = "3"
menu.Items.Add(item)
```

### MContextMenuStrip

A modern, flat `ContextMenuStrip` with rounded corners, rounded item hover highlight, no grey image column, thin chevrons for submenus, a clean custom check mark, and fully customizable colours. Use it as a drop-in replacement for `ContextMenuStrip` when you want a contemporary flat look, with optional fade-in, shadow, and an accent bar on the hovered item.

**Inherits:** `ContextMenuStrip`

**Key properties:**
- `CornerRadius As Integer` — corner radius of the menu (0 = square)
- `ItemRadius As Integer` — corner radius of the hovered item highlight
- `ItemSpacing As Integer` — extra space above/below each item
- `ShowIconColumn As Boolean` — show the column for pictures and check marks
- `FadeInDuration As Integer` — menu fades in over this many milliseconds (0 = off)
- `ShowShadow As Boolean` — a system drop shadow around the menu
- `ShowHoverAccent As Boolean` — small coloured bar at the start of the hovered item
- `BorderColor`, `ItemHoverColor`, `ItemTextColor`, `HoverTextColor`, `DisabledTextColor`, `SeparatorColor`, `ArrowColor`, `CheckColor`, `AccentColor As Color` — the menu's colour palette
- `AddItem(text, [image], [onClick]) As MMenuItem` — add an item in one line
- `AddSeparator() As ToolStripSeparator`, `AddHeader(text) As MMenuItem`

**Example:**
```vb
Dim menu As New MContextMenuStrip()
menu.CornerRadius = 10
menu.ShowShadow = True
menu.AddHeader("Actions")
menu.AddItem("Copy")
menu.AddItem("Delete")
TextBox1.ContextMenuStrip = menu
```

### MContextMenuStripPlus

`MContextMenuStrip` with motion and decoration added: open animations (fade, slide, expand, circle), items appearing one after another, a highlight that glides between items (with an optional shine), background/hover/border gradients, a coloured side stripe, and a pulsing border. Use it when you want an animated, highly decorated right-click menu; everything extra is off by default.

**Inherits:** `MContextMenuStrip`

**Key properties:**
- `OpenAnimation As MMenuOpenAnimation` — None, Fade, Slide, Expand, Circle
- `OpenDuration As Integer` — duration of the open animation in milliseconds
- `CascadeItems As Boolean` — items appear one after another when the menu opens
- `GlideHover As Boolean` / `GlideDuration As Integer` — a highlight glides smoothly between items
- `HoverShine As Boolean` — a light streak crosses the highlight (needs `GlideHover`)
- `HoverGradientColor`, `BackGradientColor`, `BackGradientAngle As Single`
- `ShowSideStripe As Boolean` / `StripeColor` / `StripeGradientColor` / `StripeWidth As Integer`
- `BorderGradientColor`, `BorderThickness As Integer`, `BorderPulse As Boolean`

**Example:**
```vb
Dim menu As New MContextMenuStripPlus()
menu.OpenAnimation = MMenuOpenAnimation.Expand
menu.GlideHover = True
menu.AddItem("Settings")
menu.AddItem("Exit")
```

### MControl

`MControl` is the shared `MustInherit` (abstract) base class that nearly every monstermcGui control inherits from (for example `MControlBox`, `MCustomProgressBar`, `MDateTimePicker`, `MDomainUpDown`, `MDownloadButton`). It is never instantiated or dropped on a form directly (`<ToolboxItem(False)>`); it only centralises behaviour shared by the concrete controls:

- **Tooltip support** — `ShowToolTip As Boolean`, `ToolTipText As String` (falls back to the control's `Text` when empty), and a `ToolTipStyle As MToolTipStyle` sub-object (colours, font, border, corner radius, placement, delay and fade) that any derived control exposes for free.
- **Click-animation hooks** — a `ClickAnimation As MClickAnimation` sub-object (Ripple, Pulse, Bounce, Burst kinds and their settings) plus protected/friend plumbing (`PlayClickFx`, `AdvanceClickFx`, `ClickFxActive`) that derived controls call from their own `OnClick`/paint code to play and render the animation.
- **The `WakeAnimation()` pattern** — an overridable `Friend Sub WakeAnimation()` that does nothing in the base class; each derived control overrides it to register itself with the shared `AnimationEngine` clock (e.g. `AnimationEngine.Start(Me)`) only when something is actually animating, so idle controls cost nothing.
- **A license-gate hook** — the base class overrides `Site` and calls `monstermcGui.Core.LicenseGate.Sited(Me, value)` whenever the control is sited in the designer, which every concrete control inherits automatically.
- Shared mouse-event bookkeeping (cancelling/requesting tooltips on enter/leave/mouse-down, tracking whether the last click came from the mouse or the keyboard).

Because it is `MustInherit`, consumers never write `Dim x As New MControl()`; instead they use one of its many concrete descendants, all of which get tooltip, click-animation and license-gate support "for free."

**Inherits:** `Control`

### MControlBox

Draws the Minimize / Maximize (Restore) / Close buttons for a form that has no title bar (`FormBorderStyle = None`). Each button can be hidden, Close can close just the form or the whole application, and it offers fifteen visual styles (Windows-like flat bars, rounded highlights, coloured dots/rings/glow/glossy/shapes, pills, segmented capsule, outlined/filled/material/minimal/underline glyphs) with smooth hover/press animation. Drop it on a borderless form and it works without any code.

**Inherits:** `MControl`

**Key properties:**
- `CloseAction As MCloseAction` — CloseForm or CloseApp
- `BoxStyle As MControlBoxStyle` — Windows, Rounded, Circles, Squares, Ring, Glow, Glossy, Shapes, Pill, Segmented, Outlined, Filled, Material, Minimal, Underline
- `ShowMinimize`, `ShowMaximize`, `ShowClose As Boolean`
- `FollowFormButtons As Boolean` — hide Min/Max when the form's `MinimizeBox`/`MaximizeBox` are False
- `AutoFit As Boolean` — box resizes itself to fit the visible buttons
- `ButtonWidth`, `CornerRadius As Integer`
- `RespectTaskbar As Boolean` — maximizing keeps the taskbar visible
- `ConfirmClose As Boolean` / `ConfirmText As String`
- `GlyphColor`, `HoverColor`, `PressedColor`, `CloseHoverColor`, `ClosePressedColor`, `MinimizeDotColor`, `MaximizeDotColor`, `CloseDotColor`, `AccentColor`
- ...and more.

**Key events:**
- `MinimizeClick As CancelEventHandler` — cancellable, raised before minimizing
- `MaximizeClick As CancelEventHandler` — cancellable, raised before maximize/restore
- `CloseClick As CancelEventHandler` — cancellable, raised before closing

**Example:**
```vb
Dim box As New MControlBox()
box.BoxStyle = MControlBoxStyle.Circles
box.CloseAction = MCloseAction.CloseApp
AddHandler box.CloseClick, AddressOf Box_CloseClick
Me.Controls.Add(box)
```

### MCustomCheckBox

A check box (inherits the full `MCheckBox` base behaviour: text, states, click animation, tooltip, RTL) whose indicator is a custom glyph — heart, star, bookmark or diamond — or your own images for the Unchecked / Checked / Indeterminate states, with an optional pop-in bounce animation.

**Inherits:** `MCheckBox`

**Key properties:**
- `Glyph As MGlyph` — Heart, Star, Bookmark, Diamond (used when no image is set)
- `GlyphOutlineThickness As Single`
- `PopAnimation As Boolean` — small bounce-in when the indicator becomes checked
- `UncheckedImage`, `CheckedImage`, `IndeterminateImage As Image` — replace the glyph with your own pictures

**Example:**
```vb
Dim chk As New MCustomCheckBox()
chk.Glyph = MGlyph.Heart
chk.Text = "Favourite"
chk.PopAnimation = True
Me.Controls.Add(chk)
```

### MCustomComboBox

A combo box (inherits `MComboBox`) with a freely shaped outline (pill, ticket, tag, hexagon, stamp, chamfer, bevel...) plus shapes everywhere: an optional lead "badge" in front of the text showing the selected item's picture/colour/initial, an arrow drawn as any shape instead of a chevron, and list items whose pictures/bullets are drawn as shapes too. Optional gradient, gloss, shadow, glow and inner line on the field.

**Inherits:** `MComboBox`

**Key properties:**
- `FrameStyle As MFrameStyle` — Rounded, Pill, Chamfer, Bevel, Ticket, Tag, Hexagon, Stamp
- `CutSize As Integer` — size of cuts/notches (0 = automatic)
- `ShowLeadShape As Boolean` / `LeadShape As MProgressShape` / `LeadColor As Color` / `LeadShowsLetter As Boolean`
- `ArrowAsShape As Boolean` / `ArrowShape As MProgressShape` / `ArrowShapeSize As Integer` / `ArrowShapeSpins As Boolean`
- `ItemShapes As Boolean` / `ItemShape As MProgressShape`
- `FieldGradientColor`, `GradientAngle As Single`
- `ShowGloss`, `ShowShadow`, `GlowOnFocus`, `ShowInnerLine As Boolean`
- `SetCustomShape(path As GraphicsPath)` — use any path as the badge/arrow/item shape

**Example:**
```vb
Dim combo As New MCustomComboBox()
combo.FrameStyle = MFrameStyle.Pill
combo.ShowLeadShape = True
combo.Items.Add("Alpha")
combo.Items.Add("Beta")
Me.Controls.Add(combo)
```

### MCustomPanel

A panel that does not have to be a rectangle: 22 outline styles (rounded, squircle, pill, ellipse, chamfer, bevel, hexagon, parallelogram, tag, ribbon, folder, stepped, ticket, stamp, cloud, wave, speech bubble, shield, blob, leaf, tab, drop), with a shadow that follows the real shape, gradient/pattern/gloss fill, a border that can be gradient/dashed/with an inner line, rivets, and optional motion (hover lift, turning gradient/border, breathing glow). Child controls are laid out inside the shape via `DisplayRectangle`.

**Inherits:** `Panel`

**Key properties:**
- `BoxStyle As MPanelBoxStyle` — the outline (see list above)
- `BorderRadius As Integer`, `CutSize As Integer`, `TailSize`/`TailPosition`/`TailOnTop` (Bubble style), `WaveAmplitude`/`WaveCount` (Wave style)
- `FillColor`, `FillGradientColor As Color`, `GradientAngle As Single`, `GradientSpeed As Single` — turning gradient
- `BackgroundPattern As MContainerPattern`, `PatternColor`, `PatternSpacing`
- `ShowGloss As Boolean`
- `BorderThickness`, `BorderColor`, `BorderGradientColor`, `BorderSpeed As Single`, `BorderDash As DashStyle`, `ShowInnerLine As Boolean`
- `ShowShadow`, `ShadowSize`, `ShadowOffsetY`, `ShadowColor`
- `ShowGlow`, `GlowColor`, `GlowSize`, `GlowPulse As Boolean`
- `ShowStuds As Boolean` (rivets), `HoverLift As Boolean`, `HoverFillColor`, `HoverBorderColor`
- ...and more.

**Example:**
```vb
Dim panel As New MCustomPanel()
panel.BoxStyle = MPanelBoxStyle.Bubble
panel.FillColor = Color.White
panel.ShowShadow = True
Me.Controls.Add(panel)
```

### MCustomProgressBar

A progress bar shaped like anything — heart, star, skull, flower, drop, moon, bolt, hexagon, and more — or your own `GraphicsPath` via `SetCustomShape`. It can show one big shape that fills like liquid, a row of shapes (rating/lives bar), or shapes placed around a ring. Optional wave surface, glow, shadow, gloss, heartbeat pulse, gradient, colour-by-value, confetti burst on completion, an indeterminate animation, and an interactive clickable rating mode.

**Inherits:** `MControl`

**Key properties:**
- `Value As Single` / `Minimum` / `Maximum As Single` / `Percentage As Integer` (read-only) / `Increment(amount)`
- `Shape As MProgressShape` — Circle, Heart, Star, Sparkle, Flower, Skull, Diamond, Hexagon, Drop, Bolt, Moon, Shield, Sun, Cross, Triangle, Square, RoundedSquare, Custom
- `LayoutMode As MShapeLayout` — Solo, Row, Ring
- `ItemCount As Integer`, `ItemSpacing`, `ItemSize As Integer`
- `FillStyle As MShapeFill` — Rise, Horizontal, Grow, Sweep
- `TrackColor`, `FillColor`, `FillGradientColor`, `OutlineColor`, `OutlineWidth`
- `ColorByValue As Boolean` with `LowColor`/`MidColor`/`HighColor`
- `WaveHeight`, `GlowSize As Integer`, `ShowShadow`, `Glossy As Boolean`
- `Heartbeat As Boolean` / `BeatRate As Integer`, `Indeterminate As Boolean`
- `CelebrateOnComplete As Boolean` / `Celebrate()` method
- `Interactive As Boolean` (Row/Ring become a clickable rating control), `AllowHalf`, `HoverPreview As Boolean`
- `ShowText As Boolean` / `TextFormat As String`

**Key events:**
- `ValueChanged As EventHandler`
- `Completed As EventHandler` — raised once when the value reaches the maximum
- `UserValueChanged As EventHandler` — raised only when the user changes the value interactively

**Example:**
```vb
Dim bar As New MCustomProgressBar()
bar.Shape = MProgressShape.Heart
bar.LayoutMode = MShapeLayout.Row
bar.ItemCount = 5
bar.Interactive = True
AddHandler bar.UserValueChanged, AddressOf Bar_UserValueChanged
Me.Controls.Add(bar)
```

### MCustomRadioButton

A fully restylable radio button (inherits `MRadioButton`): 5 selector outlines (circle, rounded, squircle, hexagon, diamond), 9 built-in glyphs (dot, check, cross, plus, star, heart, diamond, bolt, sun) or your own images, gradient fill, pop/spin animation on selection, a burst ring effect, and an optional "card" background behind the whole item that changes colour when selected.

**Inherits:** `MRadioButton`

**Key properties:**
- `IndicatorShape As MRadioShape` — Circle, Rounded, Squircle, Hexagon, Diamond
- `Glyph As MRadioGlyph` — Dot, Check, Cross, Plus, Star, Heart, Diamond, Bolt, Sun
- `GlyphColor`, `GlyphScale As Single`
- `FillWhenChecked As Boolean`, `CheckedGradientColor`, `GradientAngle As Single`
- `GlyphPop As Boolean`, `GlyphSpin As Single`, `SelectBurst As Boolean`
- `SelectedImage`, `UnselectedImage As Image`
- `ShowCard As Boolean` with `CardColor`, `CardSelectedColor`, `CardBorderColor`, `CardSelectedBorderColor`, `CardRadius`, `CardPadding`
- `SelectedTextColor As Color`

**Example:**
```vb
Dim radio As New MCustomRadioButton()
radio.IndicatorShape = MRadioShape.Hexagon
radio.Glyph = MRadioGlyph.Check
radio.ShowCard = True
Me.Controls.Add(radio)
```

### MDataGridView

A flat, modern `DataGridView` with five ready-made looks (Light, Dark, Blue, Minimal, Rose) or fully custom colours, a bold header (optionally with a gradient), soft grid lines, no dotted focus box, a rounded outer border, placeholder text on an empty grid, row numbers, and optional zebra striping, hover-row highlight and an accent bar on the selected row. It is a genuine `DataGridView`, so columns, data binding and standard events all work as usual.

**Inherits:** `DataGridView`

**Key properties:**
- `Preset As MGridPreset` — Light, Dark, Blue, Minimal, Rose, Custom
- `HeaderBackColor`, `HeaderForeColor`, `HeaderGradientColor`, `RowBackColor`, `RowForeColor`, `AlternateRowColor`, `SelectionBackColor`, `SelectionForeColor`, `GridLineColor`, `HoverRowColor`, `AccentColor`, `BorderColor`
- `GridLines As MGridLines` — None, Horizontal, Vertical, Both
- `HeaderHeight`, `RowHeight As Integer`
- `CellAlignment`, `HeaderAlignment As DataGridViewContentAlignment`
- `BorderRadius As Integer` — rounded outer corners
- `ShowZebra`, `ShowHoverRow`, `ShowSelectionAccent As Boolean` / `AccentWidth As Integer`
- `HideCellFocus As Boolean`, `ShowRowNumbers As Boolean`
- `EmptyText As String` — message shown when the grid has no rows

**Example:**
```vb
Dim grid As New MDataGridView()
grid.Preset = MGridPreset.Blue
grid.ShowZebra = True
grid.ShowSelectionAccent = True
Me.Controls.Add(grid)
```

### MDataGridViewStyler

A non-visual component (sits in the component tray like a `Timer`) that applies the same flat look as `MDataGridView` to one or more existing `DataGridView` controls — including plain `DataGridView`s — without replacing the control. Drop it on the form, then set `UseStyler` to `True` (via the extender property in the Properties window) on every grid you want styled. Offers the same presets and options as `MDataGridView` (Light/Dark/Blue/Minimal/Rose or custom colours, header gradient, grid lines, heights, rounded border, empty text, row numbers, zebra, hover row, accent bar). The colours are written directly into each grid, so they persist even if the styler is later removed.

**Inherits:** `Component` (implements `IExtenderProvider`)

**Key properties:**
- `Preset As MGridPreset`
- `HeaderBackColor`, `HeaderForeColor`, `HeaderGradientColor`, `RowBackColor`, `RowForeColor`, `AlternateRowColor`, `SelectionBackColor`, `SelectionForeColor`, `GridLineColor`, `HoverRowColor`, `AccentColor`, `BorderColor`
- `GridLines As MGridLines`, `HeaderHeight`, `RowHeight As Integer`
- `BoldHeader As Boolean`, `BorderRadius As Integer`
- `ShowZebra`, `ShowHoverRow`, `ShowSelectionAccent`, `AccentWidth`
- `HideCellFocus`, `ShowRowNumbers As Boolean`, `EmptyText As String`
- `GetUseStyler(grid) As Boolean` / `SetUseStyler(grid, value)` — the extender property applied per-grid in the designer
- `RefreshGrids()` — re-apply the style to every attached grid (e.g. after adding columns in code)

**Example:**
```vb
Dim styler As New MDataGridViewStyler()
styler.Preset = MGridPreset.Dark
styler.ShowHoverRow = True
styler.SetUseStyler(DataGridView1, True)
```

### MDateTimePicker

A date (and optional time) picker with its own self-drawn calendar popup: a rounded box with a calendar icon that opens days/months/years views, a Today button, optional week numbers, weekend highlighting, and a time editor. Five ready-made themes (Light, Dark, Blue, Rose, Emerald) or custom colours, a plain or gradient calendar header, three selected-day shapes, min/max date, a clear button, fade-in popup, keyboard and mouse-wheel support.

**Inherits:** `MControl`

**Key properties:**
- `Value As DateTime`, `HasValue As Boolean` (read-only), `Clear()` (needs `AllowEmpty`)
- `MinDate`, `MaxDate As DateTime`
- `Format As MDateFormat` — Auto, ShortDate, LongDate, TimeOnly, ShortDateTime, Custom (with `CustomFormat`)
- `PlaceholderText As String`, `AllowEmpty As Boolean`, `WheelChangesValue As Boolean`
- `ShowTime As Boolean`, `Use24Hour As Boolean`, `FirstDayOfWeek As DayOfWeek`
- `ShowWeekNumbers`, `ShowTodayButton As Boolean` / `TodayText`, `HighlightWeekends As Boolean`
- `HeaderStyle As MCalendarHeaderStyle` — Plain or Gradient
- `SelectionShape As MDaySelectionShape` — Circle, Rounded, Square
- `Theme As MCalendarTheme` — Light, Dark, Blue, Rose, Emerald, Custom
- `BoxBackColor`, `BoxBorderColor`, `TextColor`, `AccentColor`, `AccentColor2`, `PopupBackColor`, `PopupTextColor`
- `BorderRadius`, `BorderThickness As Integer`, `ShowIcon As Boolean`

**Key events:**
- `ValueChanged As EventHandler`
- `DropDown As EventHandler` / `CloseUp As EventHandler`

**Example:**
```vb
Dim dtp As New MDateTimePicker()
dtp.Theme = MCalendarTheme.Blue
dtp.ShowTime = True
dtp.AllowEmpty = True
AddHandler dtp.ValueChanged, AddressOf Dtp_ValueChanged
Me.Controls.Add(dtp)
```

### MDateTimePickerPlus

`MDateTimePicker` with premium extras: a big "hero" header showing the chosen date, a side list of quick picks (Today, Tomorrow, next week...), dots under marked days, blocked days and disabled weekends, a Clear button, a calendar that slides when the month changes, a glow on the selected day, a system shadow under the calendar, three box styles (Outlined, Filled, Underline), a floating label, friendly "Today/Tomorrow/Yesterday" smart text, and a gradient focus border.

**Inherits:** `MDateTimePicker`

**Key properties:**
- `ShowHeroHeader As Boolean`, `ShowQuickPicks As Boolean`, `QuickPickLabels As String()`
- `ShowClearButton As Boolean` / `ClearText As String`
- `AnimateMonthChange As Boolean`, `SelectionGlow As Boolean`, `DisableWeekends As Boolean`
- `MarkedDates As List(Of DateTime)`, `BlockedDates As List(Of DateTime)`, `MarkColor As Color`
- `PopupShadow As Boolean`
- `BoxStyle As MDateBoxStyle` — Outlined, Filled, Underline
- `LabelText As String` (floating label), `SmartText As Boolean` / `TomorrowText` / `YesterdayText`
- `GradientBorder As Boolean`

**Example:**
```vb
Dim dtp As New MDateTimePickerPlus()
dtp.BoxStyle = MDateBoxStyle.Filled
dtp.ShowQuickPicks = True
dtp.SmartText = True
Me.Controls.Add(dtp)
```

### MDomainUpDown

A modern, self-drawn control that steps through a list of texts with up/down buttons (like the classic WinForms `DomainUpDown`, but flat and restylable). Supports typing to jump to a matching item, three button layouts/pictures/shapes, seven colour presets, rounded corners, hover/focus fades, and extras such as slide animation, a position indicator, dots per item, flash/shake on limit, shadow and focus glow — all off by default.

**Inherits:** `MControl`

**Key properties:**
- `Items As MDomainItemCollection` (runtime) / `ItemsText As String` (one item per line, for the designer)
- `SelectedIndex As Integer` / `SelectedItem As String`
- `Sorted As Boolean`, `Wrap As Boolean`, `[ReadOnly] As Boolean`, `AllowTyping As Boolean`
- `PlaceholderText As String`
- `ButtonLayout`, `ButtonStyle`, `ButtonShape` (via `MNumButtonLayout`/`MNumButtonStyle`/`MNumButtonShape`), `ButtonWidth As Integer`
- `UseMouseWheel As Boolean`, `AutoRepeat As Boolean` (with `RepeatDelay`/`RepeatInterval`)
- `SlideAnimation As Boolean` / `AnimationDuration`, `ShowPosition As Boolean`, `ShowDots As Boolean`
- `FlashOnLimit As Boolean` / `ShakeOnInvalid As Boolean` / `ValidationColor`
- `UpButton()` / `DownButton()` methods

**Key events:**
- `SelectedItemChanged As EventHandler`
- `SelectedIndexChanged As EventHandler`
- `LimitReached As EventHandler(Of MNumericLimitEventArgs)`

**Example:**
```vb
Dim dud As New MDomainUpDown()
dud.ItemsText = "Small" & vbCrLf & "Medium" & vbCrLf & "Large"
dud.Wrap = True
AddHandler dud.SelectedItemChanged, AddressOf Dud_SelectedItemChanged
Me.Controls.Add(dud)
```

*`MDomainUpDownDesigner` (in MDomainUpDown.vb) — internal support file, not used directly by consumers.*

### MDownloadButton

A button with a built-in progress display. On click, a progress area sweeps in, a bar follows the download, and at the end the bar slides up into an underline below a final caption such as "Open File". Can either be fed manually from your own download code via `SetProgress`, or it can perform the download itself when `Url` is set (saving to a chosen special folder or a custom one, via a `.part` file renamed at the end). Offers three progress styles (Bar, Fill, Ring), eleven colour presets, moving stripes, gradient background, and size display.

**Inherits:** `MControl`

**Key properties:**
- `TextIdle`, `TextDownloading`, `TextCompleted`, `TextFailed As String`
- `FilePath As String`, `Url As String`, `SaveFolder As MDownloadFolder`, `CustomFolder`, `FileName`, `FileExtension As String`
- `AutoStart As Boolean`, `AutoComplete As Boolean`, `AllowCancel As Boolean`, `OpenFileOnClick As Boolean`
- `ShowPercent As Boolean`, `ShowIcon As Boolean` / `IconSize As Integer`
- `Style As MDownloadStyle` — Bar, Fill, Ring
- `Preset As MDownloadPreset` — Dark, Light, Blue, Green, Purple, Ocean, Sunset, Rose, Neon, Mono, Custom
- `ProgressHeight As Integer`, `CornerRadius As Integer`, `BorderThickness As Integer`
- `SetProgress(received, total)`, `Complete()`, `Fail()`, `Reset()`, `Start()` — methods to drive the state machine

**Key events:**
- `DownloadRequested As EventHandler`
- `CancelRequested As EventHandler`
- `OpenRequested As EventHandler`
- `StateChanged As EventHandler(Of MDownloadStateEventArgs)`
- `DownloadFinished As EventHandler(Of MDownloadResultEventArgs)`

**Example:**
```vb
Dim btn As New MDownloadButton()
btn.Url = "https://example.com/setup.exe"
btn.SaveFolder = MDownloadFolder.Downloads
btn.OpenFileOnClick = True
AddHandler btn.DownloadFinished, AddressOf Btn_DownloadFinished
Me.Controls.Add(btn)
```

### MDragControl

A non-visual component (sits in the component tray like a `Timer`) that turns a chosen control into a drag handle. Set `TargetControl` (e.g. a panel used as a custom title bar) and drag it to move the whole form (`DragMode.Form`) or the control itself inside its parent (`DragMode.Control`). Can fade the form while dragging, and snap it to the left half, right half, or full screen when released at a screen edge, with a coloured preview shown while dragging.

**Inherits:** `Component`

**Key properties:**
- `TargetControl As Control`, `Enabled As Boolean`
- `DragMode As MDragMode` — Form or Control
- `DragOrientation As MDragOrientation` — Both, Horizontal, Vertical
- `TransparentWhileDrag As Boolean` / `DragStartTransparencyValue` / `DragEndTransparencyValue`
- `DockForm As Boolean` (snap-to-edge) with `DockIndicatorColor` / `DockIndicatorTransparencyValue`
- `IncludeChildControls As Boolean`
- `MoveTarget As Control` (Control mode), `BringToFrontOnDrag As Boolean`, `ConstrainToParent As Boolean`, `ConstrainToScreen As Boolean`
- `UseMoveCursor As Boolean`, `DragThreshold As Integer`
- `IsDragging As Boolean` (read-only)

**Key events:**
- `DragStarted As EventHandler`
- `Dragging As EventHandler`
- `DragEnded As EventHandler`

**Example:**
```vb
Dim drag As New MDragControl()
drag.TargetControl = PanelTitleBar
drag.DragMode = MDragMode.Form
drag.DockForm = True
```

### MEllipse

A non-visual component (sits in the component tray) that rounds the corners of a control or of the whole form. Set `TargetControl`; choose a Rounded, Pill or Ellipse outline; optionally switch individual corners off, draw a smooth anti-aliased border along the edge, and keep the corners square while a form is maximized.

**Inherits:** `Component`

**Key properties:**
- `TargetControl As Control`, `Enabled As Boolean`
- `Shape As MEllipseShape` — Rounded, Pill, Ellipse
- `BorderRadius As Integer`, `RoundTopLeft`, `RoundTopRight`, `RoundBottomLeft`, `RoundBottomRight As Boolean`
- `SquareWhenMaximized As Boolean`
- `RemoveFormBorder As Boolean` — strips the form's title bar/frame so Windows does not draw a square frame around the rounded shape
- `ShowBorder As Boolean` / `BorderColor` / `BorderThickness As Integer`

**Example:**
```vb
Dim ellipse As New MEllipse()
ellipse.TargetControl = Me
ellipse.Shape = MEllipseShape.Rounded
ellipse.BorderRadius = 20
ellipse.ShowBorder = True
```

### MFormEffects

A non-visual component (sits in the component tray like a `Timer`) that adds an animated particle effect to a form or any control: Snow, Rain, Stars, Bubbles, Fireflies, Confetti, Leaves, Sakura, Embers, Matrix rain, Meteors, Hearts, or a mouse-reactive Constellation of dots and lines. Set `Target` (usually the form) and `Style`; `Count = 0` sizes the particle count automatically from the target. `Placement.Behind` (default) draws cheaply on the target's background; `InFront` draws in a click-through overlay window above everything. Runs on one shared animation clock with an adjustable `MaxFps`, and does nothing in the designer besides a single still frame.

**Inherits:** `Component`

**Key properties:**
- `Target As Control`, `Active As Boolean`
- `Style As MFormEffectStyle` — Snow, Rain, Stars, Bubbles, Fireflies, Confetti, Leaves, Sakura, Embers, Matrix, Meteors, Hearts, Constellation
- `Placement As MFormEffectPlacement` — Behind, InFront
- `Count As Integer` (0 = automatic), `MaxFps As Integer`, `Opacity As Integer`
- `ParticleColor As Color` / `PaletteText As String` (comma-separated colours)
- `SizePercent`, `SpeedPercent`, `Sway As Integer`, `Wind As Integer`
- `Glow As Boolean`, `Spin As Boolean`
- `Direction As MFormEffectDirection`, `MouseEffect As MFormEffectMouse` / `MouseRadius As Integer`
- `LinkDistance As Integer` (Constellation only)

**Example:**
```vb
Dim fx As New MFormEffects()
fx.Target = Me
fx.Style = MFormEffectStyle.Snow
fx.MaxFps = 30
```

### MFormEffectsPlus

A non-visual component (sits in the component tray like a `Timer`) offering a second set of living background effects: Water ripples (with refraction and shine), expanding Rings, rising Fire, flowing colour-cycling Plasma, Aurora curtains, rolling Waves, a light-speed Warp starfield, falling-code Matrix rain (with a typed intro), Lightning bolts with a screen flash, and merging Lava-lamp blobs. Field styles (Water, Fire, Plasma, Aurora, Lava) are computed on a small grid and scaled up smoothly for performance. Set `Target` and `Style`; use `Behind` placement for the fill-the-whole-area styles (Water, Plasma, Lava).

**Inherits:** `Component`

**Key properties:**
- `Target As Control`, `Active As Boolean`
- `Style As MFormEffectPlusStyle` — Water, Rings, Fire, Plasma, Aurora, Waves, Warp, Matrix, Lightning, Lava
- `Placement As MFormEffectPlacement`, `MaxFps As Integer`, `Opacity As Integer`
- `PaletteText As String`, `CellSize As Integer` (0 = automatic, field styles only)
- `SpeedPercent`, `SizePercent`, `Intensity As Integer`
- `Backdrop As Color` / `BackdropOpacity As Integer`
- `MouseEffect As Boolean`, `AutoRate As Single`
- `WaterImage As Image` / `WaterDamping As Integer` (Water only)
- `IntroEnabled`, `IntroText`, `IntroSpeed`, `IntroPause`, `Charset As MMatrixCharset` (Matrix only)
- Methods: `Splash`, `Reseed`, `StartEffect`, `StopEffect`, `RestartIntro`

**Example:**
```vb
Dim fx As New MFormEffectsPlus()
fx.Target = Me
fx.Style = MFormEffectPlusStyle.Water
fx.Intensity = 120
```

### MFormScaler

A non-visual component (sits in the component tray like a `Timer`) that makes every control on a form grow and shrink proportionally with the form, instead of relying on normal anchoring. Drop it on the form: `TargetForm` is filled in automatically and the design-time size is captured on load. Position, size and font of every control (including inside panels, group boxes and tab pages) then follow the ratio between the current and design client size.

**Inherits:** `Component`

**Key properties:**
- `TargetForm As Form`, `Enabled As Boolean`
- `ScaleLocation As Boolean`, `ScaleSize As Boolean`, `ScaleFonts As Boolean`
- `FontBasis As MFontScaleBasis` — Smaller, Larger, Width, Height, Average
- `MinFontSize`, `MaxFontSize As Single`
- `ScaleChildren As Boolean`, `KeepAspectRatio As Boolean`
- `MinimumScale`, `MaximumScale As Single` (0 = no limit)
- `ApplyWhileResizing As Boolean`, `ReduceFlicker As Boolean`
- `ExcludedNames As String` (comma-separated control names to leave alone)
- `BaseSize As Size`
- Methods: `Apply`, `Recapture`, `Restore`, `Exclude`, `Include`

**Key events:**
- `Scaled As EventHandler(Of MFormScaleEventArgs)`

**Example:**
```vb
Dim scaler As New MFormScaler()
scaler.TargetForm = Me
scaler.KeepAspectRatio = True
scaler.MinFontSize = 7.0F
```

### MFormTheme

A complete window frame for a borderless form. Drop it on the form: it docks to fill, turns the form borderless, and draws the title bar (icon, caption, minimize/maximize/close buttons), a bevelled frame, and the inner content panel (exposed as `DisplayRectangle`, so docked/anchored child controls stay inside it). The user can drag the title bar to move the window, resize from any edge, and double-click the title to maximize. Offers six frame shapes (`FrameStyle`: Beveled, Flat, Trapezoid, Centered, Tab, Ornament) times ten colour sets (`ThemeStyle`: Deimos, Midnight, Graphite, Ocean, Emerald, Crimson, Violet, Sunset, Light, Custom); each colour can still be overridden individually.

**Inherits:** `ContainerControl`

**Key properties:**
- `ThemeStyle As MFormThemeStyle`, `FrameStyle As MFormFrameStyle`
- `Caption As String` (empty = use the form's `Text`)
- `ShowIcon`, `ShowIconSlot`, `ShowTitle As Boolean`, `TitleAlign As HorizontalAlignment`
- `ShowMinimizeButton`, `ShowMaximizeButton`, `ShowCloseButton As Boolean`
- `Draggable As Boolean`, `Resizable As Boolean`
- `RoundedWindow As Boolean`
- Colour overrides (`Color...` properties) when `ThemeStyle = Custom`

**Key events:**
- `CaptionButtonClick As EventHandler(Of MFormThemeButtonEventArgs)` — cancellable, raised before a caption button acts

**Example:**
```vb
Dim theme As New MFormTheme()
theme.ThemeStyle = MFormThemeStyle.Midnight
theme.FrameStyle = MFormFrameStyle.Flat
theme.Caption = "My App"
Me.Controls.Add(theme)
```

### MFormThemePlus

`MFormTheme` with thirteen additional, more imaginative frame decorations (`PlusStyle`: Aurora, Glass, Neon, Circuit, Hexagon, Waves, Ribbon, Cyber, Royal, Capsule, Terminal, Sunburst, Crystal, plus `Base` which falls back to the plain `MFormTheme` frames). Does everything `MFormTheme` does (docks to fill, borderless window, draggable/resizable title bar, caption buttons, content area) and adds an optional `Animate` mode that lets the decoration drift (flowing waves, glowing ribbons, sparkle) on the shared animation clock, repainting only the title-bar strip.

**Inherits:** `MFormTheme`

**Key properties:**
- `PlusStyle As MFormPlusStyle` — Base, Aurora, Glass, Neon, Circuit, Hexagon, Waves, Ribbon, Cyber, Royal, Capsule, Terminal, Sunburst, Crystal
- `Animate As Boolean` — lets the decoration drift (off by default, never runs in the designer)
- `AnimationSpeed As Single` — 1.0 = normal

**Key events:**
- `CaptionButtonClick As EventHandler(Of MFormThemeButtonEventArgs)` (inherited)

**Example:**
```vb
Dim theme As New MFormThemePlus()
theme.PlusStyle = MFormPlusStyle.Neon
theme.Animate = True
Me.Controls.Add(theme)
```

### MGradientButton

The "full featured" gradient button that most of the library's button styling lives in: an animated two-colour gradient fill (with separate hover/pressed second colours), icon placement relative to the text (Left/Right/Top/Bottom), per-state text alignment, a hover text colour, an optional toggle (Checked) mode, and right-to-left mirroring.

**Inherits:** `MButton`

**Key properties:**
- `FillColor2`, `HoverColor2`, `PressedColor2 As Color` — second gradient colours (first colours come from `MButton`'s `FillColor`/`HoverColor`/`PressedColor`)
- `GradientAngle As Single`
- `HoverTextColor As Color`
- `ImageAlign As ImagePosition` — Left, Right, Top, Bottom
- `CheckOnClick As Boolean`, `Checked As Boolean`

**Key events:**
- `CheckedChanged As EventHandler`

**Example:**
```vb
Dim btn As New MGradientButton()
btn.Text = "Save"
btn.FillColor2 = Color.MediumPurple
btn.GradientAngle = 45.0F
btn.CheckOnClick = True
Me.Controls.Add(btn)
```

### MGradientCircleButton

A perfectly round gradient button (floating-action-button style). Inherits everything from `MGradientButton` — the animated two-colour gradient, icon/text layout, Checked toggle, hover text colour, shadow and RTL — and forces the corner radius to always form a perfect circle regardless of size. Use it with an icon only, a short text ("+", "OK", "5"), or both.

**Inherits:** `MGradientButton`

**Key properties:**
- `KeepSquare As Boolean` — keeps Width = Height so the button stays a perfect circle (default size 64x64)

**Example:**
```vb
Dim fab As New MGradientCircleButton()
fab.Text = "+"
fab.FillColor = Color.FromArgb(94, 148, 255)
Me.Controls.Add(fab)
```

### MGradientPanel

A panel whose entire purpose is to display a gradient: Linear, Radial, Diamond, Box or Conic, with any number of colour stops (`Stops`) or ready-made presets (Sunset, Ocean, Aurora, Fire, Mint, Candy, Midnight, Gold, Cotton, Rainbow). Supports repeating/reversing the gradient, a light spot that follows the mouse, a vignette overlay, a gradient border, and optional motion (the gradient can rotate, flow, or cycle hue). Also supports rounded corners and a shape-following shadow; children are laid out inside the border.

**Inherits:** `Panel`

**Key properties:**
- `GradientType As MGradientType` — Linear, Radial, Diamond, Box, Conic
- `GradientAngle As Single`
- `StartColor`, `EndColor As Color` (used when `Stops` has fewer than two entries and `Preset = None`)
- `Stops As MGradientStopCollection` — any number of colour/position pairs; overrides `StartColor`/`EndColor`/`Preset`
- `Preset As MGradientPreset` — Sunset, Ocean, Aurora, Fire, Mint, Candy, Midnight, Gold, Cotton, Rainbow
- `ReverseColors As Boolean`, `RepeatCount As Integer` (Linear only)
- `CenterX`, `CenterY As Single` (Radial/Diamond/Box/Conic)
- Border/shadow/vignette/spotlight/motion properties (`BorderRadius`, `ShowShadow`, etc.)

**Example:**
```vb
Dim panel As New MGradientPanel()
panel.GradientType = MGradientType.Radial
panel.Preset = MGradientPreset.Sunset
panel.BorderRadius = 16
Me.Controls.Add(panel)
```

### MGradientRadioButton

A radio button whose selector is drawn entirely with gradients: nine ready-made colour presets (Ocean, Sunset, Aurora, Fire, Mint, Candy, Neon, Gold, Royal) or your own 2-3 colours, in linear, radial or conic layout, with optional spin, glow, burst ring, shine sweep, gradient text and a tinted gradient card behind the item.

**Inherits:** `MRadioButton`

**Key properties:**
- `Preset As MRadioGradientPreset` — built-in colour set; changing the colours by hand switches to Custom
- `StartColor As Color` / `MiddleColor As Color` / `EndColor As Color` — custom gradient colours
- `GradientType As MRadioGradientType` — Linear, Radial or Conic layout
- `GradientAngle As Single` — direction (Linear) or starting turn (Conic) in degrees
- `GradientSpeed As Single` — degrees per second the gradient turns while selected
- `IndicatorShape As MGradientRadioShape` — Circle, Rounded or Squircle
- `Mark As MGradientRadioMark` — None, Dot or Check drawn when selected
- `GradientBorder As Boolean` — ring is a gradient at all times, not only when selected
- `GradientGlow As Boolean` / `GradientGlowSize As Integer` — soft glow around the selector
- `SelectBurst As Boolean` — a ring bursts out when the item becomes selected
- `ShineOnSelect As Boolean` — a light streak sweeps across on selection
- `GradientText As Boolean` — the label text itself turns into a gradient when selected
- `ShowCard As Boolean` / `CardColor As Color` / `CardRadius As Integer` — rounded card behind the whole item
- ...and more.

**Example:**
```vb
Dim opt As New MGradientRadioButton()
opt.Text = "Premium"
opt.Preset = MRadioGradientPreset.Sunset
opt.GradientType = MRadioGradientType.Radial
opt.ShineOnSelect = True
Controls.Add(opt)
```

### MGradientTileButton

A tile button with a two-colour animated gradient background; everything else (icon, title, subtitle, counter, hover outline, Checked state, TextAlign, tooltip, RTL) is inherited from MTileButton.

**Inherits:** `MTileButton`

**Key properties:**
- `FillColor2 As Color` — second gradient colour (FillColor from the base class is the first)
- `HoverColor2 As Color` — second gradient colour while hovered
- `PressedColor2 As Color` — second gradient colour while pressed
- `GradientAngle As Single` — gradient direction in degrees (0 = left to right, 90 = top to bottom)

**Example:**
```vb
Dim tile As New MGradientTileButton()
tile.Text = "Dashboard"
tile.FillColor2 = Color.FromArgb(118, 62, 214)
tile.GradientAngle = 45.0F
Controls.Add(tile)
```

### MGroupBox

A group box with five title styles (Classic, Header, Tab, Pill, Underline), a rounded gradient-capable border, dashed lines, a picture next to the title and optional collapsing: clicking the title folds the box up smoothly (hiding its children) and unfolds it again.

**Inherits:** `Panel`

**Key properties:**
- `TitleStyle As MGroupBoxStyle` — Classic, Header, Tab, Pill or Underline
- `TitleAlignment As MTitleAlignment` — Left, Center or Right (mirrored in RTL)
- `TitleFont As Font` / `TitleColor As Color` / `TitleBackColor As Color` / `TitleGradientColor As Color`
- `TitleImage As Image` / `TitleImageSize As Size` — picture shown before the title
- `BorderColor As Color` / `BorderThickness As Integer` / `BorderRadius As Integer` / `BorderDash As DashStyle`
- `FillColor As Color` / `FillGradientColor As Color` / `GradientAngle As Single`
- `Collapsible As Boolean` — clicking the title folds/unfolds the box
- `Expanded As Boolean` — current fold state
- `AnimationDuration As Integer` — fold/unfold duration in ms
- ...and more.

**Key events:**
- `ExpandedChanged` — raised when Expanded changes

**Example:**
```vb
Dim grp As New MGroupBox()
grp.Text = "Settings"
grp.TitleStyle = MGroupBoxStyle.Header
grp.Collapsible = True
AddHandler grp.ExpandedChanged, AddressOf OnGroupExpandedChanged
Controls.Add(grp)
```

### MGroupBoxPlus

MGroupBox with premium extras: a coloured accent stripe, a (spinning) gradient border, a soft glow on hover, a sub-title line, a badge, an inner shadow and a glossy/shining header; all off by default.

**Inherits:** `MGroupBox`

**Key properties:**
- `AccentSide As MGroupAccentSide` — side (None, Left, Top, Right, Bottom) that gets a coloured stripe
- `AccentColor As Color` / `AccentGradientColor As Color` / `AccentWidth As Integer`
- `BorderGradientColor As Color` / `BorderGradientAngle As Single` / `AnimateBorder As Boolean` / `BorderSpinSpeed As Integer`
- `GlowColor As Color` / `GlowSize As Integer` — soft glow on hover (needs GlowColor)
- `SubTitle As String` / `SubTitleFont As Font` / `SubTitleColor As Color`
- `BadgeText As String` / `BadgeColor As Color` / `BadgeTextColor As Color`
- `InnerShadow As Integer` — depth of a soft inner shadow under the title
- `HeaderGloss As Boolean` / `AnimateShine As Boolean` — header-band effects (TitleStyle = Header only)

**Example:**
```vb
Dim grp As New MGroupBoxPlus()
grp.Text = "Account"
grp.AccentSide = MGroupAccentSide.Left
grp.AccentColor = Color.FromArgb(94, 148, 255)
grp.BadgeText = "NEW"
Controls.Add(grp)
```

### MHeartEffect

A non-visual particle-effects component: drop it on the form, point Target at a control (e.g. a Like button), choose a Preset (Love/hearts, Bubbles, Confetti, Fireworks, Snow, Stars, Embers, Sakura), and particles rise/burst from it on Click, Hover, Always, or on demand from code. The effect is drawn on its own transparent window next to the Target so it is never clipped and never blocks the mouse.

**Inherits:** `Component`

**Key properties:**
- `Target As Control` — the control particles come out of
- `Active As Boolean` — master switch
- `Trigger As MFxTrigger` — Click, Hover, Always or Manual
- `Preset As MBubblePreset` — applies a ready-made shape/colour/motion combination
- `Shape As MBubbleShape` / `ParticleImage As Image` / `FillStyle As MBubbleFill`
- `ColorMode As MBubbleColorMode` / `ParticleColor As Color` / `ParticleEndColor As Color` / `PaletteText As String`
- `Count As Integer` — particles per burst
- `EmitRate As Single` — particles per second for Hover/Always/StartEmitting
- `MaxParticles As Integer`
- `Lifetime As Integer` / `Gravity As Single` / `Sway As Single`
- ...and more.

**Example:**
```vb
Dim fx As New MHeartEffect()
fx.Target = btnLike
fx.Preset = MBubblePreset.Love
fx.Trigger = MFxTrigger.Click
' fx.Play() can also be called from code to burst particles manually
```

### MHeatmap

A grid heatmap control: feed it a `Double(,)` with `SetData` and it colours every cell on a gradient from LowColor/EmptyColor to HighColor, like a GitHub contributions graph. Cells pop in with a staggered scale/fade the first time data is set; hovering a cell raises CellHover (with a built-in tooltip) and clicking raises CellClick.

**Inherits:** `MControl`

**Key properties:**
- `AutoRange As Boolean` / `MinValue As Double` / `MaxValue As Double`
- `RowLabels As String()` / `ColumnLabels As String()`
- `CellSize As Integer` / `CellGap As Integer` / `CellRadius As Integer`
- `EmptyColor As Color` / `LowColor As Color` / `HighColor As Color`
- `LabelColor As Color` / `ShowLegend As Boolean`
- `Animate As Boolean` / `AnimationDuration As Integer`
- `Rows As Integer` / `Columns As Integer` (read-only)

**Key events:**
- `CellHover` — raised when the mouse hovers a cell
- `CellClick` — raised when a cell is clicked

**Example:**
```vb
Dim hm As New MHeatmap()
hm.CellSize = 12
hm.HighColor = Color.FromArgb(30, 120, 60)
hm.SetData(myDoubleArray)
AddHandler hm.CellClick, AddressOf OnHeatmapCellClick
Controls.Add(hm)
```

### MImageButton

A button whose content is a picture, with per-state images (hover/pressed/disabled), smooth hover/press scaling, hover/disabled opacity, grayscale when disabled, and circular or rounded clipping for avatar-style buttons.

**Inherits:** `MButton`

**Key properties:**
- `HoverImage As Image` / `PressedImage As Image` / `DisabledImage As Image`
- `ImageFit As ImageFit` — Center, Zoom, Stretch or Cover
- `ImagePadding As Integer`
- `HoverScale As Single` / `PressScale As Single` — scale on hover/press (ignored when ClipImage is on)
- `NormalOpacity As Single` / `HoverOpacity As Single` / `DisabledOpacity As Single`
- `GrayscaleWhenDisabled As Boolean`
- `ClipImage As Boolean` — clip the picture to the rounded/circular shape (avatars)
- `Circular As Boolean` — makes the button a perfect circle

**Example:**
```vb
Dim btn As New MImageButton()
btn.Image = My.Resources.Avatar
btn.ClipImage = True
btn.Circular = True
Controls.Add(btn)
```

### MImageCheckBox

A check box whose indicator is a picture: one picture for Unchecked and one for Checked (optionally a third for Indeterminate), each with its own size, swapped with a configurable transition (Fade, Zoom, Flip, Rotate, Slide), plus optional glow, ring, grayscale, hover/press scaling, tilt and a pop animation on check.

**Inherits:** `MCheckBox`

**Key properties:**
- `UncheckedImage As Image` / `CheckedImage As Image` / `IndeterminateImage As Image`
- `UncheckedImageSize As Size` / `CheckedImageSize As Size`
- `KeepAspectRatio As Boolean` / `ImageGap As Integer` / `ShowBox As Boolean`
- `SwapEffect As MImageSwapEffect` — Fade, Zoom, Flip, Rotate or Slide
- `UncheckedOpacity As Single` / `CheckedOpacity As Single` / `GrayWhenUnchecked As Boolean`
- `HoverScale As Single` / `PressScale As Single` / `CheckedTilt As Single` / `PopOnCheck As Boolean`
- `CheckedGlow As Boolean` / `GlowColor As Color` / `GlowSize As Integer`
- `CheckedRing As Boolean` / `RingColor As Color` / `RingThickness As Single`

**Example:**
```vb
Dim chk As New MImageCheckBox()
chk.UncheckedImage = My.Resources.StarOutline
chk.CheckedImage = My.Resources.StarFilled
chk.SwapEffect = MImageSwapEffect.Zoom
chk.PopOnCheck = True
Controls.Add(chk)
```

### MImageRadioButton

A radio button whose indicator is a picture: one picture for not-selected and one for selected, each with its own size, with the same swap-effect, glow, ring, grayscale, hover/press-scale, tilt and pop-on-select options as MImageCheckBox.

**Inherits:** `MRadioButton`

**Key properties:**
- `UnselectedImage As Image` / `SelectedImage As Image`
- `UnselectedImageSize As Size` / `SelectedImageSize As Size`
- `KeepAspectRatio As Boolean` / `ImageGap As Integer` / `ShowBox As Boolean`
- `SwapEffect As MImageSwapEffect`
- `UnselectedOpacity As Single` / `SelectedOpacity As Single` / `GrayWhenUnselected As Boolean`
- `HoverScale As Single` / `PressScale As Single` / `SelectedTilt As Single` / `PopOnSelect As Boolean`
- `SelectedGlow As Boolean` / `GlowColor As Color` / `ImageGlowSize As Integer`
- `SelectedRing As Boolean` / `RingColor As Color` / `RingThickness As Single`

**Example:**
```vb
Dim opt As New MImageRadioButton()
opt.UnselectedImage = My.Resources.PlanBasicOff
opt.SelectedImage = My.Resources.PlanBasicOn
opt.SelectedGlow = True
Controls.Add(opt)
```

### MLabel

A label with text effects (gradient, shadow, blur/shadow-blur, outline, glow), a marker-style highlight, a decorative line, an image, rotation, rounded background and border, link behaviour, auto size, and eight text animations (Shimmer, Pulse, Rainbow, GradientFlow, Typewriter, Blink, Wave, Marquee).

**Inherits:** `MControl`

**Key properties:**
- `TextAlign As ContentAlignment` / `WordWrap As Boolean` / `TextTrimming As StringTrimming`
- `TextRotation As MTextRotation` — 0/90/180/270 degrees
- `TextGradientColor As Color` / `TextGradientAngle As Single`
- `ShadowColor As Color` / `ShadowOffset As Point` / `ShadowBlur As Integer`
- `OutlineColor As Color` / `OutlineWidth As Single`
- `GlowColor As Color` / `GlowSize As Integer`
- `HighlightColor As Color` / `HighlightPadding As Integer` — marker-style highlight behind the text
- `LineColor As Color` / `LineGradientColor As Color` / `LineThickness As Integer` — decorative line under the text
- `Image As Image` / `ImageSize As Size` / `ImageAlign As MLabelImageAlign` / `ImageGap As Integer`
- `IsLink As Boolean` / `LinkHoverColor As Color` / `UnderlineOnHover As Boolean`
- `TextAnimation As MLabelAnimation` / `AnimationSpeed As Integer` / `AnimationColor As Color`
- ...and more.

**Example:**
```vb
Dim lbl As New MLabel()
lbl.Text = "Welcome back"
lbl.TextGradientColor = Color.FromArgb(99, 102, 241)
lbl.TextAnimation = MLabelAnimation.Shimmer
Controls.Add(lbl)
```

### MLabelPlus

MLabel with rich text: write one sentence in several colours and styles via the Segments collection or markup (e.g. `"[color=#ef4444]red[/color] [b]bold[/b]"`), decorate the letters themselves (script, gothic, circled, small caps, upside down, and more via TextMode), add ornaments before/after the text, a big first letter, custom line spacing, and automatic right-to-left detection. All MLabel effects still work.

**Inherits:** `MLabel`

**Key properties:**
- `UseMarkup As Boolean` — Text is parsed as markup (beats Segments, which beat plain Text)
- `TextMode As MTextStyleMode` — letter decoration style applied to the whole text
- `TextPrefix As String` / `TextSuffix As String`
- `OrnamentStyle As MOrnament` / `OrnamentColor As Color` — symbols before/after the text
- `FirstLetterScale As Single` / `FirstLetterColor As Color` — drop-cap style first letter
- `LineSpacing As Integer`
- `AutoDirection As Boolean` — automatic right-to-left detection

**Key methods:**
- `AppendText(text, color, bold)` — adds a piece of text at the end
- `ClearSegments()` — removes all pieces (plain Text is used again)

**Example:**
```vb
Dim lbl As New MLabelPlus()
lbl.UseMarkup = True
lbl.Text = "Status: [color=#22c55e][b]Online[/b][/color]"
Controls.Add(lbl)
```

### MLinkLabel

A fully custom-drawn link label: one link over the whole text (default) or many links inside the text via the Links collection (by position), markup (`"Read the <a href='https://x.com'>terms</a>"`), or `Links.AddText`. Colours for normal, hover, pressed, visited and disabled states fade smoothly; underline modes (Always, Hover, Never, Animated) in four line styles; optional hover pill background, glow, a leading icon, a trailing arrow, visited tracking, URL opening (http/https/mailto/tel/ftp only), and a copy-link context menu. Keyboard accessible (Tab between links, Enter/Space to open).

**Inherits:** `MControl`

**Key properties:**
- `Links As MLinkCollection` — individual links by text position
- `Url As String` — address used by the whole-text link
- `UseMarkup As Boolean` / `WholeTextLink As Boolean`
- `OpenUrlOnClick As Boolean` / `MarkVisitedOnClick As Boolean` / `AllowCopyLink As Boolean`
- `LinkColor As Color` / `LinkHoverColor As Color` / `LinkPressedColor As Color` / `LinkVisitedColor As Color` / `LinkDisabledColor As Color`
- `UnderlineMode As MLinkUnderline` / `UnderlineStyle As MLinkUnderlineStyle` / `UnderlineThickness As Single`
- `HoverBackColor As Color` / `HoverBackRadius As Integer` / `GlowOnHover As Boolean`
- `Icon As MLinkIcon` / `IconSize As Integer` / `ArrowKind As MLinkArrow`
- ...and more.

**Key events:**
- `LinkClicked` — raised when a link is clicked or opened with the keyboard (set `Handled` to stop the Url opening)
- `LinkHovered` — raised when the mouse enters/leaves a link

**Example:**
```vb
Dim lnk As New MLinkLabel()
lnk.Text = "Read the terms and conditions"
lnk.Links.AddText("terms and conditions", "https://example.com/terms")
lnk.OpenUrlOnClick = True
AddHandler lnk.LinkClicked, AddressOf OnLinkClicked
Controls.Add(lnk)
```

### MListBox

A custom-drawn list box that stays light (only visible rows are painted): items are `MListItem` objects with Text, SubText (second line), Badge, ImageIndex, Checked, Enabled, IsHeader (group titles), ForeColor, BackColor and Tag. Supports None/One/MultiSimple/MultiExtended selection, five visual styles (Flat, Rounded, Cards, Underline, AccentBar, Pill), colour presets, a live-filter search box, drag reordering, smooth scrolling, separators, alternating rows and check boxes.

**Inherits:** `Control`

**Key properties:**
- `Items As MListItemCollection` — `Items.Add("text")` / `Items.AddRange(strings)`
- `SelectionMode As MListSelectionMode` / `Style As MListStyle` / `Preset As MListPreset`
- `ItemHeight As Integer` / `CornerRadius As Integer` / `ItemPadding As Integer`
- `ShowCheckBoxes As Boolean` / `ShowSearchBox As Boolean` / `TypeAhead As Boolean` / `AllowReorder As Boolean`
- `SmoothScroll As Boolean` / `ShowSeparators As Boolean` / `AlternateRows As Boolean` / `ShowImages As Boolean`
- `SelectedIndex As Integer` / `SelectedItem As MListItem` / `SelectedItems As MListItem()` / `CheckedItems As MListItem()`
- `FilterText As String`
- ...and more.

**Key events:**
- `SelectedIndexChanged` — selection changed
- `ItemClick` / `ItemDoubleClick` — an item was clicked
- `ItemCheckedChanged` — an item's check state changed
- `ItemReordered` — an item was dragged to a new position (AllowReorder)

**Example:**
```vb
Dim lb As New MListBox()
lb.Style = MListStyle.Cards
lb.ShowSearchBox = True
lb.Items.AddRange(New String() {"Alpha", "Beta", "Gamma"})
AddHandler lb.SelectedIndexChanged, AddressOf OnListSelectionChanged
Controls.Add(lb)
```

### MListBoxPlus

MListBox with a lot of extra beauty, all off by default so with no change it looks like MListBox: ready-made themes (Glass, Neon, Aurora, Sakura, Terminal, Paper), background/border transparency, shadow and glow, selection/hover/item-pop animation, click ripple, item status dots and progress bars.

**Inherits:** `MListBox`

**Key properties:**
- `Theme As MListPlusTheme` — Custom, Glass, Neon, Aurora, Sakura, Terminal or Paper
- `BackgroundOpacity As Integer` / `TransparentBackground As Boolean` / `BorderOpacity As Integer`
- `BackGradientColor As Color` / `BackGradientAngle As Single` / `GlassHighlight As Boolean`
- `ShadowSize As Integer` / `ShadowColor As Color` / `ShadowOffsetY As Integer`
- `SelectionGradientColor As Color` / `SelectionGlow As Boolean` / `GlowSize As Integer` / `SelectedBold As Boolean`
- `AnimateHover As Boolean` / `AnimateSelection As Boolean` / `AnimateItems As Boolean` / `ClickRipple As Boolean`
- `ImageShape As MImageShape` / `FadeEdges As Boolean`
- `ShowStatusDots As Boolean` / `ShowProgress As Boolean` / `ProgressColor As Color`

**Example:**
```vb
Dim lb As New MListBoxPlus()
lb.Theme = MListPlusTheme.Neon
lb.AnimateSelection = True
lb.ShowStatusDots = True
Controls.Add(lb)
```

### MListView

A light, fully custom-drawn list view with Details (columns, resizable and sortable header), Tiles and Icons view modes. Extras (check boxes, groups, grid lines, alternate rows, smooth scroll, initials for items without images) are off by default.

**Inherits:** `Control`

**Key properties:**
- `Columns As MColumnCollection` / `Items As MViewItemCollection`
- `ViewMode As MViewMode` — Details, Tiles or Icons
- `SelectionMode As MListSelectionMode` / `Style As MListStyle` / `Preset As MListPreset`
- `ItemHeight As Integer` / `ShowHeader As Boolean` / `HeaderHeight As Integer`
- `TileSize As Size` / `IconSize As Integer`
- `ShowCheckBoxes As Boolean` / `ShowGroups As Boolean` / `ShowGridLines As Boolean`
- `AllowColumnSort As Boolean` / `AllowColumnResize As Boolean` / `SortColumn As Integer` / `SortOrder As SortOrder`
- `ImageList As ImageList` / `ShowInitials As Boolean`
- ...and more.

**Key events:**
- `SelectedIndexChanged` — selection changed
- `ItemClick` / `ItemDoubleClick` — an item was clicked
- `ItemCheckedChanged` — an item's check state changed
- `ColumnClick` / `ColumnWidthChanged` — header interaction

**Example:**
```vb
Dim lv As New MListView()
lv.ViewMode = MViewMode.Details
lv.Columns.Add("Name", 160)
lv.Columns.Add("Size", 80)
lv.Items.Add("Report.docx", "1.2 MB")
Controls.Add(lv)
```

### MMessageDialog

A message box packaged as a non-visual COMPONENT (it sits in the designer tray, like a Timer) rather than a static class. `Show(...)` returns a DialogResult (Modal) or returns immediately in Modeless/toast mode (use the Closed event); `ShowInfo`/`ShowSuccess`/`ShowWarning`/`ShowError`/`ShowQuestion` are shortcuts and `ShowCustom` lets you supply your own button texts. Features animated vector icons, accent strips, gradients, soft shadows, nine colour presets, seven entrance animations, a dimmed backdrop, a "do not ask again" check box, sound, eight screen positions and an auto-close countdown timer.

**Inherits:** `Component`

**Key properties:**
- `Title As String` / `Message As String` / `Icon As MDialogIcon` / `Buttons As MDialogButtons`
- `BackColor As Color` / `BackColor2 As Color` / `BorderColor As Color` / `AccentColor As Color`
- `CornerRadius As Integer` / `ShowShadow As Boolean` / `AccentBar As MDialogBar`
- `Mode As MDialogMode` (Modal/Modeless) / `Position As MDialogPosition`
- `DimBackground As Boolean` / `DimOpacity As Integer`
- `AutoCloseSeconds As Integer` / `ShowCountdown As Boolean` / `TimeoutResult As DialogResult`
- `Animation As MDialogAnimation` / `AnimationDuration As Integer`
- `CheckBoxText As String` / `Sound As MDialogSound`
- ...and more.

**Key events:**
- `Shown` — the dialog appeared
- `ButtonClick` — a button was clicked (set `Cancel` to keep the dialog open)
- `Closed` — the dialog closed (also for Modeless/Toast)

**Example:**
```vb
Dim dlg As New MMessageDialog()
dlg.Title = "Delete file?"
dlg.Message = "This cannot be undone."
Dim result As DialogResult = dlg.ShowQuestion("Delete file?", "Confirm")
If result = DialogResult.Yes Then DeleteFile()
```

### MMessageDialogPlus

A second message-dialog COMPONENT (also sits in the tray, like a Timer) built around the classic first properties Buttons, Caption, Icon, Parent, Style and Text. Adds a Details box (monospace, e.g. for an error trace), a clickable FooterText link, up to four CustomButtons (read back via LastButtonIndex), a Toast(...) method for self-closing corner notifications, 12 styles and 17 animated icons.

**Inherits:** `Component`

**Key properties:**
- `Buttons As MDialogButtons` / `Caption As String` / `Icon As MDialogIcon` / `Parent As Form` / `Style As MDialogStyle` / `Text As String`
- `Details As String` / `FooterText As String` / `CustomButtons As String`
- `BackColor As Color` / `AccentColor As Color` / `CornerRadius As Integer`
- `AutoCloseSeconds As Integer` / `ShowCountdown As Boolean`
- `Animation As MDialogAnimation` / `DimBackground As Boolean` / `Position As MDialogPosition`
- ...and more.

**Key events:**
- `Shown` — the dialog appeared
- `ButtonClick` — a button was clicked (set `Cancel` to keep the dialog open)
- `Closed` — the dialog closed (also for Toast/Modeless)
- `FooterClick` — FooterText was clicked

**Example:**
```vb
Dim dlg As New MMessageDialogPlus()
dlg.Style = MDialogStyle.Ocean
dlg.Toast("Saved successfully", "Done", MDialogIcon.Success)
```

### MMouseCrosshair

A non-visual COMPONENT (tray, like a Timer) that replaces the mouse pointer with a custom one and can draw a crosshair (two long lines through the pointer) over a form. Offers 12 cursor styles (Dot, Ring, Cross, Target, Heart, Sparkle, etc.) or a custom CursorImage, colour themes, glow, shadow, opacity, press-shrink, click ripple, smooth follow, an X/Y coordinate label, and a configurable crosshair (solid/dashed/dotted, gap, length limit, glow). Drawn via click-through transparent overlay windows, so the form itself is never repainted.

**Inherits:** `Component`

**Key properties:**
- `TargetControl As Control` — empty = every form of the application
- `Enabled As Boolean` / `CursorStyle As MCursorStyle` / `CursorSize As Integer`
- `CursorColor As Color` / `OutlineColor As Color` / `CursorImage As Image` / `HotSpot As Point` / `Theme As MCursorTheme`
- `ShowGlow As Boolean` / `GlowColor As Color` / `ShowShadow As Boolean` / `Opacity As Integer`
- `ShrinkOnPress As Boolean` / `ClickRipple As Boolean` / `FollowSmoothness As Integer`
- `ShowCoordinates As Boolean` / `CoordinatesFormat As String`
- `ShowCrosshair As Boolean` / `CrosshairMode As MCrosshairMode` / `CrosshairColor As Color` / `CrosshairThickness As Integer`
- ...and more.

**Key events:**
- `PositionChanged` — raised when the pointer moves over a form (screen and client position)

**Example:**
```vb
Dim crosshair As New MMouseCrosshair()
crosshair.CursorStyle = MCursorStyle.Target
crosshair.ShowCrosshair = True
crosshair.CrosshairColor = Color.FromArgb(255, 255, 80, 80)
```

### MMouseStateHandler

A non-visual COMPONENT (tray, like a Timer) that gives any control, standard or M-control, mouse states: Normal, Hover, Pressed, Focused and Disabled. Each state can change BackColor, ForeColor, the text, font (bold/underline), the pointer and vertical position, with an optional smooth fade between states. Attach a single `Target` or call `Attach`/`AttachChildren` for many controls sharing the same settings.

**Inherits:** `Component`

**Key properties:**
- `Target As Control` / `Enabled As Boolean` / `IncludeChildren As Boolean`
- `NormalBackColor As Color` / `NormalForeColor As Color`
- `HoverBackColor As Color` / `HoverForeColor As Color` / `HoverLighten As Integer` / `HoverText As String` / `HoverBold As Boolean` / `HandCursorOnHover As Boolean`
- `PressedBackColor As Color` / `PressedForeColor As Color` / `PressedLighten As Integer` / `PressedText As String`
- `FocusBackColor As Color` / `FocusForeColor As Color`
- `DisabledBackColor As Color` / `DisabledForeColor As Color`
- `AnimationDuration As Integer`

**Key methods:**
- `Attach(control)` / `AttachChildren(parent, recursive)` / `Detach(control)` / `DetachAll()`
- `GetState(control) As MMouseState`

**Key events:**
- `StateChanged` — raised when a watched control's state changes

**Example:**
```vb
Dim states As New MMouseStateHandler()
states.HoverLighten = 20
states.PressedLighten = -20
states.Attach(btnSave)
```

### MNotificationPaint

A non-visual COMPONENT (tray, like a Timer) that paints a small notification badge ("3", "99+", a dot) directly onto a TargetControl's Paint event. `Count` + `MaxCount` auto-generate the text ("99+"); `Increment`/`Decrement`/`Clear` update it, and `HideWhenZero` hides an empty badge. Supports rounded/circle/square shapes, a dot mode, gradients, soft shadow, opacity, ready colour styles, a spreading pulse animation and a bounce on change.

**Inherits:** `Component`

**Key properties:**
- `TargetControl As Control` / `Text As String` / `Count As Integer` / `MaxCount As Integer` / `HideWhenZero As Boolean`
- `Alignment As MBadgeAlignment` / `Location As Point` / `Offset As Point` / `Size As Size`
- `Shape As MBadgeShape` / `Style As MBadgeStyle` / `BorderRadius As Integer`
- `FillColor As Color` / `FillColor2 As Color` / `ForeColor As Color` / `BorderColor As Color`
- `ShowAsDot As Boolean` / `DotSize As Integer` / `ShowShadow As Boolean` / `Opacity As Integer`
- `PulseEffect As Boolean` / `PopOnChange As Boolean` / `HandCursor As Boolean`

**Key methods:**
- `Increment()` / `Decrement()` / `Clear()` / `Flash()`

**Key events:**
- `BadgeClick` — raised when the badge itself is clicked
- `TextChanged` — raised when Text changes

**Example:**
```vb
Dim badge As New MNotificationPaint()
badge.TargetControl = btnInbox
badge.Alignment = MBadgeAlignment.TopRight
badge.Count = 3
badge.PulseEffect = True
```

### MNumericUpDown

A modern, self-drawn number box with +/- buttons: Value/Minimum/Maximum/Increment/DecimalPlaces, thousands separator, Prefix/Suffix (currency/percent), SpecialValueText at the minimum, and Wrap. Supports real text editing with caret/selection/copy-paste, keyboard and mouse-wheel stepping, press-and-hold repeat (optionally accelerating), three button layouts/shapes/styles, colour presets, and optional value-rolling animation, a progress bar, flash/shake on invalid input and a focus glow.

**Inherits:** `MControl`

**Key properties:**
- `Value As Decimal` / `Minimum As Decimal` / `Maximum As Decimal` / `Increment As Decimal`
- `DecimalPlaces As Integer` / `ThousandsSeparator As Boolean` / `Prefix As String` / `Suffix As String`
- `Wrap As Boolean` / `AllowTyping As Boolean` / `UseMouseWheel As Boolean` / `AutoRepeat As Boolean`
- `ButtonLayout As MNumButtonLayout` / `ButtonStyle As MNumButtonStyle` / `ButtonShape As MNumButtonShape`
- `CornerRadius As Integer` / `ShowShadow As Boolean` / `ShowFocusGlow As Boolean` / `ShowProgress As Boolean`
- `AnimateValue As Boolean` / `FlashOnLimit As Boolean` / `ShakeOnInvalid As Boolean`
- `Preset As MNumPreset`
- ...and more.

**Key events:**
- `ValueChanged` — Value changed
- `LimitReached` — Minimum or Maximum was reached

**Example:**
```vb
Dim num As New MNumericUpDown()
num.Minimum = 0D
num.Maximum = 100D
num.Suffix = "%"
num.AnimateValue = True
AddHandler num.ValueChanged, AddressOf OnQuantityChanged
Controls.Add(num)
```

### MPanel

A light and fast panel with rounded corners, a fill (optionally gradient), a border (optionally gradient, optionally spinning), a shadow with elevation, and optional hover motion (shadow lifts, colours change when hovered). Has no header or scrolling (use MContainer for those); everything extra is off by default.

**Inherits:** `Panel`

**Key properties:**
- `FillColor As Color` / `FillGradientColor As Color` / `GradientAngle As Single` / `GradientSpeed As Single`
- `BorderRadius As Integer` / `BorderThickness As Integer` / `BorderColor As Color` / `BorderGradientColor As Color` / `BorderSpeed As Single`
- `ShowShadow As Boolean` / `ShadowSize As Integer` / `ShadowOffsetY As Integer` / `ShadowColor As Color` / `Elevation As Integer`
- `HoverLift As Boolean` / `HoverFillColor As Color` / `HoverBorderColor As Color`

**Example:**
```vb
Dim panel As New MPanel()
panel.BorderRadius = 12
panel.ShowShadow = True
panel.HoverLift = True
Controls.Add(panel)
```

### MPictureBox

A picture box with rounded corners or circular clipping, a border (solid or spinning gradient), shadow, four fit modes (Normal, Stretch, Zoom, Cover, Center), hover zoom/overlay/caption, grayscale and colour filters (brightness, contrast, saturation, sepia, tint, invert), fade-in, rotate/flip, a zoom-and-pan viewer mode, a placeholder, and asynchronous loading from a file or URL with a spinner or skeleton-shimmer indicator.

**Inherits:** `MControl`

**Key properties:**
- `Image As Image` / `ErrorImage As Image` / `SizeMode As MImageSizeMode` / `MaxImageDimension As Integer`
- `FadeIn As Boolean` / `AnimationDuration As Integer`
- `LoadingStyle As MLoadingStyle` — Spinner, Skeleton or None (used by LoadAsync)
- `BorderRadius As Integer` / `Circle As Boolean` / `BorderThickness As Integer` / `BorderColor As Color` / `BorderGradientColor As Color` / `BorderSpin As Boolean`
- `PlaceholderColor As Color` / `PlaceholderText As String`
- `Grayscale As Boolean` / `Brightness As Single` / `Contrast As Single` / `Saturation As Single` / `Sepia As Single` / `TintColor As Color`
- `HoverZoom As Single` / `HoverOverlayColor As Color` / `HoverText As String`
- `ImageRotation As Single` / `FlipHorizontal As Boolean` / `FlipVertical As Boolean`
- `ViewerMode As Boolean` / `MaxViewerZoom As Single`
- ...and more.

**Key methods:**
- `LoadAsync(location)` — loads a picture from a file path or URL on a background thread
- `ResetView(immediate)` — resets ViewerMode zoom/pan

**Key events:**
- `LoadCompleted` — raised when LoadAsync finishes

**Example:**
```vb
Dim pic As New MPictureBox()
pic.SizeMode = MImageSizeMode.Cover
pic.BorderRadius = 16
pic.FadeIn = True
pic.LoadAsync("https://example.com/photo.jpg")
Controls.Add(pic)
```

### MLanguageManager

A non-visual COMPONENT (tray, like a Timer) that is the core of monstermcGui's translation subsystem: it scans a form and its controls (via reflection) for every translatable piece of text - Text and similar `*Text`/`*Title`/`*Description`/`*Caption`/`*Header` properties, including inside collections held by other monstermcGui controls - and lists each distinct string once in `Items`, so a repeated word ("Save", "Cancel") is translated only once no matter how many controls use it. Add languages to `Languages` (Code, DisplayName, IsRightToLeft), fill in each item's translation by hand via `ShowEditor()` or by importing a `.lang` file, then set `CurrentLanguage` (or use an `MLanguageSwitcher`) to retranslate the whole form at once; a right-to-left language also flips the form's RightToLeft/RightToLeftLayout. `SettingsFolder` + `AutoLoad` + `AutoSave` keep every language on disk as one plain-text `.lang` file per language.

**Inherits:** `Component`

**Key properties:**
- `TargetForm As Form` — the form whose text is managed (defaults to the form the component sits on)
- `Enabled As Boolean` — False keeps the project's own (original) text
- `Items As MLanguageItemCollection` — the distinct texts found, each an `MLanguageItem` with `Original`, `Usage`, `UsageCount`, `GetTranslation`/`SetTranslation`/`HasTranslation`
- `Languages As MLanguageDefinitionCollection` — the languages this manager can switch to (`MLanguageDefinition` has `Code`, `DisplayName`, `IsRightToLeft`)
- `LiveUpdate As Boolean` — changing CurrentLanguage or a translation updates the form immediately at run time
- `ExcludedNames As String` — comma-separated control names to leave untranslated
- `SettingsFolder As String` / `AutoLoad As Boolean` / `AutoSave As Boolean` — persist translations as one `.lang` file per language
- `Scope As MLanguageScope` — ThisForm or AllOpenForms (every form of the application, including ones opened later)
- `CurrentLanguage As String` — the language code currently applied ("" = the project's own base text); setting it retranslates the form at once

**Key methods:**
- `Scan()` — re-scans the form: new texts are added, texts no longer used are removed, existing translations are kept
- `Apply()` — re-applies CurrentLanguage to every tracked property right now
- `ResetToOriginal(languageCode)` — clears translations for one language, or all languages
- `ExportLanguage(languageCode, filePath)` / `ImportLanguage(filePath) As String` — write/read one `.lang` file
- `LoadAllFromFolder(folder)` / `SaveAllToFolder(folder)` — import/export every registered language at once
- `ShowEditor(owner)` — opens the built-in runtime translation editor window (`MLanguageEditorForm`, an internal `Friend` Form restyled with monstermcGui's own controls) where translations can be typed/edited for every piece of text, with no Visual Studio or project source needed - this is the same window an `MLanguageSwitcher`'s settings button opens

**Key events:**
- `LanguageApplied` — raised after a language has been applied to the form(s)
- `LanguagesChanged` — raised when the Languages collection changes
- `Scanned` — raised after `Scan()` finishes

**Example:**
```vb
Dim lang As New MLanguageManager()
lang.TargetForm = Me
lang.Languages.Add("en", "English")
lang.Languages.Add("ar", "العربية", isRightToLeft:=True)
lang.Scan()
AddHandler lang.LanguageApplied, AddressOf OnLanguageApplied
lang.CurrentLanguage = "ar"
```

### MLanguageSwitcher

The "change language" control for an MLanguageManager: point `LanguageManager` at your manager and the control builds itself from whatever is in its `Languages` collection - either a row of small pill buttons or a drop-down (automatically once there are more languages than `DropdownThreshold`). Clicking a language sets `MLanguageManager.CurrentLanguage`, retranslating the whole form; the switcher rebuilds itself automatically when languages are added or removed, and stays in sync even if the language is changed from code. An optional settings icon opens `MLanguageManager.ShowEditor()`, the built-in runtime translation editor, letting an end user who only has the compiled application type translations for every piece of text and export/import `.lang` files, with no Visual Studio or project source involved.

**Inherits:** `MControl`

**Key properties:**
- `LanguageManager As MLanguageManager` — the manager this switcher controls
- `Style As MLanguageSwitcherStyle` — Buttons (pill buttons side by side) or Dropdown
- `DropdownThreshold As Integer` — switches to Dropdown automatically past this many languages, even while Style is Buttons (0 = never auto-switch)
- `CornerRadius As Integer` / `Spacing As Integer` — pill button geometry
- `ActiveColor As Color` / `ActiveTextColor As Color` — the currently selected language's pill
- `IdleColor As Color` / `IdleTextColor As Color` / `HoverColor As Color` — inactive pills
- `ShowSettingsButton As Boolean` — shows a small settings icon that opens `MLanguageManager.ShowEditor()`

**Example:**
```vb
Dim switcher As New MLanguageSwitcher()
switcher.LanguageManager = lang
switcher.Style = MLanguageSwitcherStyle.Buttons
switcher.ShowSettingsButton = True
Controls.Add(switcher)
```

### MPictureBoxPlus

The "everything" picture box. It inherits all of `MPictureBox` and adds blur (optionally lifted on hover), interactive crop (rectangle or circle) with `GetCroppedImage`, a magnifier lens, a caption bar, a badge, a status dot, a watermark, a disk cache for pictures loaded from URLs and a parallax effect; every extra is off by default.

**Inherits:** `MPictureBox`

**Key properties:**
- `BlurRadius As Integer` — blur strength (0 = off); the blurred copy is made once per picture
- `UnblurOnHover As Boolean` — the blur fades away while the mouse is over the picture
- `Magnifier As Boolean` — a magnifying lens follows the mouse over the picture
- `MagnifierZoom As Single` — magnification of the lens
- `CropMode As Boolean` — the user drags a selection on the picture; read it with `GetCroppedImage`
- `CropCircle As Boolean` — the selection is a circle (profile picture)
- `CaptionText As String` / `CaptionSubText As String` — title and sub-line shown in a bar over the picture
- `CaptionPosition As MCaptionPosition` — top or bottom of the picture
- `BadgeText As String` — text of a small badge (a number, "NEW"...)
- `StatusDot As Boolean` — shows an online / status dot (avatar style)
- `WatermarkText As String` / `WatermarkImage As Image` — text / logo drawn in a corner of the picture
- `ParallaxStrength As Single` — the picture shifts a little against the mouse movement
- `CacheFolder As String` — folder where downloaded pictures are cached so they load instantly next time
- ...and more.

**Key events:**
- `CropChanged` — raised after the user finishes dragging a crop selection

**Example:**
```vb
Dim pic As New MPictureBoxPlus()
pic.CaptionText = "Mount Fuji"
pic.CaptionSubText = "Honshu, Japan"
pic.StatusDot = True
pic.Magnifier = True
AddHandler pic.CropChanged, AddressOf Pic_CropChanged
Me.Controls.Add(pic)
```

### MProgressBar

Smooth progress bar: the bar glides to new values, with optional gradient, colour by value, animated stripes, shimmer, buffer bar, segments, indeterminate (marquee) mode, text drawn in two colours (over the bar / over the track), vertical orientation, RTL, click animation and tooltip. Everything extra is off by default, and the animation clock only runs while something moves.

**Inherits:** `MControl`

**Key properties:**
- `Value As Single` — current value (between Minimum and Maximum)
- `Minimum As Single` / `Maximum As Single` — value range
- `BufferValue As Single` — second, lighter bar behind the main one (e.g. buffered data)
- `Orientation As MProgressOrientation` — horizontal or vertical
- `BarColor As Color` / `BarGradientColor As Color` — bar colour(s)
- `ColorByValue As Boolean` — bar colour follows the value (low/mid/high)
- `Striped As Boolean` / `Shimmer As Boolean` — visual effects on the bar
- `Indeterminate As Boolean` — unknown progress: a segment slides back and forth
- `SegmentCount As Integer` — split the bar into this many blocks
- `ShowText As Boolean` / `TextFormat As String` — text drawn on the bar ({0}=percent, {1}=value, {2}=maximum)
- `AnimationDuration As Integer` — how long the bar takes to glide to a new value, ms
- ...and more.

**Key events:**
- `ValueChanged` — raised whenever `Value` changes
- `Completed` — raised the moment the value reaches `Maximum`

**Example:**
```vb
Dim bar As New MProgressBar()
bar.Maximum = 100
bar.ShowText = True
bar.ColorByValue = True
AddHandler bar.Completed, AddressOf Bar_Completed
Me.Controls.Add(bar)
bar.Value = 42
```

### MProgressBarPlus

The "everything" progress bar. It inherits all of `MProgressBar` and adds a title row with a live value label, step labels, milestones, an interactive draggable thumb with a value bubble, glow, a rainbow/gradient-flow bar, particles, pulse, glossy look, a zero-based (negative value) mode and named states (paused, failed, succeeded, completed) with their own colours.

**Inherits:** `MProgressBar`

**Key properties:**
- `TitleText As String` — label shown above the bar
- `ShowValueLabel As Boolean` / `ValueLabelFormat As String` — live value label next to the title
- `MilestoneValues As String` — comma-separated values that get a marker on the track
- `ShowThumb As Boolean` / `Interactive As Boolean` — a draggable thumb the user can move
- `SnapStep As Single` — snap increment while dragging
- `ShowBubble As Boolean` — a value bubble follows the thumb
- `GlowSize As Integer` / `GlowColor As Color` — glow around the bar
- `RainbowBar As Boolean` / `GradientFlow As Boolean` — animated colour effects
- `State As MProgressState` — Paused / Failed / Succeeded / Completed, each with its own colour
- `ZeroBased As Boolean` / `NegativeColor As Color` — support for values below zero
- `AutoSuccessOnComplete As Boolean` — switches to the success state automatically at 100%
- ...and more.

**Key events:**
- `UserValueChanged` — raised only when the user drags the thumb (not when `Value` is set in code)
- `MilestoneReached` — raised when the bar passes a configured milestone, with an `MMilestoneEventArgs`

**Example:**
```vb
Dim bar As New MProgressBarPlus()
bar.TitleText = "Downloading"
bar.ShowValueLabel = True
bar.MilestoneValues = "25,50,75"
AddHandler bar.MilestoneReached, AddressOf Bar_MilestoneReached
Me.Controls.Add(bar)
```

### MProgressIndicator

A light loading spinner. It is drawn by the control and animated by the shared clock, so it only uses CPU while it is running and visible; nothing moves in the designer. Nothing starts by itself: set Running = True or call Start().

**Inherits:** `MControl`

**Key properties:**
- `Style As MIndicatorStyle` — the spinner look (Arc, Ring, Dots, Bars, Wave, Bounce, Orbit, ...)
- `Preset As MIndicatorPreset` — a ready-made colour preset
- `Running As Boolean` — whether it is animating
- `Speed As Integer` / `Thickness As Integer` — animation speed and stroke thickness
- `IndicatorColor As Color` / `SecondaryColor As Color` — colours (secondary makes a gradient, Arc style only)
- `Count As Integer` — number of dots/bars (applies to Dots, Bars, Wave, Bounce)
- `SweepAngle As Integer` / `Breathing As Boolean` — Arc-style options
- `Determinate As Boolean` — switches to showing an actual `Value`/`Maximum` (Arc and Ring styles only)
- `Value As Integer`, `Minimum As Integer`, `Maximum As Integer` — used when `Determinate` is True
- `ShowPercentage As Boolean` — draws the percent text in determinate mode
- `HideWhenStopped As Boolean` — hides the control while not running

**Key events:**
- `Started` / `Stopped` — raised when the spinner starts or stops
- `Completed` — raised when a determinate run reaches `Maximum`

**Example:**
```vb
Dim spin As New MProgressIndicator()
spin.Style = MIndicatorStyle.Arc
spin.Preset = MIndicatorPreset.Blue
Me.Controls.Add(spin)
spin.Start()
```

### MProgressIndicatorPlus

A rich loading indicator with many styles and shapes (skulls, hearts, stars, ghosts, gears ...). It is drawn by the control and animated by the shared clock, so it uses CPU only while running and visible; nothing starts by itself, and nothing moves in the designer.

**Inherits:** `MControl`

**Key properties:**
- `Style As MIndicatorPlusStyle` — the animation style
- `Shape As MIndicatorShape` — the shape used by shape-based styles (Pulse, Dots, Orbit, Wave, Bounce, Beat, Spin, Flip, Float)
- `Preset As MIndicatorPlusPreset` — ready-made colour preset
- `Running As Boolean` / `Speed As Integer`
- `RainbowMode As Boolean` — cycling colours, ignoring `IndicatorColor`/`SecondaryColor`
- `Easing As MIndicatorEasing` — motion easing curve
- `Determinate As Boolean`, `Value As Integer`, `Minimum As Integer`, `Maximum As Integer` — Arc/Ring determinate mode
- `ShowPercentage As Boolean` / `TextPosition As MIndicatorTextPos`
- `FadeInOut As Boolean` / `IndicatorOpacity As Integer`
- `AutoStopSeconds As Integer` — stops itself automatically after this many seconds
- ...and more.

**Key events:**
- `Started` / `Stopped` / `Completed`
- `ValueChanged` — raised when `Value` changes

**Example:**
```vb
Dim spin As New MProgressIndicatorPlus()
spin.Style = MIndicatorPlusStyle.Orbit
spin.Shape = MIndicatorShape.Star
spin.Running = True
Me.Controls.Add(spin)
```

### MRadialGauge

A radial gauge / speedometer drawn by the control. It repaints only when something changes; the shared animation clock runs only while the value is travelling, so an idle gauge costs nothing.

**Inherits:** `MControl`

**Key properties:**
- `Value As Single`, `Minimum As Single`, `Maximum As Single` — value range
- `Style As MGaugeStyle` — Arc, Segments, Needle, ArcNeedle, Dial
- `Preset As MGaugePreset` — ready-made colour theme
- `StartAngle As Single` / `SweepAngle As Single` — in degrees, 0 = right, clockwise
- `AnimateValue As Boolean` / `AnimationDuration As Integer` / `SpringBounce As Boolean`
- `ShowPeak As Boolean` / `PeakColor As Color` — remembers and shows the highest value reached
- `UseZones As Boolean`, `WarningValue As Single`, `DangerValue As Single` — colour zones
- `ShowTicks As Boolean` / `MajorTickCount As Integer` / `MinorTicksPerMajor As Integer`
- `NeedleShape As MGaugeNeedle` / `NeedleColor As Color` / `HubSize As Integer`
- `ShowValue As Boolean` / `ValueFormat As String` / `Caption As String`
- `Interactive As Boolean` — lets the user drag, use the wheel or the keyboard
- ...and more.

**Key events:**
- `ValueChanged` — raised whenever `Value` changes
- `UserChanged` — raised only when the user changes the value interactively

**Example:**
```vb
Dim gauge As New MRadialGauge()
gauge.Minimum = 0
gauge.Maximum = 200
gauge.Style = MGaugeStyle.Dial
gauge.Interactive = True
AddHandler gauge.UserChanged, AddressOf Gauge_UserChanged
Me.Controls.Add(gauge)
```

### MRadialGaugePlus

A rich radial gauge, drawn by the control. Dropped on a form it looks like a classic dial: a thick grey arc, numbers inside the arc, a thin arrow needle and a small hub; everything else (bezel, second needle, target marker, zones, glow, wobble) is off until turned on.

**Inherits:** `MControl`

**Key properties:**
- `Value As Single` / `SecondValue As Single` — the primary and optional second needle values
- `Minimum As Single` / `Maximum As Single`
- `Preset As MGaugePlusPreset` — ready-made colour theme
- `Style As MGaugeStyle` — Arc, Segments, Needle, ArcNeedle, Dial
- `StartAngle As Single` / `SweepAngle As Single`
- `AnimateValue As Boolean` / `StartupSweep As Boolean` / `Wobble As Boolean`
- `ShowTarget As Boolean` / `TargetValue As Single` — an extra marker value
- `UseZones As Boolean`, `WarningValue As Single`, `DangerValue As Single`, `PulseInDanger As Boolean`
- `NeedleShape As MGaugePlusNeedle` / `NeedleLength As Integer` / `HubStyle As MGaugeHub`
- `ShowSecondNeedle As Boolean` / `SecondNeedleColor As Color`
- `CenterImage As Image` — picture shown at the hub
- `Interactive As Boolean` — drag, wheel or keyboard input
- ...and more.

**Key events:**
- `ValueChanged` / `UserChanged`
- `ZoneChanged` — raised with an `MGaugeZoneEventArgs` when the value crosses into a different zone

**Example:**
```vb
Dim gauge As New MRadialGaugePlus()
gauge.Preset = MGaugePlusPreset.Carbon
gauge.ShowTarget = True
gauge.TargetValue = 80
AddHandler gauge.ZoneChanged, AddressOf Gauge_ZoneChanged
Me.Controls.Add(gauge)
```

### MRadioButton

Modern radio button: animated dot, five styles, hover halo, optional glow, group by parent (or by `GroupName`), arrow-key navigation, RTL, tooltip and click animation. Everything extra is off by default.

**Inherits:** `MControl`

**Key properties:**
- `Checked As Boolean` — selection state
- `AutoCheck As Boolean` — clicking automatically checks the control and unchecks the others in the group
- `GroupName As String` — groups radio buttons across containers (instead of just by parent)
- `RadioStyle As MRadioStyle` — one of five visual styles
- `CircleSize As Integer` / `CircleBackColor As Color` / `CheckedColor As Color` / `MarkColor As Color`
- `BorderThickness As Integer` / `BorderColor As Color` / `HoverBorderColor As Color`
- `HoverHalo As Boolean` / `ShowGlow As Boolean` / `GlowSize As Integer`
- `CircleSide As MBoxSide` — which side the circle sits on relative to the text
- `AnimationDuration As Integer`
- `AutoFit As Boolean` — automatically sizes to the text

**Key events:**
- `CheckedChanged` — raised when `Checked` changes

**Example:**
```vb
Dim opt As New MRadioButton()
opt.Text = "Option A"
opt.GroupName = "Choices"
opt.RadioStyle = MRadioStyle.Modern
AddHandler opt.CheckedChanged, AddressOf Opt_CheckedChanged
Me.Controls.Add(opt)
```

### MRatingStar

A star rating control (stars, hearts, circles ...) drawn by the control. It works with the mouse (hover shows what a click would give) and the keyboard (arrows, Home, End). InnerRatio applies to Star (and Flower). RoundedCorners softens the points of every shape (Star, Diamond, Bolt, Flower, Crown, Cat ...). HoverPop, PopOnClick, Sparkle and AnimateFill are the optional effects. ShowValueText / ShowRatingLabel / TextPosition / TextFormat / RatingLabels control the text. ColorByRating uses LowColor, MidColor and HighColor instead of FilledColor.

**Inherits:** `MControl`

**Key properties:**
- `Value As Single` — current rating
- `[ReadOnly] As Boolean` — view-only mode (property named `ReadOnly`)
- `Precision As MRatingPrecision` — whole, half, or free values
- `Shape As MRatingShape` — Star, Heart, Circle, Diamond, Bolt, Flower, Crown, Cat, etc.
- `MaximumStars As Integer` / `AllowClear As Boolean`
- `Orientation As Orientation` — horizontal row or vertical column
- `FilledColor As Color` / `EmptyColor As Color` / `ColorByRating As Boolean`
- `ShowValueText As Boolean` / `ShowRatingLabel As Boolean` / `TextFormat As String`
- `HoverPop As Boolean` / `Sparkle As Boolean` / `AnimateFill As Boolean` — optional effects
- `StarSize As Integer` / `Spacing As Integer`
- ...and more.

**Key events:**
- `ValueChanged` — raised when the rating is set
- `HoverValueChanged` — raised while the mouse hovers over a potential rating

**Example:**
```vb
Dim stars As New MRatingStar()
stars.MaximumStars = 5
stars.Shape = MRatingShape.Star
stars.AllowClear = True
AddHandler stars.ValueChanged, AddressOf Stars_ValueChanged
Me.Controls.Add(stars)
```

### MRatingStarPlus

A premium, semi-realistic rating control: shapes that look like polished gold, silver, bronze, gems, glass or neon, with a soft shadow, a raised bevel, glassy gloss and cut facets. It is built to cost almost nothing: every shape is painted once into a small cached picture, and painting afterwards is only a few cheap image copies. The animation clock runs only for a moment after a click or a hover (and never in the designer); only ShineInterval above 0 keeps it running.

**Inherits:** `MControl`

**Key properties:**
- `Value As Single` / `[ReadOnly] As Boolean`
- `Material As MRatingMaterial` — Gold, Silver, Bronze, Glossy, Metal, Flat, Neon, Diamond, etc.
- `Shape As MRatingShape` / `StarSize As Integer` / `Spacing As Integer`
- `FilledColor As Color` / `EmptyColor As Color` / `ColorByRating As Boolean`
- `ShowShadow As Boolean` / `ShowGloss As Boolean` / `ShowBevel As Boolean` / `Faceted As Boolean`
- `ShowValueText As Boolean` / `ShowReviewCount As Boolean` / `ReviewCount As Integer`
- `HoverPop As Boolean` / `Sparkle As Boolean` / `AnimateFill As Boolean` / `ShineSweep As Boolean`
- `Orientation As Orientation`
- ...and more.

**Key events:**
- `ValueChanged` — raised when the rating changes
- `UserChanged` — raised only when the user interactively sets the value
- `HoverValueChanged` — raised while hovering

**Example:**
```vb
Dim stars As New MRatingStarPlus()
stars.Material = MRatingMaterial.Gold
stars.MaximumStars = 5
stars.ShowReviewCount = True
stars.ReviewCount = 128
Me.Controls.Add(stars)
```

### MResizeBox

A selection frame with handles that lets the user resize and move another control or the form at run time. Set Target to a control or to the form. At run time the box sits on top of the target (in its parent; in the form itself when the target is the form), follows it automatically and only its frame and handles take mouse input, so the target stays usable (unless MoveFromBody is True). Nothing animates, so it costs nothing when idle.

**Inherits:** `MControl`

**Key properties:**
- `Target As Control` — the control (or form) being resized/moved
- `AllowResize As Boolean` / `AllowMove As Boolean`
- `ResizeHandles As MResizeHandles` — which of the eight handles are active
- `HandleSize As Integer` / `HandleShape As MResizeHandleShape` / `HandleFillColor As Color`
- `BorderColor As Color` / `BorderWidth As Integer` / `BorderDashStyle As DashStyle`
- `MinTargetSize As Size` / `MaxTargetSize As Size`
- `GridSize As Integer` — snap-to-grid increment
- `KeepInParent As Boolean` / `LockAspectRatio As Boolean`
- `ShowSizeTip As Boolean` / `KeyboardNudge As Boolean`
- `Style As MResizeStyle`
- `ShowLabel As Boolean` / `LabelFormat As String` / `LabelPosition As MResizeLabelPos`

**Key events:**
- `TargetChanged` — raised when `Target` is set
- `TargetBoundsChanging` — raised during a drag, with an `MResizeBoxEventArgs` (cancellable)
- `TargetBoundsChanged` — raised once the drag ends

**Example:**
```vb
Dim box As New MResizeBox()
box.Target = SomePanel
box.LockAspectRatio = True
box.ShowSizeTip = True
AddHandler box.TargetBoundsChanged, AddressOf Box_TargetBoundsChanged
Me.Controls.Add(box)
```

### MResizeForm

Makes a borderless form (`FormBorderStyle = None`) resizable and movable, and adds the things such a form usually lacks. Drop it on the form (the Form property is filled in automatically) or set Form in code.

**Inherits:** `Component`

**Key properties:**
- `Form As Form` — the form being managed
- `Enabled As Boolean`
- `AllowResize As Boolean` / `ResizeEdges As MFormEdges` / `GripWidth As Integer` / `CornerSize As Integer`
- `EdgesOverChildren As Boolean` — edges keep working even where docked panels cover the form
- `MoveAreaHeight As Integer` / `MoveControl As Control` / `MoveFromClient As Boolean` — how the form can be dragged
- `DoubleClickToMaximize As Boolean` / `RespectTaskbar As Boolean`
- `CornerRadius As Integer` / `Shadow As Boolean` / `ShowBorder As Boolean` / `BorderColor As Color`
- `ShowSizeGrip As Boolean` / `LockAspectRatio As Boolean`

**Key events:**
- `SizeMoveStarted` / `SizeMoveEnded` — bracket a user resize or move operation

**Example:**
```vb
Dim resizer As New MResizeForm()
resizer.Form = Me
resizer.MoveAreaHeight = 32
resizer.RespectTaskbar = True
AddHandler resizer.SizeMoveEnded, AddressOf Resizer_SizeMoveEnded
```

### MSaveFileDialog

A fully custom "Save As" dialog that replaces the standard `SaveFileDialog`: themed, with a places bar, breadcrumb path, sortable file list, new-folder/rename support and an overwrite confirmation, while exposing many of the same familiar properties and the `FileOk` event. Same first properties as the standard dialog: AddExtension, CheckPathExists, CreatePrompt, DefaultExt, FileName, Filter, FilterIndex, InitialDirectory, OverwritePrompt, Title, ValidateNames; event FileOk (set e.Cancel to refuse a name); OpenFile() creates the file. Places bar (Desktop, Documents, Downloads, Pictures, Music, Videos and the drives with a free-space bar), breadcrumb path bar (click a part, or click the empty space / press Ctrl+L to type a path), back / forward / up, a sortable list (name, date, type, size) with a thin scroll bar, New folder (Ctrl+Shift+N) and rename (F2) in place, a "Save as type" list, and an overwrite confirmation.

**Inherits:** `Component`

**Key properties:**
- `Title As String` / `FileName As String` / `FileNames As String()`
- `InitialDirectory As String` / `Filter As String` / `FilterIndex As Integer` / `DefaultExt As String`
- `AddExtension As Boolean` / `OverwritePrompt As Boolean` / `CheckPathExists As Boolean` / `CreatePrompt As Boolean`
- `Theme As MSaveTheme` / `AccentColor As Color` / `CornerRadius As Integer`
- `ShowPlaces As Boolean` / `ShowNewFolderButton As Boolean` / `ShowSearchBox As Boolean` / `ShowStatusBar As Boolean`
- `ShowHiddenFiles As Boolean` / `AutoComplete As Boolean` / `RememberLastFolder As Boolean`
- `Texts As MSaveTexts` — all UI strings for localization (read-only container)
- `Animation As Boolean` / `ShowShadow As Boolean`

**Key events:**
- `FileOk` — cancellable, raised before the dialog closes with an accepted name
- `FileAccepted` — raised after the name is accepted

**Example:**
```vb
Dim dlg As New MSaveFileDialog()
dlg.Filter = "PNG Image|*.png|All files|*.*"
dlg.Theme = MSaveTheme.Dark
AddHandler dlg.FileOk, AddressOf Dlg_FileOk
If dlg.ShowDialog(Me) = DialogResult.OK Then
    MessageBox.Show(dlg.FileName)
End If
```

### MScrollBar

*MScrollBar.vb — the file defines `MScrollBarBase` (`<ToolboxItem(False)>`, internal shared engine) plus two genuine toolbox controls, documented below.*

`MScrollBarBase` is a fully custom-drawn scroll bar (same Minimum / Maximum / Value / LargeChange / SmallChange logic as the standard one) with gradient pill thumb, arrow buttons, smooth scrolling, auto-hide, hover-expand, colour presets, mouse-wheel binding and RTL support. Everything extra is off by default and nothing animates in the designer. `MVScrollBar` and `MHScrollBar` are the vertical and horizontal flavors that consumers actually place on a form.

**Inherits:** `Control` (via `MScrollBarBase`)

**Key properties:**
- `Minimum As Integer` / `Maximum As Integer` / `Value As Integer`
- `LargeChange As Integer` / `SmallChange As Integer`
- `Preset As MScrollPreset` — ready-made colour scheme
- `TrackColor As Color` / `ThumbColor As Color` / `ThumbHoverColor As Color` / `ThumbPressedColor As Color`
- `ArrowColor As Color` / `ShowArrows As Boolean`
- `TrackRadius As Integer` / `ThumbRadius As Integer` / `MinThumbSize As Integer`
- `SmoothScroll As Boolean` / `SmoothDuration As Integer`
- `AutoHide As Boolean` / `AutoHideDelay As Integer` / `HoverExpand As Boolean`
- `WheelLines As Integer` / `WheelControl As Control` — bind mouse-wheel scrolling to another control

**Key events:**
- `Scroll` — standard `ScrollEventHandler`, raised while scrolling
- `ValueChanged` — raised whenever `Value` changes

**Example:**
```vb
Dim vbar As New MVScrollBar()
vbar.Minimum = 0
vbar.Maximum = 100
vbar.Preset = MScrollPreset.Modern
AddHandler vbar.ValueChanged, AddressOf VBar_ValueChanged
Me.Controls.Add(vbar)
```

### MScrollBarPlus

*MScrollBarPlus.vb — the file defines `MScrollBarPlusBase` (`<ToolboxItem(False)>`, internal shared engine) plus two genuine toolbox controls, documented below.*

`MScrollBarPlusBase` adds 12 looks (ScrollStyle), thumb effects, glow and shadow, a progress fill, ticks, arrow styles with round / rounded buttons and a value bubble while dragging. Everything extra is off by default. `MVScrollBarPlus` and `MHScrollBarPlus` are the vertical and horizontal controls placed on forms.

**Inherits:** `MScrollBarBase` (via `MScrollBarPlusBase`)

**Key properties:**
- `ScrollStyle As MScrollStyle` — one of 12 complete looks
- `ThumbEffect As MThumbEffect` / `EffectSpeed As Integer`
- `GlowColor As Color` / `GlowSize As Integer`
- `ThumbShadow As Boolean` / `TrackInset As Boolean`
- `ShowProgress As Boolean` / `ProgressColor As Color` / `ProgressGradientColor As Color`
- `TickCount As Integer` / `TickColor As Color`
- `SegmentSize As Integer`
- `ArrowStyle As MScrollArrowStyle` / `ArrowButtonShape As MArrowButtonShape`
- `ShowValueTip As Boolean` / `ValueTipFormat As String` — bubble shown while dragging the thumb

**Key events:**
(inherits `Scroll` and `ValueChanged` from `MScrollBarBase`; no additional events declared)

**Example:**
```vb
Dim hbar As New MHScrollBarPlus()
hbar.ScrollStyle = MScrollStyle.Glass
hbar.ShowValueTip = True
hbar.ShowProgress = True
Me.Controls.Add(hbar)
```

### MSearchBox

A search box: placeholder text, a search icon, an "x" clear button that only shows up once there is something to clear, a drop-down suggestion list (filtered locally against `Suggestions`, or filled live by handling `SuggestionsNeeded`), keyboard navigation and a debounced `Search` event.

**Inherits:** `MControl`

**Key properties:**
- `Suggestions As MSearchSuggestionCollection` — the local suggestion list
- `PlaceholderText As String` / `PlaceholderColor As Color`
- `ShowSearchIcon As Boolean` / `ShowClearButton As Boolean` / `IconColor As Color`
- `CornerRadius As Integer` / `BorderColor As Color` / `FocusBorderColor As Color` / `BorderWidth As Integer`
- `DebounceDelay As Integer` — delay before `Search` fires after typing stops
- `FilterMode As MSearchFilterMode` / `CaseSensitive As Boolean`
- `MaxVisibleSuggestions As Integer`
- `SelectedSuggestion As MSearchSuggestion` — read-only, the currently highlighted suggestion

**Key events:**
- `Search` — raised (debounced) with the typed text, as `MSearchEventArgs`
- `SuggestionSelected` — raised when the user picks a suggestion, as `MSuggestionEventArgs`
- `SuggestionsNeeded` — raised to let you fill suggestions live (server-side/async search)
- `Cleared` — raised when the clear button empties the box

**Example:**
```vb
Dim box As New MSearchBox()
box.PlaceholderText = "Search customers..."
box.Suggestions.Add(New MSearchSuggestion("Acme Corp"))
AddHandler box.Search, AddressOf Box_Search
AddHandler box.SuggestionSelected, AddressOf Box_SuggestionSelected
Me.Controls.Add(box)
```

### MSelectableLabel

A label whose text the user can select and copy, like text in a web page, unlike a normal Label which only lets you read it. Looks exactly like a flat label (no border, no caret shown, background matches its parent) but the text underneath is a real, read-only, selectable text box, so click-drag-select, double-click-to-select-a-word, Ctrl+A, Ctrl+C and the right-click "Copy" menu all work out of the box - nothing had to be reimplemented.

**Inherits:** `MControl`

**Key properties:**
- `Multiline As Boolean` / `WordWrap As Boolean`
- `TextAlign As HorizontalAlignment`
- `AutoSizeToText As Boolean`

**Key methods:**
- `SelectAllText()` — selects the whole text
- `CopyToClipboard()` — copies the current selection

**Example:**
```vb
Dim lbl As New MSelectableLabel()
lbl.Text = "Order #10492 - copy me"
lbl.AutoSizeToText = True
Me.Controls.Add(lbl)
```

### MSeparator

*MSeparator.vb — the file defines `MSeparatorBase` (`<ToolboxItem(False)>`, internal shared engine) plus two genuine toolbox controls, documented below.*

`MSeparatorBase` provides the shared drawing and properties of MHSeparator (horizontal) and MVSeparator (vertical). Nothing animates and nothing is cached or timed, so a separator costs only one paint when it changes. The line is drawn along the long side and centred in the short side. `MHSeparator` and `MVSeparator` are the concrete controls.

**Inherits:** `MControl`

**Key properties:**
- `Preset As MSeparatorPreset` — ready-made look (12 presets)
- `Style As MSeparatorStyle` — one of 14 line styles (Solid, Dotted, Etched, Wave, Ocean, Sunset, Double, ...)
- `Thickness As Integer` / `LineColor As Color` / `LineColor2 As Color` / `LineOpacity As Integer`
- `EndInset As Integer` / `RoundCaps As Boolean`
- `DashLength As Integer` / `DashGap As Integer`
- `TextAlign As MSeparatorAlign` / `TextGap As Integer` — optional text on the line
- `Image As Image` / `ImageSize As Integer` — optional image on the line
- `Ornament As MSeparatorOrnament` / `OrnamentSize As Integer` / `OrnamentColor As Color`
- `HoverColor As Color`

**Example:**
```vb
Dim sep As New MHSeparator()
sep.Style = MSeparatorStyle.Wave
sep.Dock = DockStyle.Top
Me.Controls.Add(sep)
```

### MSeparatorPlus

*MSeparatorPlus.vb — the file defines `MSeparatorPlusBase` (`<ToolboxItem(False)>`, internal shared engine) plus two genuine toolbox controls, documented below.*

`MSeparatorPlusBase` is a premium separator: 15 line styles (gradients with three colours, 3D tube, glass, pearls, chain, stitches, neon glow...), up to three parallel lines, shapes at both ends, a pill / outline / tag behind the text, a badge, a second text at the other end, an image or an ornament, shadow and glow, and a COLLAPSIBLE mode: click the separator to show or hide the control in CollapseTarget (with an animated chevron), like the header of an expandable section. `MHSeparatorPlus` and `MVSeparatorPlus` are the toolbox controls.

**Inherits:** `MControl`

**Key properties:**
- `Style As MSepPlusStyle` / `Preset As MSepPlusPreset`
- `Collapsible As Boolean` / `Expanded As Boolean` / `CollapseTarget As Control` — expandable-section mode
- `Lines As Integer` / `LineSpacing As Integer` — up to three parallel lines
- `StartCap As MSepCap` / `EndCap As MSepCap` / `CapSize As Integer`
- `ShowGlow As Boolean` / `GlowStrength As Integer` / `ShowShadow As Boolean`
- `TextAlign As MSeparatorAlign` / `SubText As String` — second text at the other end
- `Badge As String` / `BadgeColor As Color`
- `ShowChevron As Boolean` / `HoverGrow As Integer` / `RevealOnShow As Boolean`
- `Flow As Boolean` / `Pulse As Boolean` — continuous animated effects

**Key events:**
- `ExpandedChanged` — raised when the collapsible section is expanded or collapsed

**Example:**
```vb
Dim sep As New MHSeparatorPlus()
sep.Collapsible = True
sep.CollapseTarget = pnlDetails
sep.Badge = "3"
AddHandler sep.ExpandedChanged, AddressOf Sep_ExpandedChanged
Me.Controls.Add(sep)
```

### MShadowForm

Gives a form (usually a borderless one) a soft drop shadow, like a modern window. Drop it on the form: it sits in the component tray at the bottom like the other components, and the Form property is filled in automatically (or choose the form yourself). It works for any form, with or without a border.

**Inherits:** `Component`

**Key properties:**
- `Target As Form` — the form the shadow follows
- `Enabled As Boolean`
- `Preset As MShadowPreset` — Soft, Deep, Floating, Tight, Hard, Glow, Neon, Warm
- `ShadowSize As Integer` / `Spread As Integer`
- `OffsetX As Integer` / `OffsetY As Integer`
- `ShadowColor As Color` / `ShadowOpacity As Integer` / `InactiveOpacity As Integer`
- `CornerRadius As Integer` — must match the form's actual corner radius
- `HideWhenMaximized As Boolean` / `CutUnderForm As Boolean`

**Key methods:**
- `Rebuild()` — forces the shadow bitmap to be regenerated

**Example:**
```vb
Dim shadow As New MShadowForm()
shadow.Target = Me
shadow.Preset = MShadowPreset.Soft
shadow.CornerRadius = 12
```

### MShadowPanel

A container panel built around its shadow: eight shadow styles (drop, layered material elevation, coloured glow, hard offset, long, neumorphic light and dark, floating and inner), shadow on only the sides you choose, rounded corners, solid or gradient fill, border, accent stripe, a soft inner highlight and an optional hover lift.

**Inherits:** `Panel`

**Key properties:**
- `Preset As MShadowPanelPreset` — one of 12 ready-made looks
- `Style As MShadowPanelStyle` — the shadow style
- `ShadowSize As Integer` / `ShadowSpread As Integer` / `ShadowOffsetX As Integer` / `ShadowOffsetY As Integer`
- `ShadowColor As Color` / `ShadowOpacity As Integer` / `ShadowSides As MShadowSides`
- `CornerRadius As Integer`
- `FillColor As Color` / `FillColor2 As Color` / `GradientAngle As Integer`
- `BorderColor As Color` / `BorderWidth As Integer`
- `AccentSide As MShadowAccentSide` / `AccentColor As Color` / `AccentWidth As Integer`
- `InnerHighlight As Boolean`
- `HoverLift As Boolean` / `LiftOffset As Integer`

**Example:**
```vb
Dim card As New MShadowPanel()
card.Style = MShadowPanelStyle.Material
card.CornerRadius = 10
card.HoverLift = True
Me.Controls.Add(card)
```

### MShadowPanelPlus

An `MShadowPanel` with everything a card needs: a header (title, sub title, icon, badge, fill or gradient), a fold-away body (Collapsible), selection (ring, glow, check mark), glass gloss, patterns, a background image, a colour overlay, gradient/dashed/hover/turning borders, press sink, click ripple, a breathing shadow, and 13 complete themes.

**Inherits:** `MShadowPanel`

**Key properties:**
- `HeaderText As String` / `HeaderSubText As String` / `HeaderIcon As Image`
- `HeaderStyle As MShadowHeaderStyle` / `HeaderColor As Color` / `HeaderColor2 As Color`
- `Collapsible As Boolean` / `Collapsed As Boolean` / `CollapseMs As Integer`
- `SelectOnClick As Boolean` / `Selected As Boolean` / `SelectedColor As Color` / `ShowCheck As Boolean`
- `Glass As Boolean` / `GlassOpacity As Integer`
- `PatternStyle As MPanelPattern` / `PatternColor As Color`
- `BackImage As Image` / `ImageMode As MPanelImageMode`
- `Badge As String` / `BadgeColor As Color`
- `ClickRipple As Boolean` / `RippleColor As Color` / `PressEffect As Boolean`
- `ShadowPulse As Boolean` / `Theme As MShadowPanelTheme`
- ...and more.

**Key events:**
- `CollapsedChanged` — raised when the card is folded or unfolded
- `SelectedChanged` — raised when the card's selection state changes

**Example:**
```vb
Dim card As New MShadowPanelPlus()
card.HeaderText = "Invoice #4821"
card.Collapsible = True
card.SelectOnClick = True
AddHandler card.SelectedChanged, AddressOf Card_SelectedChanged
Me.Controls.Add(card)
```

### MShape

One control for many shapes: rectangle (rounded corners, each one on or off), oval, polygon (any number of sides, with "skip" for star polygons), line (any direction, dash style, start/end caps), triangle, diamond, star, heart, arrow, cross, ring, parallelogram and chevron.

**Inherits:** `MControl`

**Key properties:**
- `Shape As MShapeType`
- `FillColor As Color` / `FillColor2 As Color` / `GradientAngle As Integer`
- `BorderColor As Color` / `BorderStyle As DashStyle` / `BorderThickness As Integer`
- `Flip As MShapeFlip` / `Rotate As Integer` / `Zoom As Integer`
- `RoundedRadius As Integer` / `RoundedEdges As MShapeCorners` — Rectangle only
- `PolygonSides As Integer` / `PolygonSkip As Integer` — Polygon (and Star) only
- `StarDepth As Integer` — Star only
- `LineOrientation As MLineOrientation` / `LineStyle As DashStyle` / `LineThickness As Integer` / `LineStartCap As MShapeCap` / `LineEndCap As MShapeCap` — Line only
- `UseTransparentBackground As Boolean`

**Example:**
```vb
Dim star As New MShape()
star.Shape = MShapeType.Star
star.FillColor = Color.Gold
star.BorderColor = Color.DarkGoldenrod
star.Size = New Size(64, 64)
Me.Controls.Add(star)
```

### MShapesTool

A component (it sits under the form, like a Timer). Pick a Target - a form, a panel, a button, a picture, any control - and a Shape, and the target is cut to that shape: rounded rectangle (each corner on or off), oval, polygon (sides and skip), triangle, diamond, star, heart, arrow, cross, ring, parallelogram or chevron, with Zoom, Rotate and Flip. Optionally it draws an outline (colour, thickness, dash) and a fill or gradient behind the target's children.

**Inherits:** `Component`

**Key properties:**
- `Target As Control` — the control to be cut to shape
- `Enabled As Boolean`
- `Shape As MShapeType`
- `Zoom As Integer` / `Rotate As Integer` / `Flip As MShapeFlip`
- `RoundedRadius As Integer` / `RoundedEdges As MShapeCorners`
- `PolygonSides As Integer` / `PolygonSkip As Integer` / `StarDepth As Integer`
- `BorderThickness As Integer` / `BorderColor As Color` / `BorderStyle As DashStyle`
- `FillColor As Color` / `FillColor2 As Color` / `GradientAngle As Integer`

**Key methods:**
- `Apply()` — applies the cut region to `Target`
- `Release()` — removes the applied region, restoring the target's normal shape

**Example:**
```vb
Dim cutter As New MShapesTool()
cutter.Target = PictureBox1
cutter.Shape = MShapeType.Oval
cutter.BorderThickness = 2
cutter.BorderColor = Color.White
cutter.Apply()
```

### MSlideShow

Slide show: a list of pictures with animated transitions, optional auto play, dots, arrows, pause on hover and a slow Ken Burns zoom. Inherits MPictureBox, so shape, border, shadow, colour filters, hover effects, viewer mode, click animation and tooltip all work too. The slide show never disposes the pictures you add.

**Inherits:** `MPictureBox`

**Key properties:**
- `CurrentIndex As Integer` — index of the slide currently shown
- `ImageCount As Integer` — read-only, number of slides added
- `Transition As MSlideTransition` / `TransitionDuration As Integer`
- `AutoPlay As Boolean` / `Interval As Integer` / `LoopSlides As Boolean`
- `ShowDots As Boolean` / `ShowArrows As Boolean`
- `PauseOnHover As Boolean`
- `KenBurns As Boolean` — slow zoom/pan effect while a slide is shown

**Key methods:**
- `AddImage(img)` / `AddImages(ParamArray images)` / `ClearImages()`
- `NextSlide()` / `PreviousSlide()` / `Play()` / `Pause()`

**Key events:**
- `IndexChanged` — raised when the current slide changes

**Example:**
```vb
Dim show As New MSlideShow()
show.AddImages(img1, img2, img3)
show.AutoPlay = True
show.ShowDots = True
AddHandler show.IndexChanged, AddressOf Show_IndexChanged
Me.Controls.Add(show)
```

### MTabControl

A `TabControl` replacement with fully custom-painted tabs: multiple strip styles (underline, pill, rounded, card, segmented, minimal, block), closable/reorderable tabs, badges, and a hoverable/animated strip.

**Inherits:** `TabControl`

**Key properties:**
- `Style As MTabStyle` — tab shape/strip style (Underline, Pill, Rounded, Card, Segmented, Minimal, Block, …)
- `AccentColor As Color` — main accent used by the indicator/hover
- `TabColor` / `TabHoverColor` / `SelectedTabColor As Color` — tab background states
- `TabForeColor` / `SelectedForeColor As Color` — tab text colors
- `TabHeight As Integer` — height of the tab strip
- `TabPaddingX As Integer` / `TabGap As Integer` — tab padding/spacing
- `CornerRadius As Integer` — corner rounding for rounded/pill/card styles
- `IndicatorThickness As Integer` — thickness of the selection indicator
- `BoldSelected As Boolean` — bold the selected tab's text
- `AnimateTabs As Boolean` — animate hover/selection transitions
- `ShowCloseButton As Boolean` / `AutoRemoveOnClose As Boolean` — per-tab close button behavior
- `ShowAddButton As Boolean` — a "+" button to add new tabs
- `AllowReorder As Boolean` — drag to reorder tabs
- `Preset As MTabPreset` — ready-made color schemes (Modern, Material, Segmented, Pill, Folder, Card, Dark, Ocean, Sunset, Block)
- ...and more.

**Key events:**
- `TabClosing` — raised before a tab is closed (cancellable)
- `TabClosed` — raised after a tab has been removed
- `AddTabClicked` — raised when the add ("+") button is clicked
- `TabMoved` — raised after a drag-reorder

**Example:**
```vb
Dim tabs As New MTabControl()
tabs.Style = MTabStyle.Pill
tabs.Preset = MTabPreset.Ocean
tabs.ShowCloseButton = True
AddHandler tabs.TabClosing, Sub(sender, e)
    If MessageBox.Show("Close this tab?", "Confirm", MessageBoxButtons.YesNo) <> DialogResult.Yes Then
        e.Cancel = True
    End If
End Sub
```

### MTabControlPlus

The shared abstract base behind `MhTabControlPlus` (horizontal) and `MvTabControlPlus` (vertical) — it is not placed from the Toolbox directly (`MustInherit`, `<ToolboxItem(False)>`) but it supplies virtually all of the "Plus" feature set: a second accent/strip color for gradients, a large `Theme` enum, stretch/icon-only tabs, ripple-click feedback, mouse-wheel tab switching, tab renaming, per-tab pin/modified/progress state.

**Inherits:** `MTabControl`

**Key properties:**
- `Theme As MTabPlusTheme` — ready-made look (Modern, Material, Segmented, Pill, Folder, Card, Dark, Ocean, Sunset, Block, Aurora, Neon, Sunrise, Bubble, Stepper, Sidebar, SidebarDark, Compact)
- `AccentColor2` / `StripColor2 As Color` — second colors used for gradients
- `StretchTabs As Boolean` — tabs stretch to fill the available strip width
- `IconsOnly As Boolean` — show only tab icons, hiding text
- `TabWidth As Integer` / `TabLength As Integer` — fixed tab sizing
- `SideWidth As Integer` / `SideTextHorizontal As Boolean` — side-strip sizing/text orientation (used by the vertical subclass)
- `TabTextAlign As HorizontalAlignment` — text alignment inside a tab
- `IndicatorOnOuterEdge As Boolean` — move the selection indicator to the strip's outer edge
- `ShowSeparators As Boolean` — thin separators between tabs
- `ClickRipple As Boolean` / `RippleColor As Color` — material-style click ripple
- `WheelSwitch As Boolean` — switch tabs with the mouse wheel
- `AllowRename As Boolean` — double-click/F2 inline tab renaming
- `ProgressColor As Color` / `ProgressThickness As Integer` — per-tab progress indicator look
- ...and more.

**Key events:**
- `TabRenamed` — raised after a tab is renamed by the user
- `TabContextRequested` — raised on a right-click/context request on a tab

**Example:**
```vb
' MTabControlPlus itself is abstract; use MhTabControlPlus or MvTabControlPlus instead:
Dim tabs As New MhTabControlPlus()
tabs.Theme = MTabPlusTheme.Aurora
tabs.AllowRename = True
tabs.SetModified(0, True)
```

### MTaskBarProgress

A non-visual component that drives the Windows taskbar's "jump" progress indicator for a form (the green/yellow/red bar and overlay icon behind an app's taskbar button), via `ITaskbarList3`.

**Inherits:** `Component`

**Key properties:**
- `TargetForm As Form` — the form whose taskbar button is updated
- `Enabled As Boolean` — turns the taskbar indicator on/off
- `Minimum As Integer` / `Maximum As Integer` / `Value As Integer` — progress range and current value
- `State As MTaskBarState` — NoProgress, Indeterminate, Normal, Error, Paused
- `Step As Integer` — amount used by `PerformStep`
- `HideWhenComplete As Boolean` / `FlashWhenComplete As Boolean` — behavior once Value reaches Maximum
- `OverlayIcon As Icon` / `OverlayDescription As String` — small badge icon on the taskbar button
- `ThumbnailTooltip As String` — tooltip text for the taskbar thumbnail
- `Percent As Integer` (read-only) — current percentage
- `IsActive As Boolean` (read-only) — whether progress is currently shown

**Key events:**
- `ValueChanged` — raised when Value changes
- `StateChanged` — raised when State changes
- `Completed` — raised when progress reaches Maximum

**Example:**
```vb
Dim tb As New MTaskBarProgress()
tb.TargetForm = Me
tb.Maximum = 100
tb.State = MTaskBarState.Normal
tb.Value = 42
```

### MTextBox

A heavily restyled textbox replacement with outlined/filled/underline/soft looks, floating or top labels, helper/error text, left/right icons, a clear button, a password-reveal toggle, input masking and built-in validation (email, URL, number, regex, etc.).

**Inherits:** `MControl`

**Key properties:**
- `Style As MTextBoxStyle` — Outlined, Filled, Underline, Soft
- `State As MTextBoxState` — Normal, Success, Warning, Error
- `CornerRadius As Integer` / `BorderWidth As Integer` — shape
- `FillColor` / `HoverFillColor` / `FocusFillColor` / `DisabledFillColor As Color`
- `BorderColor` / `HoverBorderColor` / `FocusBorderColor As Color`
- `PlaceholderText As String` / `PlaceholderOnFocus As Boolean`
- `LabelText As String` / `LabelPosition As MLabelPosition` — None, Inside, Top
- `HelperText As String` / `ErrorText As String` / `ShowCounter As Boolean`
- `LeftIcon` / `RightIcon As MTextIcon`
- `ShowClearButton As Boolean` / `ShowPasswordToggle As Boolean`
- `Multiline As Boolean` / `MaxLength As Integer` / `UseSystemPasswordChar As Boolean`
- `InputMode As MTextInput` — Any, Digits, Letters, LettersAndDigits, Decimal, Hex
- `ValidationKind As MTextValidation` — None, Required, Email, Url, Number, Integer, Phone, Regex
- `Preset As MTextBoxPreset` — Custom, Light, Dark, Ocean, Rose, Mint, Neon, Slate
- ...and more.

**Key events:**
- `EnterPressed` — raised when Enter is pressed in the box
- `ClearClicked` — raised when the clear ("x") button is clicked
- `RightIconClick` — raised when the right icon is clicked
- `ValidationChanged` — raised when the validation state changes

**Example:**
```vb
Dim tb As New MTextBox()
tb.Style = MTextBoxStyle.Outlined
tb.LabelText = "Email"
tb.LabelPosition = MLabelPosition.Top
tb.LeftIcon = MTextIcon.Mail
tb.ValidationKind = MTextValidation.Email
AddHandler tb.ValidationChanged, Sub(sender, e) Debug.Print(tb.ShowValidState.ToString())
```

### MTextBoxPlus

A richer `MTextBox` with a bold "Plus" theme set, gradient/animated borders, drop shadows, an underline sweep animation, prefix/suffix text, a password strength meter, autocomplete, format masks and a shake-on-error effect.

**Inherits:** `MTextBox`

**Key properties:**
- `Theme As MTextBoxTheme` — Modern, Material, Soft, Dark, Neon, Ocean, Sunset, Aurora, Minimal, Cyber
- `BorderColor2 As Color` / `GradientAngle As Integer` — second border color/gradient direction
- `SpinBorder As Boolean` / `SpinSpeed As Integer` — rotating border effect
- `ShowShadow As Boolean` / `ShadowColor As Color` / `ShadowAlpha` / `ShadowBlur` / `ShadowOffsetY`
- `UnderlineSweep As Boolean` — animated underline on focus
- `PrefixText As String` / `SuffixText As String` / `AffixColor As Color`
- `CounterRing As Boolean` — circular character-count indicator
- `ShowStateIcon As Boolean` / `ShowCopyButton As Boolean` / `ShowStrengthMeter As Boolean`
- `ShakeOnError As Boolean` / `CapsLockWarning As Boolean`
- `FormatPattern As String` — input mask/format
- `FloatingLabel As Boolean` / `Busy As Boolean`
- `AutoCompleteMode As AutoCompleteMode` / `AutoCompleteItems As AutoCompleteStringCollection`
- ...and more.

**Example:**
```vb
Dim tb As New MTextBoxPlus()
tb.Theme = MTextBoxTheme.Neon
tb.ShowStrengthMeter = True
tb.ShakeOnError = True
tb.UseSystemPasswordChar = True
```

*MTextDecorator.vb — internal support file, not used directly by consumers.*

### MTileButton

A Windows Start-menu style "live tile" button, with a title, an optional subtitle, a count badge, alignment of the icon, and an optional checked/toggle state with its own border styling.

**Inherits:** `MButton`

**Key properties:**
- `TileSize As MTileSize` — Custom, Small (70x70), Medium (150x150), Wide (310x150), Large (310x310)
- `Subtitle As String` / `SubtitleColor As Color` / `SubtitleLines As Integer`
- `IconAlign As TileIconAlign` — Center, Left, Right
- `CountText As String` / `CountBackColor As Color` — small count badge
- `HoverBorderColor As Color`
- `CheckOnClick As Boolean` / `Checked As Boolean`
- `CheckedBorderColor As Color` / `CheckedBorderThickness As Integer`
- `ShowCheckMark As Boolean`

**Key events:**
- `CheckedChanged` — raised when Checked changes

**Example:**
```vb
Dim tile As New MTileButton()
tile.TileSize = MTileSize.Wide
tile.Text = "Mail"
tile.Subtitle = "3 new messages"
tile.CountText = "3"
tile.CheckOnClick = True
```

### MTimeline

A self-drawn vertical or horizontal timeline/activity feed control: a list of items, each with a title, description, time label and marker color, connected by a line, with optional staggered entrance animation.

**Inherits:** `MControl`

**Key properties:**
- `Items As MTimelineItemCollection` (read-only) — the timeline entries
- `Orientation As MTimelineOrientation` — Vertical, Horizontal
- `MarkerStyle As MTimelineMarkerStyle` — Dot, Ring, Diamond
- `MarkerColor As Color` / `MarkerSize As Integer`
- `LineColor As Color` / `LineWidth As Integer`
- `Spacing As Integer` — distance between items
- `AlternateSides As Boolean` — items alternate left/right (horizontal orientation)
- `TitleColor` / `DescriptionColor` / `TimeColor As Color`
- `Animate As Boolean` / `AnimationDuration As Integer` / `StaggerDelay As Integer`

**Example:**
```vb
Dim tl As New MTimeline()
tl.Items.Add("Order placed", "10:03 AM", "Your order has been received.")
tl.Items.Add("Shipped", "2:15 PM", "Package left the warehouse.")
tl.Orientation = MTimelineOrientation.Vertical
tl.Animate = True
```

### MTimer

A drop-in replacement for `System.Windows.Forms.Timer` that adds pause/resume, tick limits, elapsed/remaining tracking, and shared one-shot/repeating helpers.

**Inherits:** `Component`

**Key properties:**
- `Enabled As Boolean` / `Interval As Integer` / `IntervalSpan As TimeSpan`
- `Repeat As Boolean` / `TickLimit As Integer`
- `InitialDelay As Integer` / `Duration As Integer`
- `SkipMissedTicks As Boolean`
- `Tag As Object`
- `IsRunning` / `IsPaused As Boolean` (read-only)
- `TickCount As Integer` (read-only)
- `Elapsed` / `Remaining As TimeSpan` (read-only)
- `NextTickIn As TimeSpan` (read-only)

**Key events:**
- `Tick` — raised each interval
- `Started` / `Stopped` / `Paused` / `Resumed` — lifecycle events
- `Completed` — raised when TickLimit/Duration finishes

**Example:**
```vb
Dim t As New MTimer()
t.Interval = 1000
AddHandler t.Tick, Sub(sender, e) Debug.Print("tick " & e.TickCount)
t.Start()

' or a one-off shared helper:
MTimer.After(500, Sub() MessageBox.Show("Half a second passed"))
```

### MTimerDisplay

A self-drawn countdown/stopwatch widget that can show its progress as a ring, a bar, or plain text, with lap recording, overtime counting and keyboard shortcuts (Space/R/L).

**Inherits:** `Control`

**Key properties:**
- `Mode As MTimerMode` — Countdown, Stopwatch
- `Duration As TimeSpan` / `AutoRestart As Boolean` / `AutoStart As Boolean`
- `WarningSeconds As Integer` / `WarningColor As Color`
- `TimerStyle As MTimerStyle` — Ring, Bar, Text
- `AccentColor` / `AccentColor2` / `TrackColor As Color`
- `RingThickness As Integer` / `CornerRadius As Integer`
- `Caption As String` / `ShowButtons As Boolean`
- `ShowMilliseconds As Boolean` / `AlwaysShowHours As Boolean`
- `ShowLaps As Boolean`
- `State As MTimerState` (read-only) — Stopped, Running, Paused, Finished
- `Elapsed` / `Remaining As TimeSpan` (read-only) / `Progress As Double` (read-only)
- `Laps As IList(Of TimeSpan)` (read-only)
- ...and more.

**Key events:**
- `Started` / `Paused` / `Resumed` / `TimerReset` / `Finished`
- `WarningReached` / `Tick` / `LapAdded` / `StateChanged`

**Example:**
```vb
Dim timer As New MTimerDisplay()
timer.Mode = MTimerMode.Countdown
timer.Duration = TimeSpan.FromMinutes(5)
timer.TimerStyle = MTimerStyle.Ring
AddHandler timer.Finished, Sub(sender, e) MessageBox.Show("Time's up!")
timer.Start()
```

### MToggleSwitch

An animated on/off switch control with several visual styles (classic, iOS, Material, ring, square, outline, neon), optional text/icon labels and drag-to-toggle support.

**Inherits:** `MControl`

**Key properties:**
- `Checked As Boolean`
- `Style As MSwitchStyle` — Classic, iOS, Material, Ring, Square, Outline, Neon
- `Preset As MSwitchPreset` — Custom, Green, Blue, Purple, Pink, Orange, Red, Gold, Dark, Neon
- `TrackColorOff` / `TrackColorOn As Color`
- `ThumbColorOff` / `ThumbColorOn As Color`
- `BorderColor As Color` / `BorderThickness As Integer`
- `ShowGlow As Boolean` / `GlowColor As Color` / `GlowSize As Integer`
- `ShowText As Boolean` / `TextOn As String` / `TextOff As String`
- `ShowIcon As Boolean`
- `AllowDrag As Boolean` / `Locked As Boolean`
- `AnimationDuration As Integer`
- `LabelPosition As MSwitchLabelPosition` — After, Before
- ...and more.

**Key events:**
- `CheckedChanged` — raised when Checked changes

**Example:**
```vb
Dim sw As New MToggleSwitch()
sw.Style = MSwitchStyle.iOS
sw.Preset = MSwitchPreset.Blue
sw.ShowText = True
AddHandler sw.CheckedChanged, Sub(sender, e) Debug.Print(sw.Checked.ToString())
```

### MToolTip

A fully custom tooltip component that extends every control on the form with `Tip`, `TipTitle`, `TipIcon`, `TipShortcut`, `TipFooter` and `TipImage` properties (via `IExtenderProvider`), drawn in a per-pixel-alpha layered window with themes, placement rules, animation and multiple triggers.

**Inherits:** `Component`

**Key properties:**
- `Active As Boolean`
- `Theme As MTipTheme` — Custom, Dark, Light, Blue, Green, Amber, Red, Purple, Glass, Neon, Sunset, Ocean
- `Trigger As MTipTrigger` — Hover, Click, Focus
- `Placement As MTipPlacement` — Auto, Top, Bottom, Left, Right, Mouse
- `FollowMouse As Boolean` / `InitialDelay As Integer` / `AutoPopDelay As Integer`
- `Animation As MTipAnimation` — None, Fade, Slide, Zoom
- `UseMarkup As Boolean` — simple inline markup in tip text
- `BackColor` / `ForeColor` / `TitleColor` / `BorderColor As Color`
- `Radius As Integer` / `MaxWidth As Integer`
- `ShowArrow As Boolean` / `ShowShadow As Boolean` / `ShowAccent As Boolean` / `ShowProgress As Boolean`
- `IsShowing As Boolean` (read-only)
- ...and more.

**Key events:**
- `Popup` — raised just before a tip is shown (cancellable)
- `Shown` / `Hidden` — raised after the tip appears/disappears

**Example:**
```vb
Dim tip As New MToolTip()
tip.Theme = MTipTheme.Dark
tip.Placement = MTipPlacement.Top
tip.SetTip(myButton, "Click to save your changes")
tip.SetTipTitle(myButton, "Save")
tip.SetTipIcon(myButton, MTipIcon.Info)
```

*MToolTipStyle.vb — internal support file, not used directly by consumers.*

*MToolboxItem.vb — internal support file, not used directly by consumers.*

### MTrackBar

A fully custom-drawn slider/track-bar replacement with many thumb/track styles, tick marks, labels, a value bubble, dual-value range mode and smooth/snap movement.

**Inherits:** `MControl`

**Key properties:**
- `Minimum As Integer` / `Maximum As Integer` / `Value As Integer` / `Value2 As Integer` (range mode)
- `Orientation As Orientation`
- `Preset As MTrackPreset` — Custom, Indigo, Ocean, Emerald, Rose, Sunset, Candy, Mono, Dark, Neon
- `Style As MTrackStyle` — Classic, Material, Pill, Flat, Segmented, Dots, Neon, Minimal, iOS
- `ThumbShape As MThumbShape` — Auto, Circle, Square, Rounded, Diamond, Pill, Bar, None
- `ThumbSize As Integer` / `ThumbColor As Color`
- `TrackHeight As Integer` / `TrackColor As Color` / `TrackRounded As Boolean`
- `FillColor` / `FillColor2 As Color` / `FillMode As MTrackFill` — FromStart, FromCenter, FromEnd
- `TickPlacement As MTickPlacement` / `TickFrequency As Integer`
- `ShowLabels As Boolean` / `LabelFormat As String`
- `ValueBubble As MValueBubble` — None, OnDrag, OnHover, Always
- `ClickToJump As Boolean` / `MouseWheelEnabled As Boolean` / `SnapToTicks As Boolean`
- `RangeMode As Boolean` — use Value/Value2 as a two-handle range
- `Fraction As Double` (read-only)
- ...and more.

**Key events:**
- `ValueChanged` — raised when Value (or Value2) changes
- `Scroll` — raised while the thumb is being dragged
- `DragStarted` / `DragCompleted`

**Example:**
```vb
Dim slider As New MTrackBar()
slider.Preset = MTrackPreset.Ocean
slider.Style = MTrackStyle.Pill
slider.Minimum = 0
slider.Maximum = 100
slider.ValueBubble = MValueBubble.OnDrag
AddHandler slider.ValueChanged, Sub(sender, e) Debug.Print(slider.Value.ToString())
```

### MTransition

A non-visual component that animates any control's show/hide transition (slide, scale, rotate, fade, blinds, mosaic, particles, iris, wipe, leaf, and combinations), driven by the shared animation engine.

**Inherits:** `Component`

**Key properties:**
- `AnimationType As MTransitionType` — Custom, Rotate, HorizSlide, VertSlide, Scale, ScaleAndRotate, HorizSlideAndRotate, ScaleAndHorizSlide, ScaleAndVertSlide, Transparent, Leaf, Mosaic, Particles, VertBlind, HorizBlind, Iris, Wipe
- `DefaultAnimation As MTransitionAnimation` (read-only) — an expandable object holding the animation coefficients (slide/scale/rotate amounts, blind/mosaic counts, timing, etc.)
- `Interval As Integer` / `TimeStep As Integer` / `MaxAnimationTime As Integer`
- `Enabled As Boolean` / `EasingKind As MEasing`
- `Cursor As Cursor` — cursor shown while an animation runs
- `IsCompleted As Boolean` (read-only)

**Methods:**
- `Show(control, parallel, animation, animationType)` / `Hide(...)` — animate a control in/out
- `ShowSync(...)` / `HideSync(...)` — blocking variants
- `Swap(hideControl, showControl, ...)` — cross-fade/transition between two controls
- `WaitAllAnimations()` / `StopAll()` / `Stop(control)`

**Key events:**
- `AnimationStarted` / `AnimationCompleted` / `AllAnimationsCompleted`

**Example:**
```vb
Dim trans As New MTransition()
trans.AnimationType = MTransitionType.ScaleAndRotate
trans.Hide(panel1, False)
trans.Show(panel2, False)
```

### MUserProfile

A self-drawn profile card: a gradient/patterned header, a circular/rounded/square avatar, name/subtitle/bio text, an optional circular progress ring, up to three stats, and up to two action buttons.

**Inherits:** `MControl`

**Key properties:**
- `Preset As MProfilePreset` — Custom, Dark, Light, Ocean, Sunset, Aurora, Rose, Midnight, Forest
- `Subtitle As String` / `Bio As String` / `BioLines As Integer`
- `ProfileAlign As MProfileAlign` — Center, Start, End
- `CornerRadius As Integer` / `BorderThickness As Integer`
- `ShowShadow As Boolean` / `ShadowSize As Integer`
- `HeaderHeight As Integer` / `HeaderStyle As MProfileHeaderStyle` — Flat, Curve, Wave, Diagonal
- `AvatarSize As Integer` / `AvatarShape As MProfileAvatarShape` — Circle, Rounded, Square
- `ShowInitials As Boolean` / `Avatar As Image`
- `ShowStatus As Boolean` / `Status As MProfileStatus` — Online, Away, Busy, Offline
- `ShowVerified As Boolean`
- `ShowProgress As Boolean` / `Maximum As Integer` / `Value As Integer` / `AnimateProgress As Boolean`
- `ShowStats As Boolean` / `Stat1Value`/`Stat1Label` (and Stat2/Stat3)
- `ShowButtons As Boolean` / `Button1Text As String` / `Button2Text As String`
- ...and more.

**Key events:**
- `AvatarClick` — raised when the avatar is clicked
- `Button1Click` / `Button2Click` — raised when the action buttons are clicked

**Example:**
```vb
Dim profile As New MUserProfile()
profile.Preset = MProfilePreset.Ocean
profile.Text = "Jane Doe"
profile.Subtitle = "Product Designer"
profile.Status = MProfileStatus.Online
profile.ShowButtons = True
profile.Button1Text = "Follow"
AddHandler profile.Button1Click, Sub(sender, e) Debug.Print("Followed!")
```

### MUserProfilePlus

The largest and most feature-rich profile card in the library — the same idea as `MUserProfile` but adding avatar rings/glow/badges, a star rating, a level/XP bar, info lines (location/email/website), tags, skill bars, a social-icon row, togglable follow buttons, and presentation effects (spotlight, animated border, intro animations, typewriter bio, gradient name).

**Inherits:** `MControl`

**Key properties:**
- `Preset As MPlusPreset` — Custom, Dark, Light, Ocean, Sunset, Aurora, Rose, Midnight, Forest, Neon, Gold, Lavender, Mint, Coral, Steel
- `Subtitle As String` / `Bio As String` / `Avatar As Image`
- `AvatarShape As MPlusAvatarShape` — Circle, Rounded, Square, Hexagon
- `AvatarRing As MPlusRing` — None, Solid, Gradient, Story, Dashed, Pulse
- `AvatarGlow As Boolean` / `ShowAvatarBadge As Boolean`
- `ShowProgress As Boolean` / `Value As Integer`
- `ShowRating As Boolean` / `Rating As Single` / `RatingEditable As Boolean`
- `ShowLevel As Boolean` / `Level As Integer` / `XpValue As Integer` / `XpMax As Integer`
- `ShowInfo As Boolean` / `InfoLocation` / `InfoEmail` / `InfoWebsite As String`
- `ShowTags As Boolean` / `Tags As String` / `TagStyle As MPlusTagStyle`
- `ShowSkills As Boolean` / `Skill1Name`/`Skill1Value` (and Skill2/Skill3)
- `ShowStats As Boolean` / `Stat1Value`/`Stat1Label` (and Stat2/Stat3)
- `ShowSocial As Boolean` / `SocialCount As Integer` / `Social1Icon`..`Social4Icon As MPlusIcon`
- `ShowButtons As Boolean` / `FollowToggle As Boolean` / `Button1Checked As Boolean`
- `ShowSpotlight As Boolean` / `AnimatedBorder As Boolean` / `IntroStyle As MPlusIntro` / `TypewriterBio As Boolean` / `NameGradient As Boolean`
- ...and more.

**Key events:**
- `AvatarClick`, `Button1Click`, `Button2Click`
- `SocialClick` — raised when one of the social icons is clicked (passes which icon)
- `LikedChanged` — raised when the `Liked` state changes
- `Button1CheckedChanged` — raised when the toggled follow button's checked state changes
- `RatingChanged` — raised when the user edits the star rating (needs `RatingEditable`)

**Methods:**
- `PlayIntro()` — replays the card's intro animation

**Example:**
```vb
Dim card As New MUserProfilePlus()
card.Preset = MPlusPreset.Neon
card.AvatarRing = MPlusRing.Gradient
card.ShowRating = True
card.RatingEditable = True
card.ShowSocial = True
AddHandler card.RatingChanged, Sub(sender, e) Debug.Print(card.Rating.ToString())
card.PlayIntro()
```

### MVerticalProgressBar

A tiny convenience subclass that is `MProgressBar` turned sideways: its constructor simply sets `Orientation = MProgressOrientation.Vertical` and a default `TextFormat` of `"{0}%"`, and its default size is 28x200. Every other property, effect and event is inherited unchanged from `MProgressBar` (`ReverseDirection = True` fills it from the top down instead of bottom-up).

**Inherits:** `MProgressBar`

**Example:**
```vb
Dim bar As New MVerticalProgressBar()
bar.Value = 60
bar.ReverseDirection = False ' fills bottom-to-top
```

### MWebBrowser

A drop-in replacement for `System.Windows.Forms.WebBrowser` that renders with the modern Edge/WebView2 engine when available, automatically falling back to the legacy MSHTML engine, with a built-in progress bar, placeholder text, and script/zoom/devtools control.

**Inherits:** `Control`

**Key properties:**
- `Url As Uri` / `HomeUrl As String` / `SearchUrl As String` / `SmartAddress As String`
- `Engine As MWebEngine` — Auto, Edge, Legacy / `ActiveEngine As MWebEngine` (read-only)
- `ScriptEnabled As Boolean` / `ScriptErrorsSuppressed As Boolean`
- `ZoomFactor As Double`
- `ShowProgressBar As Boolean` / `ProgressColor As Color` / `ProgressHeight As Integer`
- `PlaceholderText As String` / `ShowStartupSpinner As Boolean` / `ShowEngineBadge As Boolean`
- `DevToolsEnabled As Boolean`
- `IsEngineReady As Boolean` (read-only) / `EngineName As String` (read-only)
- `DocumentTitle As String` (read-only) / `ReadyState As WebBrowserReadyState` (read-only)
- `CanGoBack` / `CanGoForward As Boolean` (read-only)
- `DocumentText As String`
- Shared: `MWebBrowser.IsEdgeAvailable As Boolean` / `MWebBrowser.Diagnose() As String`

**Methods:**
- `Navigate(url)` (overloads), `GoBack()`, `GoForward()`, `GoHome()`, `GoSearch([query])`
- `Refresh()`, `Stop()`, `Print()`, `OpenDevTools()`
- `InvokeScript(scriptName, args)`, `EvaluateScript(script)`, `EvaluateScriptAsync(script, callback)`
- `GetHtml()`, `PostMessage(text)`

**Key events:**
- `Navigating` / `Navigated` / `DocumentCompleted`
- `DocumentTitleChanged` / `StatusTextChanged`
- `CanGoBackChanged` / `CanGoForwardChanged` / `ProgressChanged`
- `NewWindow` / `NewWindowRequested` / `MessageReceived`
- `EdgeRuntimeMissing` / `EngineReady` / `EngineFailed`

**Example:**
```vb
Dim browser As New MWebBrowser()
browser.Dock = DockStyle.Fill
browser.Engine = MWebEngine.Auto
browser.HomeUrl = "https://example.com"
AddHandler browser.DocumentTitleChanged, Sub(sender, e) Me.Text = browser.DocumentTitle
browser.GoHome()
```

### MWorldMap

A stylised world map control that plots colour-coded pins (clients, servers, orders - anything the host app tracks by location), with grouping, filters, a stats row, a legend, hover tooltips, animated connection routes, and flat/globe/polar projections with an optional space backdrop.

**Inherits:** `Control`

**Key properties:**
- `Pins As MWorldMapPinCollection` (read-only) — the pins on the map (each `MWorldMapPin` has `Name`, `Detail`, `CountryCode`, `NX`/`NY`, `State`, `Weight`)
- `Preset As MWorldMapPreset` — Custom, Light, Dark, Ocean, Mint, Violet, Sunset
- `PinStyle As MWorldMapPinStyle` — Ring, Teardrop, Diamond, Beacon, Pulse
- `LandStyle As MWorldMapLandStyle` — Dots, Halftone, Hex, Mosaic, Mesh, Outline
- `Projection As MWorldMapProjection` — Flat, Globe, Polar
- `GroupByCountry As Boolean` — merge pins sharing a country code
- `Pulse As Boolean` — pulsing glow animation around pins
- `ShowConnections As Boolean` — animated routes from an origin point to every pin
- `AutoRotateGlobe As Boolean` / `GlobeRotation As Single`
- `SpaceBackdrop As Boolean` / `SpaceBackdropStyle As MWorldMapSpaceStyle` — Stars, Planets, Ships, Epic
- `ZoomOnPinClick As Boolean` / `ZoomedCountryCode As String` (read-only)
- `Title As String` / `ShowTitle As Boolean` / `ShowStats As Boolean` / `ShowLegend As Boolean`
- `ShowNormal` / `ShowWarning` / `ShowCritical As Boolean` — per-state filters
- `CountryColors As Dictionary(Of String, Color)` (read-only) — per-country highlight fills
- ...and more.

**Methods:**
- `GetVisiblePins()` — filtered/grouped pin list currently shown
- `GetCounts()` — totals across all pins, ignoring filters
- `SetCountryColor(countryCode, color)` / `ClearCountryColor(countryCode)` / `ClearCountryColors()`
- `ZoomToCountry(countryCode)` / `ZoomOut()`
- `ShowHelp()` / `HideHelp()`
- Shared: `MWorldMap.GetCountryPosition(countryCode)`

**Key events:**
- `PinClick` — raised when a pin is clicked

**Example:**
```vb
Dim map As New MWorldMap()
map.Preset = MWorldMapPreset.Dark
map.Pins.Add("USA", "us", MWorldMapPinState.Normal, 120)
map.Pins.Add("Germany", "de", MWorldMapPinState.Warning, 40)
AddHandler map.PinClick, Sub(sender, e) Debug.Print(e.Pin.Name)
```

### MhTabControlPlus

The horizontal concrete subclass of `MTabControlPlus` — the tab strip always sits on the top or bottom edge (`TabPosition`). Side-strip-only members (`SideTextHorizontal`, `SideWidth`, `TabLength`) are silently ignored. Everything else is inherited from `MTabControlPlus`.

**Inherits:** `MTabControlPlus`

**Key properties:**
- `TabPosition As MTabEdgeH` — Top, Bottom (shadows the base `Alignment`)

**Example:**
```vb
Dim tabs As New MhTabControlPlus()
tabs.TabPosition = MTabEdgeH.Bottom
tabs.Theme = MTabPlusTheme.Modern
```

### MvTabControlPlus

The vertical concrete subclass of `MTabControlPlus` — a side-menu style tab strip that always sits on the left or right edge (`TabPosition`, left by default), with horizontal text by default. The top/bottom-only member `TabWidth` is silently ignored.

**Inherits:** `MTabControlPlus`

**Key properties:**
- `TabPosition As MTabEdgeV` — Left, Right (shadows the base `Alignment`)

**Example:**
```vb
Dim sideMenu As New MvTabControlPlus()
sideMenu.TabPosition = MTabEdgeV.Left
sideMenu.SideWidth = 180
sideMenu.Theme = MTabPlusTheme.Sidebar
```

## Support

Questions, bug reports, or license/activation requests — reach out through any of these:

- GitHub: [github.com/noradlb](https://github.com/noradlb) — [MonsterMcGuiDll repository](https://github.com/noradlb/MonsterMcGuiDll)
- Telegram (direct): [t.me/MONSTERMC](https://t.me/MONSTERMC)
- Telegram (channel): [t.me/MONSTERMCSY2](https://t.me/MONSTERMCSY2)
- Blog: [magholarabeee.blogspot.com](https://magholarabeee.blogspot.com/)

## License

monstermcGui is **commercial, closed-source software**. See [`LICENSE.txt`](LICENSE.txt) for the full terms. The source in this repository is provided for reference/build purposes under your license agreement — redistribution, resale, or reverse engineering of the compiled library without written permission is not permitted.

Copyright © MONSTERMC. All rights reserved.
