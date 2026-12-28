<p align="center">
  <img src="docs/images/icon.png" width="112" height="112" alt="Clicket icon: a green cricket mid-chirp" />
</p>

<h1 align="center">Clicket</h1>

<p align="center">
  <strong>Do it once. Replay it with a single key.</strong><br />
  Clicket records your keyboard and mouse and repeats everything exactly as you did it.
</p>

<p align="center">
  <a href="https://github.com/luingry/Clicket/releases/latest"><img src="https://img.shields.io/github/v/release/luingry/Clicket?style=flat-square&label=release&color=8FD14F" alt="Latest release" /></a>
  <img src="https://img.shields.io/badge/SwissTechKnife-module-E8743C?style=flat-square" alt="Also a SwissTechKnife module" />
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?style=flat-square&logo=windows&logoColor=white" alt="Windows 10 | 11" />
  <img src="https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=flat-square" alt=".NET Framework 4.8" />
  <img src="https://img.shields.io/badge/languages-English%20%7C%20Portugu%C3%AAs-555?style=flat-square" alt="English | Português" />
  <img src="https://img.shields.io/badge/license-MIT-555?style=flat-square" alt="MIT license" />
</p>

<p align="center">
  <a href="https://github.com/luingry/Clicket/releases/latest"><b>⬇ Download for Windows</b></a>
  &nbsp;·&nbsp;
  <a href="#how-it-works">How it works</a>
  &nbsp;·&nbsp;
  <a href="#swisstechknife-module">SwissTechKnife module</a>
  &nbsp;·&nbsp;
  <a href="#for-developers">For developers</a>
  &nbsp;·&nbsp;
  <a href="README.pt-BR.md">Leia em português</a>
</p>

<p align="center">
  <img src="docs/images/editor.png" width="820" alt="The Clicket window: the macro list on the left, the selected macro's hotkey and its steps in the middle, and the Insert tiles with the step editor on the right" />
</p>

## Why

The same ten clicks, every day. The same form, the same menu, the same command in the same game. Automating it usually means learning a scripting language first.

With Clicket you just do it once while it watches. Then a key does it for you.

- **Records you, organically.** Keys, clicks, the wheel and the mouse path itself, sample by sample, with the real timing between them.
- **Replays exactly.** Every recorded point lands on its original clock (99% within 0.2 ms in tests), so drags, drawings and game moves come out the same every time.
- **Builds macros step by step.** Insert keyboard, mouse, text, delay, loop, image, command and open steps, then edit any of them on the right. Nothing to code.
- **Waits for what is on screen.** An Image block looks for a picture you captured, clicks it if you want, and only then runs the steps inside it.
- **Or brings your own script.** A Script step runs PowerShell, and its parameters show up as a ready-made settings form.
- **Runs from any hotkey.** Any key combination or a mouse side button: play once, repeat N times, repeat while held, or toggle on and off.
- **Stays out of the way.** A tiny tray app that does nothing until you press a hotkey. One key (Ctrl + Alt + End by default) stops every macro instantly and releases anything still held down.
- **Macro pad.** A small floating panel of your favourite macros that never steals focus, so a click plays straight into the window you are working in.
- **Speaks your language.** English or Brazilian Portuguese, following SwissTechKnife automatically when it is installed.

> The name is *click* + *cricket*: a cricket never stops clicking. Neither will your macros.

<p align="center">
  <img src="docs/images/recorded-movement.png" width="640" alt="A recorded mouse movement step: 450 points over 900 ms, with the option to start from the current pointer" />
</p>

## Getting started

