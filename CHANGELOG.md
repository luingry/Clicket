# Changelog

All notable changes to Clicket are recorded here, in the [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format, with [semantic versioning](https://semver.org/).

## [1.2.1]

### Changed

- Imported macros arrive turned off, without a hotkey and off the pad; turn them on and pick a hotkey as with any other. A macro with Command, Script or Open steps first shows its name and the full text of what it would run, and you choose to import it or cancel.
- Exporting a macro with recorded keys says that the file includes the keys typed while recording.
- Script steps and PowerShell commands always use the PowerShell that comes with Windows.

### Fixed

- The stop hotkey works while a macro holds or taps Ctrl, Alt, Shift or Win: it follows the keys you hold, not those the macro sends, and while a macro runs extra modifiers do not get in its way. It also works while a hotkey or key field is waiting for keys, and an unusable saved value goes back to Ctrl + Alt + End.
- Hotkeys come back after the PC is unlocked or wakes from sleep, if Windows had dropped them.
- When the macro library exists but cannot be opened (in use by another program, or access denied), Clicket says so and saves nothing over it, tries again when you open the window or change something, and keeps the macros made meanwhile. A change that could not be saved is saved with the next one or on exit, and exiting without changes no longer rewrites the file.
- Damaged, oversized or endlessly nested macro files and pictures are refused before they use much memory.
- Script values with typographic quotes (‘ ’ ‚ ‛) reach the script as typed.
- Temporary script files left by an interrupted run are removed at a later start.
- An error while starting or watching Clicket's process no longer reaches SwissTechKnife.

## [1.2.0]

### Added

- Image block: **Select area** limits the search to a part of the screen you drag around, so a look-alike elsewhere is ignored and each search is faster. The step shows the area it uses, **Test now** searches only there, and **Whole screen** goes back to every monitor. Existing macros keep looking on the whole screen.
- The editor warns when the picture is larger than the selected area, and the run log reports an area that is outside the current screens.

## [1.1.4]

### Fixed

- Recording captures from the first moment, without a click: mouse movement alone now records, and stopping from the bar's Stop button keeps the motion made since the last click or key (only the part resting on the bar is left out). Before, that motion was thrown away, so a recording without clicks came out empty.
- The step counter on the recording bar rises as soon as the mouse moves.

## [1.1.3]

### Fixed

- Recording starts right away: the editor now minimizes when you press Record, so the keys and clicks you make in the app underneath are captured without first clicking outside Clicket. Stopping brings the editor back as it was.

## [1.1.2]

### Added

- Image block: looks for a picture on every monitor and, once the match reaches the threshold you set, runs the steps inside it. Optionally clicks the picture first. A check interval sets how often it looks again, and an optional time limit skips the block when the picture never shows up.
- Capture the picture straight from the screen by dragging around it, paste the one copied with Ctrl + C, or open an image file; **Test now** shows how well it matches the screen right now.
- Run log: a small window, opened from the clock button next to Play, shows the last 60 seconds of a macro's execution live, with every step, image search and problem, to the millisecond.

### Changed

- The warning for a block without its end now covers image blocks as well as loops.

### Fixed

- The mouse wheel no longer scrolls Clicket's lists and panels far too much with smooth-scrolling tools (such as SmoothMice), high-resolution wheels or precision touchpads: each small wheel step now scrolls its share of a notch instead of a whole one.

## [1.0.3]

### Fixed

- Holding a hotkey no longer stops and restarts a "While held" macro on every key repeat (and no longer flips a "Toggle" macro on and off), which cut clicks per second roughly in half in 1.0.1 and 1.0.2.

## [1.0.2]

### Added

- Loops have a "Pause between rounds (ms)" setting, 1 ms at minimum, shown next to the loop in the step list.

## [1.0.1]

### Changed

- Key presses and clicks built in the editor are instant by default, like AutoHotkey: a Toggle click macro now reaches hundreds of clicks per second instead of about 65. A new "Hold time (ms)" field keeps a press down for games that need it.
- Recording starts with no hotkey, so Clicket never takes a combination another app already uses; pick one in Settings. The old Ctrl + Alt + R default is removed from existing settings.

### Added

- A trash button on each macro in the list when you point at it; click it twice to delete.
- Each run writes one line to the log with its rate and timing, to explain any slowdown.

## [1.0.0]

### Added

- Record keyboard, mouse buttons, the wheel and mouse movement, with real delays; movement keeps every sample and replays on its original clock.
- Build macros step by step: keyboard, mouse, text, delay, loop, command and open steps, edited in place.
- Script steps that run your own PowerShell; the parameters its param() block declares appear as fields in the editor.
- Global hotkeys (keys or mouse side buttons) that play once, repeat, repeat while held or toggle; one hotkey stops everything.
- Macro pad that plays macros without taking focus, plus undo, copy and paste of steps, and import/export of macros.
- English and Brazilian Portuguese, following SwissTechKnife automatically.
- SwissTechKnife module that runs Clicket in its own process.