1. Download `Clicket-Setup-x.y.z.exe` from the [releases page](https://github.com/luingry/Clicket/releases/latest).
2. Open it. Installation takes a few seconds and needs no administrator password.
3. Press **Record**, do something, press **Stop**, then **Play**.

The installer has no digital signature yet, so Windows may show a SmartScreen warning: choose **More info**, then **Run anyway**.

## How it works

| You want to… | Do this |
|---|---|
| Record a macro | Press **Record**, do the actions, then press **Stop**. To record from anywhere, pick a recording hotkey in Settings (none by default, so nothing clashes with your other apps) |
| Click as fast as possible | Clicks and key presses are instant by default, like AutoHotkey; set **Hold time** on the step if a game needs to see the press held |
| Delete a macro | Point at it in the list and click the trash twice |
| Build one by hand | Press **New**, then click the tiles under **Insert**: each step goes after the selected one |
| Give it a hotkey | Click the **Hotkey** field and press the keys (a mouse side button works too) |
| Test it | Press **Play**: it starts after 3 seconds, so you can switch to the target window |
| Repeat part of it | Select the steps and press the loop button above the list |
| See what a macro did | Press the clock button next to **Play**: a small window shows the last 60 seconds of its execution, step by step, live |
| Stop everything | **Ctrl + Alt + End**, from anywhere |
| Move or edit steps | **Alt + ↑ / ↓** moves, **Ctrl + D** duplicates, **Del** deletes, **Ctrl + Z** undoes, **Ctrl + C / V** copies steps between macros |
| Share a macro | **⋯ → Export** saves a `.clicket` file; **Import** on the left reads one, turned off and without a hotkey; if it runs programs, you see what it runs first |

### Step types

| Step | What it does |
|---|---|
| Keyboard | Press, hold or release a key, including combinations such as Ctrl + S |
| Mouse | Click, double-click, hold, release, move to a point (pick it on screen), move by an offset, or scroll |
| Movement | A recorded mouse path, replayed point by point; optionally from wherever the pointer is |
| Text | Types any text, in any language, emoji included |
| Delay | Waits a set time, or a random time within a range |
| Loop | Repeats the steps inside it a number of times, or until stopped, with a pause between rounds (1 ms at minimum) |
| Image | Looks for a picture on every monitor, or only in the area you select, again after each check interval, until it shows up (or gives up after a time limit). When the match is above the threshold it clicks the picture (optional) and runs the steps inside the block. Capture the picture with **From screen** or **Paste** (whatever Ctrl + C copied), limit the search to a part of the screen with **Select area**, tune the threshold with **Test now** |
| Command | Runs a command line in Command Prompt or PowerShell, optionally hidden and waiting for it |
| Open | Opens a file, folder, program or web address |
| Script | Runs your own PowerShell script; whatever its `param()` block declares becomes fields in the editor (text, numbers, on/off, lists), so you adjust it without touching the code |

<p align="center">
  <img src="docs/images/image-step.png" width="820" alt="An image step: a captured button picture, the area of the screen to look in, the match threshold, the Click on the image checkbox, the check interval and the time limit, inside a loop that repeats until stopped" />
</p>

<p align="center">
  <img src="docs/images/run-log.png" width="560" alt="The run log window: each event with its time to the millisecond, the step number and what happened, including image searches with their match score" />
</p>

### Scripts with a setup panel

Declare parameters the usual PowerShell way and Clicket draws the form for you, the way an AutoHotkey script builds its GUI:

```powershell
# Rename screenshots in order
param(
    [Parameter(HelpMessage = "Name prefix")] [string] $Prefix = "shot",
    [Parameter(HelpMessage = "Order by")] [ValidateSet('Date', 'Name')] [string] $Order = 'Date',
    [Parameter(HelpMessage = "First number")] [int] $Start = 1,
    [Parameter(HelpMessage = "Only show what would change")] [switch] $DryRun
)
```

`HelpMessage` is the field's label, `[int]`/`[double]` give number fields, `[switch]`/`[bool]` a switch and `ValidateSet` a list. Fields left empty use the script's own default.

<p align="center">
  <img src="docs/images/script.png" width="820" alt="A script step: the PowerShell code on the right with fields generated from its param block: folder, name prefix, order by, first number and a dry-run switch" />
</p>

## SwissTechKnife module

Clicket is also a module of [SwissTechKnife](https://github.com/luingry/SwissTechKnife), the app that brings small Windows tools together. Open SwissTechKnife → **Modules** → **Clicket** → **Install**. It runs inside SwissTechKnife, which then starts it with Windows and shows its icon in the notification area.

## Where your data lives

Macros and settings stay in `%APPDATA%\Clicket`, or in the module's data folder inside SwissTechKnife. Nothing you record leaves your computer.

- Clicket watches the keyboard and mouse only to catch its hotkeys and, while you record, to capture what you do.
- Text you type during a recording is stored in that macro, so **do not record passwords**.
- Image steps look at the screen only while they run, in memory. Only the picture you captured is saved in the macro.

## Requirements

Windows 10 or 11. .NET Framework 4.8 is already part of Windows.

## For developers

```powershell
powershell -ExecutionPolicy Bypass -File scripts/build.ps1        # build, draw the icon, run the tests
src/Clicket/bin/Release/net48/Clicket.exe --snapshot snapshots    # render every screen to PNG
powershell -ExecutionPolicy Bypass -File scripts/pack-module.ps1  # SwissTechKnife module package
```

C#/WPF on .NET Framework 4.8 and no other dependency. Low-level hooks live on one dedicated thread that sleeps until input arrives; each macro plays on its own thread with a high-resolution waitable timer.

- [Project rules](AGENTS.md), [design system](docs/DESIGN_SYSTEM.md) and [SwissTechKnife module](docs/SWISSTECHKNIFE.md)
- [Version history](CHANGELOG.md)
- Known problems and their fixes: [ERRORS.md](ERRORS.md)

## License

[MIT](LICENSE) © luingry
