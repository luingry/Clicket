using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Clicket.Core;

namespace Clicket.Tests;

internal static class Program
{
    private static int _failures;

    private static int Main()
    {
        var folder = Path.Combine(Path.GetTempPath(), "clicket-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            AtomicWriteKeepsTheOldVersion(Path.Combine(folder, "nested", "file.txt"));
            ReadFallsBackToTheBackup(Path.Combine(folder, "fallback.txt"));
            SettingsRoundTrip(Path.Combine(folder, "settings.ini"));
            SettingsIgnoreJunk();
            FoldersAreNeverEmpty();
            PathCodecIsLossless();
            PathCodecRejectsDamage();
            RecorderCollapsesRepeatsAndDropsStrays();
            RecorderKeepsMotionAsOnePath();
            RecorderKeepsMotionAlone();
            RecorderWithoutMotionPositionsClicks();
            RecorderDelayModes();
            RecorderStopHotkeyAfterMotion();
            ProgramPairsLoops();
            EstimateCountsLoopsAndPaths();
            EstimateHandlesAnyDepth();
            LibraryRoundTripAndQuarantine(folder);
            LibraryInUseIsNotAnEmptyLibrary(Path.Combine(folder, "in-use"));
            LibraryHoldingNullIsCorrupt(Path.Combine(folder, "null"));
            LibraryMergesAfterALateRead();
            ImportGetsAFreshId();
            ImportArrivesTurnedOff();
            ImportLimits(folder);
            ProgramStepsAreFoundAtAnyDepth();
            ProgramTextIsComplete();
            RecordedKeysAreRecognized();
            StopHotkeyIsNeverLost();
            HotkeysMatchWhatTheUserHolds();
            StopHotkeyWorksWhateverAMacroSends();
            HotkeysCatchUpWithUnseenKeys();
            QuotesStayInsideTheLiteral();
            StaleScriptFilesAreRemoved(Path.Combine(folder, "scripts"));
            PicturesAreMeasuredBeforeDecoding(folder);
            CallbacksNeverThrow();
            HotkeySerialization();
            StringsHaveBothLanguages();
            HostedArguments();
            LanguageFollowsStk(folder);
            FormatterDescribesSteps();
            WaiterKeepsTheRecordedClock();
            ScriptParametersBecomeFields();
            ProgramPairsImageBlocks();
            ImageStepDefaults();
            SearchAreaLimitsTheStep();
            MatcherFindsThePicture();
            MatcherRejectsWhatIsNotThere();
            MatcherHandlesFlatAndThinPictures();
            MatcherIsFastOnAFullScreen();
            RunLogKeepsTheLastMinute();
        }
        finally
        {
            Directory.Delete(folder, true);
        }
        Console.WriteLine(_failures == 0 ? "OK" : _failures + " failure(s)");
        return _failures == 0 ? 0 : 1;
    }

    private static void AtomicWriteKeepsTheOldVersion(string path)
    {
        AtomicFile.WriteAllText(path, "primeira versão");
        Check(File.ReadAllText(path) == "primeira versão", "writes UTF-8 text");
        Check(File.ReadAllBytes(path)[0] != 0xEF, "writes no BOM");
        AtomicFile.WriteAllText(path, "second");
        Check(File.ReadAllText(path + ".bak") == "primeira versão", "keeps the old content as .bak");
        Check(!File.Exists(path + ".tmp"), "leaves no temp file");
    }

    private static void ReadFallsBackToTheBackup(string path)
    {
        Check(AtomicFile.ReadAllText(path) == null, "nothing to read is null");
        AtomicFile.WriteAllText(path, "good");
        AtomicFile.WriteAllText(path, "newer");
        File.WriteAllText(path, "");
        Check(AtomicFile.ReadAllText(path) == "good", "an empty file falls back to .bak");
    }

    private static void SettingsRoundTrip(string path)
    {
        var s = new AppSettings
        {
            Language = Strings.PortugueseBrazil,
            HideOnClose = false,
            StopHotkey = new Hotkey(Vk.Pause, Modifiers.None),
            RecordHotkey = default,
            RecordMovement = false,
            RecordDelays = DelayMode.Fixed,
            FixedDelayMs = 75,
            PadVisible = true,
            PadX = -300,
        };
        s.Save(path);
        var loaded = AppSettings.Load(path);
        Check(loaded.Language == Strings.PortugueseBrazil, "language round-trips");
        Check(!loaded.HideOnClose, "hide on close round-trips");
        Check(loaded.StopHotkey == new Hotkey(Vk.Pause, Modifiers.None), "stop hotkey round-trips");
        Check(loaded.RecordHotkey.IsEmpty, "a cleared hotkey stays cleared");
        Check(!loaded.RecordMovement && loaded.RecordDelays == DelayMode.Fixed && loaded.FixedDelayMs == 75, "recording options round-trip");
        Check(loaded.PadVisible && loaded.PadX == -300, "pad state round-trips, negative coordinates included");
    }

    private static void SettingsIgnoreJunk()
    {
        var s = AppSettings.Parse("junk\nlanguage=klingon\nfixedDelay=999999\nhideOnClose=maybe\n=3");
        Check(s.Language == AppSettings.LanguageAuto, "unknown language becomes auto");
        Check(s.FixedDelayMs == 60000, "fixed delay clamps");
        Check(s.HideOnClose, "bad booleans keep the default");
        Check(new AppSettings().StopHotkey == AppSettings.DefaultStopHotkey, "default stop hotkey");
        Check(new AppSettings().RecordHotkey.IsEmpty, "recording has no hotkey by default");
        Check(AppSettings.Parse("recordHotkey=3:82").RecordHotkey.IsEmpty, "1.0.0's saved Ctrl+Alt+R default is cleared once");
        Check(AppSettings.Parse("recordHotkey=3:83").RecordHotkey == new Hotkey('S', Modifiers.Ctrl | Modifiers.Alt), "a hotkey the user picked in 1.0.0 is kept");
        var picked = new AppSettings { RecordHotkey = new Hotkey('R', Modifiers.Ctrl | Modifiers.Alt) };
        Check(AppSettings.Parse(picked.Serialize()).RecordHotkey == picked.RecordHotkey, "Ctrl+Alt+R chosen after the migration stays");
    }

    private static void FoldersAreNeverEmpty()
    {
        const Environment.SpecialFolder Folder = Environment.SpecialFolder.ApplicationData;
        Check(UserFolders.Resolve(Folder, "V", "rel", f => @"C:\special", v => null) == @"C:\special", "uses the special folder");
        Check(UserFolders.Resolve(Folder, "V", "rel", f => "", v => v == "V" ? @"C:\env" : null) == @"C:\env", "falls back to the variable");
        Check(UserFolders.Resolve(Folder, "V", "rel", f => "", v => v == "USERPROFILE" ? @"C:\home" : null) == @"C:\home\rel", "falls back to the profile");
    }

    private static void PathCodecIsLossless()
    {
        var random = new Random(7);
        var points = new List<PathPoint>();
        int x = 1920, y = -400;
        long t = 0;
        for (var i = 0; i < 5000; i++)
        {
            x += random.Next(-40, 41);
            y += random.Next(-40, 41);
            t += random.Next(100, 8000);
            points.Add(new PathPoint(x, y, t));
        }
        var encoded = PathCodec.Encode(points);
        var decoded = PathCodec.Decode(encoded);
        Check(decoded.Count == points.Count, "path keeps every sample");
        Check(decoded.Zip(points, (a, b) => a.X == b.X && a.Y == b.Y && a.Micros == b.Micros).All(same => same), "path samples are exact, negative coordinates included");
        Check(encoded.Length < points.Count * 8, "path encoding is compact (" + encoded.Length + " chars for " + points.Count + " samples)");
        var measure = PathCodec.Measure(encoded);
        Check(measure.Count == points.Count && measure.Micros == t, "measure reports count and duration");
    }

    private static void PathCodecRejectsDamage()
    {
        Check(PathCodec.Decode("not base64!").Count == 0, "garbage decodes to nothing");
        var encoded = PathCodec.Encode(new[] { new PathPoint(1, 2, 3), new PathPoint(4, 5, 6) });
        var truncated = Convert.ToBase64String(Convert.FromBase64String(encoded).Take(4).ToArray());
        Check(PathCodec.Decode(truncated).Count == 0, "a truncated path decodes to nothing, never half");
        Check(PathCodec.Decode(null).Count == 0 && PathCodec.Measure("").Count == 0, "empty path is empty");
    }

    private static RawEvent Key(RawKind kind, int vk, long ms) => new RawEvent { Kind = kind, Vk = vk, Micros = ms * 1000 };

    private static RawEvent Mouse(RawKind kind, int x, int y, long micros, MouseButton button = MouseButton.Left) =>
        new RawEvent { Kind = kind, X = x, Y = y, Micros = micros, Button = button };

    private static void RecorderCollapsesRepeatsAndDropsStrays()
    {
        var builder = new RecordingBuilder(new RecordingOptions { Movement = false });
        builder.Add(Key(RawKind.KeyUp, Vk.LControl, 0));      // held before the start
        builder.Add(Key(RawKind.KeyDown, 'A', 100));
        builder.Add(Key(RawKind.KeyDown, 'A', 130));           // auto-repeat
        builder.Add(Key(RawKind.KeyDown, 'A', 160));
        builder.Add(Key(RawKind.KeyUp, 'A', 250));
        builder.Add(Key(RawKind.KeyDown, Vk.LControl, 900));  // stop hotkey modifiers
        builder.Add(Key(RawKind.KeyDown, Vk.LMenu, 920));
        var steps = builder.Finish();
        Check(steps.Count == 3, "down, delay, up survive (got " + steps.Count + ")");
        Check(steps[0].Kind == StepKind.Key && steps[0].KeyAction == KeyAction.Down && steps[0].Key == 'A', "first is A down");
        Check(steps[1].Kind == StepKind.Delay && steps[1].Ms == 150, "held for 150 ms");
        Check(steps[2].KeyAction == KeyAction.Up, "then A up; dangling modifiers dropped");
    }

    private static void RecorderKeepsMotionAsOnePath()
    {
        var builder = new RecordingBuilder(new RecordingOptions { Movement = true });
        builder.Add(Key(RawKind.KeyDown, 'Q', 0));
        builder.Add(Key(RawKind.KeyUp, 'Q', 10));
        for (var i = 1; i <= 100; i++) builder.Add(Mouse(RawKind.Move, 100 + i, 200 + i, 10_000 + i * 1000));
        builder.Add(Mouse(RawKind.Move, 200, 300, 110_000)); // same point twice: dropped
        builder.Add(Mouse(RawKind.ButtonDown, 200, 300, 150_000));
        builder.Add(Mouse(RawKind.ButtonUp, 200, 300, 230_000));
        // Motion after the last click, ending on the stop button (x <= 193 stands for "over Clicket's bar").
        for (var i = 1; i <= 10; i++) builder.Add(Mouse(RawKind.Move, 200 - i, 300, 230_000 + i * 2000));
        var steps = builder.Finish(trimTrailing: (x, y) => x <= 193);
        var paths = steps.Where(s => s.Kind == StepKind.Path).ToList();
        Check(paths.Count == 2, "motion before and after the click are both kept (got " + paths.Count + " paths)");
        var samples = PathCodec.Decode(paths[0].PathData);
        Check(samples.Count == 100, "every distinct move sample kept (got " + samples.Count + ")");
        Check(samples[0].Micros == 1000 && samples[99].Micros == 100_000, "path time counts from the previous event");
        var afterPath = steps[steps.IndexOf(paths[0]) + 1];
        Check(afterPath.Kind == StepKind.Delay && afterPath.Ms == 40, "the pause after the motion is a delay (got " + afterPath.Ms + ")");
        var tail = PathCodec.Decode(paths[1].PathData);
        Check(tail.Count == 6 && tail[tail.Count - 1].X == 194, "only the samples over Clicket are trimmed (got " + tail.Count + ")");
        Check(steps.Last().Kind == StepKind.Path, "the motion after the last click ends the macro");
    }

    private static void RecorderKeepsMotionAlone()
    {
        var builder = new RecordingBuilder(new RecordingOptions { Movement = true });
        Check(builder.Count == 0, "nothing recorded yet");
        for (var i = 0; i < 50; i++) builder.Add(Mouse(RawKind.Move, 10 + i, 20, 500_000 + i * 1000));
        Check(builder.Count == 1, "motion in progress counts as a step before any click (got " + builder.Count + ")");
        var steps = builder.Finish(trimTrailing: (x, y) => false);
        Check(steps.Count == 1 && steps[0].Kind == StepKind.Path, "a movement-only recording stopped from the bar is one path (got " + steps.Count + ")");
        Check(PathCodec.Decode(steps[0].PathData).Count == 50, "with every sample");
        Check(PathCodec.Decode(steps[0].PathData)[0].Micros == 0, "the wait before the first motion is not part of the path");

        var onlyOverBar = new RecordingBuilder(new RecordingOptions { Movement = true });
        onlyOverBar.Add(Mouse(RawKind.Move, 1, 1, 0));
        Check(onlyOverBar.Finish(trimTrailing: (x, y) => true).Count == 0, "motion only over Clicket records nothing");

        var off = new RecordingBuilder(new RecordingOptions { Movement = false });
        off.Add(Mouse(RawKind.Move, 1, 1, 0));
        Check(off.Count == 0 && off.Finish().Count == 0, "motion is ignored when movement recording is off");
    }

    private static void RecorderWithoutMotionPositionsClicks()
    {
        var builder = new RecordingBuilder(new RecordingOptions { Movement = false, Delays = DelayMode.None });
        builder.Add(Mouse(RawKind.Move, 5, 5, 0));
        builder.Add(Mouse(RawKind.ButtonDown, 50, 60, 1000, MouseButton.Right));
        builder.Add(Mouse(RawKind.ButtonUp, 50, 60, 2000, MouseButton.Right));
        var steps = builder.Finish();
        Check(steps.Count == 3, "move, down, up (got " + steps.Count + ")");
        Check(steps[0].MouseAction == MouseAction.MoveTo && steps[0].X == 50 && steps[0].Y == 60, "click lands where it happened");
        Check(steps[1].Button == MouseButton.Right && steps[1].MouseAction == MouseAction.Down, "right button down");
        Check(steps.All(s => s.Kind != StepKind.Delay), "no delays when delays are off");
    }

    private static void RecorderStopHotkeyAfterMotion()
    {
        var builder = new RecordingBuilder(new RecordingOptions { Movement = true });
        builder.Add(Mouse(RawKind.ButtonDown, 300, 400, 0)); // a click before the pointer ever moved
        builder.Add(Mouse(RawKind.ButtonUp, 300, 400, 50_000));
        builder.Add(Key(RawKind.KeyDown, Vk.LControl, 500));  // stop hotkey: Ctrl, Alt, then a little jitter
        builder.Add(Key(RawKind.KeyDown, Vk.LMenu, 520));
        builder.Add(Mouse(RawKind.Move, 301, 400, 530_000));
        builder.Add(Mouse(RawKind.ButtonDown, 301, 400, 540_000)); // a drag released over Clicket: no up recorded
        var steps = builder.Finish();
        Check(steps[0].Kind == StepKind.Mouse && steps[0].MouseAction == MouseAction.MoveTo && steps[0].X == 300, "a click before any motion is positioned");
        Check(!steps.Any(s => s.Kind == StepKind.Key), "stop-hotkey modifiers are dropped even after motion");
        Check(steps.Count(s => s.Kind == StepKind.Mouse && s.MouseAction == MouseAction.Down) == 1, "an unreleased button down is dropped");
        Check(steps.Last().Kind != StepKind.Delay, "no trailing delay");
    }

    private static void RecorderDelayModes()
    {
        var builder = new RecordingBuilder(new RecordingOptions { Delays = DelayMode.Fixed, FixedDelayMs = 30 });
        builder.Add(Key(RawKind.KeyDown, 'A', 0));
        builder.Add(Key(RawKind.KeyUp, 'A', 999));
        var steps = builder.Finish();
        Check(steps.Count == 3 && steps[1].Ms == 30, "fixed delay replaces the recorded one");

        var carry = new RecordingBuilder(new RecordingOptions());
        carry.Add(new RawEvent { Kind = RawKind.KeyDown, Vk = 'A', Micros = 0 });
        carry.Add(new RawEvent { Kind = RawKind.KeyUp, Vk = 'A', Micros = 1500 });
        carry.Add(new RawEvent { Kind = RawKind.KeyDown, Vk = 'B', Micros = 3000 });
        carry.Add(new RawEvent { Kind = RawKind.KeyUp, Vk = 'B', Micros = 4000 });
        var delays = carry.Finish().Where(s => s.Kind == StepKind.Delay).Sum(s => s.Ms);
        Check(delays == 4, "sub-millisecond remainders carry over instead of drifting (got " + delays + ")");
    }

    private static void ProgramPairsLoops()
    {
        var steps = new List<Step>
        {
            new Step { Kind = StepKind.LoopStart, Count = 2 },
            new Step { Kind = StepKind.LoopStart, Count = 3 },
            Step.DelayStep(1),
            new Step { Kind = StepKind.LoopEnd },
            new Step { Kind = StepKind.LoopEnd },
        };
        var program = MacroProgram.Build(steps, out var error);
        Check(error == -1, "balanced loops are valid");
        Check(program.Partner[0] == 4 && program.Partner[1] == 3 && program.Partner[3] == 1, "loops pair innermost first");
        Check(program.Depth[2] == 2 && program.Depth[3] == 1 && program.Depth[4] == 0, "depth drives indentation");
        MacroProgram.Build(new List<Step> { new Step { Kind = StepKind.LoopEnd } }, out error);
        Check(error == 0, "a stray end is reported");
        MacroProgram.Build(new List<Step> { Step.DelayStep(1), new Step { Kind = StepKind.LoopStart } }, out error);
        Check(error == 1, "an unclosed start is reported");
    }

    private static void EstimateCountsLoopsAndPaths()
    {
        var steps = new List<Step>
        {
            new Step { Kind = StepKind.LoopStart, Count = 3 },
            Step.DelayStep(100),
            new Step { Kind = StepKind.LoopEnd },
            new Step { Kind = StepKind.Path, PathData = PathCodec.Encode(new[] { new PathPoint(0, 0, 1000), new PathPoint(1, 1, 250_000) }) },
            new Step { Kind = StepKind.Delay, Ms = 100, MsMax = 300 },
        };
        Check(MacroProgram.EstimateMillis(steps) == 300 + 2 + 250 + 200, "estimate multiplies loops, adds their pauses and paths, and averages random delays");
        Check(new Step { Kind = StepKind.LoopStart }.LoopPauseMs == 1 && new Step { Kind = StepKind.LoopStart, LoopPauseMs = 0 }.LoopPauseMs == 1, "a loop pauses at least 1 ms between rounds");
        steps[0].Count = 0;
        Check(MacroProgram.EstimateMillis(steps) == null, "an endless loop has no estimate");
    }

    private static void LibraryRoundTripAndQuarantine(string folder)
    {
        var path = Path.Combine(folder, "macros.json");
        var macro = new Macro { Name = "Teste ção", Hotkey = new Hotkey(Vk.F1, Modifiers.Ctrl), Mode = PlayMode.Repeat, RepeatCount = 5, OnPad = true };
        macro.Steps.Add(Step.KeyStep('A', 30, false, KeyAction.Press));
        macro.Steps[0].Modifiers = Modifiers.Shift;
        macro.Steps[0].HoldMs = 25;
        macro.Steps.Add(new Step { Kind = StepKind.Text, Text = "olá\n🙂" });
        macro.Steps.Add(new Step { Kind = StepKind.Mouse, MouseAction = MouseAction.Scroll, Amount = -240, Horizontal = true });
        macro.Steps.Add(new Step { Kind = StepKind.Command, Command = "echo 1", Shell = ShellKind.PowerShell, Wait = true });
        MacroStore.Save(path, new[] { macro });
        var loaded = LoadLibrary(path).Single();
        Check(loaded.Id == macro.Id && loaded.Name == "Teste ção", "macro identity and unicode name round-trip");
        Check(loaded.Hotkey == macro.Hotkey && loaded.Mode == PlayMode.Repeat && loaded.RepeatCount == 5 && loaded.OnPad, "trigger settings round-trip");
        Check(loaded.Steps[0].Modifiers == Modifiers.Shift && loaded.Steps[0].Scan == 30 && loaded.Steps[0].HoldMs == 25, "key step round-trips, hold time included");
        Check(loaded.Steps[1].HoldMs == 0, "presses and clicks are instant unless a hold time is set");
        Check(loaded.Steps[1].Text == "olá\n🙂", "text keeps newlines and emoji");
        Check(loaded.Steps[2].MouseAction == MouseAction.Scroll && loaded.Steps[2].Amount == -240 && loaded.Steps[2].Horizontal, "scroll round-trips");
        Check(loaded.Steps[3].Shell == ShellKind.PowerShell && loaded.Steps[3].Wait, "command round-trips");

        MacroStore.Save(path, new[] { macro, new Macro { Name = "second" } });
        File.WriteAllText(path, "{ broken");
        var recovered = LoadLibrary(path);
        Check(recovered.Count == 1 && recovered[0].Name == "Teste ção", "a corrupt file falls back to the backup");
        Check(Directory.GetFiles(folder, "macros.json.corrupt-*").Length == 1, "the corrupt file is quarantined, not deleted");
    }

    private static List<Macro> LoadLibrary(string path)
    {
        Check(MacroStore.TryLoad(path, out var macros), "the library is readable");
        return macros;
    }

    private static void EstimateHandlesAnyDepth()
    {
        var steps = new List<Step>();
        for (var i = 0; i < 100_000; i++) steps.Add(new Step { Kind = StepKind.LoopStart, Count = 2 });
        steps.Add(Step.DelayStep(10));
        for (var i = 0; i < 100_000; i++) steps.Add(new Step { Kind = StepKind.LoopEnd });
        Check(MacroProgram.EstimateMillis(steps) == long.MaxValue, "deep nesting neither overflows the stack nor wraps the total");
        var nested = new List<Step>
        {
            Step.DelayStep(5),
            new Step { Kind = StepKind.LoopStart, Count = 3, LoopPauseMs = 10 },
            Step.DelayStep(100),
            new Step { Kind = StepKind.LoopStart, Count = 2, LoopPauseMs = 1 },
            Step.DelayStep(20),
            new Step { Kind = StepKind.LoopEnd },
            new Step { Kind = StepKind.LoopEnd },
            Step.DelayStep(7),
        };
        Check(MacroProgram.EstimateMillis(nested) == 5 + 3 * (100 + 41) + 20 + 7, "nested loops multiply their own time only");
    }

    private static void LibraryInUseIsNotAnEmptyLibrary(string folder)
    {
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, "macros.json");
        Check(MacroStore.TryLoad(path, out var none) && none.Count == 0, "no library file is an empty library");
        MacroStore.Save(path, new[] { new Macro { Name = "old" } });
        MacroStore.Save(path, new[] { new Macro { Name = "kept" } });
        using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            Check(!MacroStore.TryLoad(path, out var macros, attempts: 2) && macros.Count == 0, "a locked library is reported, not replaced by its backup or an empty one");
        Check(LoadLibrary(path).Single().Name == "kept" && Directory.GetFiles(folder, "*.corrupt-*").Length == 0, "it is intact once the lock is gone");
        Check(!MacroStore.TryLoad(path, out _, maxBytes: 10) && File.Exists(path), "a library over the size limit is reported too");
        // A folder in the file's place answers "access denied".
        Directory.CreateDirectory(Path.Combine(folder, "denied.json"));
        Check(!MacroStore.TryLoad(Path.Combine(folder, "denied.json"), out _), "denied access is not an empty library");
    }

    private static void LibraryHoldingNullIsCorrupt(string folder)
    {
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, "macros.json");
        File.WriteAllText(path, "null");
        Check(LoadLibrary(path).Count == 0 && Directory.GetFiles(folder, "*.corrupt-*").Length == 1, "a library holding null is quarantined");
        path = Path.Combine(folder, "nested.json");
        File.WriteAllText(path, new string('[', 200_000));
        Check(LoadLibrary(path).Count == 0 && !File.Exists(path), "a library nested without end is quarantined");
        File.WriteAllText(path, "{\"macros\":[null]}");
        Check(LoadLibrary(path).Count == 0, "null macros are skipped");
    }

    private static void LibraryMergesAfterALateRead()
    {
        var merged = MacroStore.Merge(new[] { new Macro { Name = "a" }, new Macro { Name = "b" } }, new[] { new Macro { Name = "new" } });
        Check(string.Join(",", merged.Select(m => m.Name)) == "a,b,new", "macros made meanwhile follow the stored ones");
        var twin = new Macro { Name = "twin" };
        merged = MacroStore.Merge(new[] { twin }, new[] { twin.Clone() });
        Check(merged.Count == 2 && merged[0].Id != merged[1].Id, "merged macros keep distinct ids");
    }

    private static void ImportArrivesTurnedOff()
    {
        var macro = new Macro { Name = "live", Hotkey = new Hotkey(Vk.Return, Modifiers.None), Mode = PlayMode.Repeat, RepeatCount = 7, OnPad = true, Enabled = true };
        macro.Steps.Add(Step.DelayStep(5));
        var imported = MacroStore.ImportMacro(MacroStore.ExportMacro(macro))!;
        Check(!imported.Enabled && imported.Hotkey.IsEmpty && !imported.OnPad, "an import arrives off, without a hotkey and off the pad");
        Check(imported.Mode == PlayMode.Repeat && imported.RepeatCount == 7 && imported.Steps.Count == 1, "the rest of the macro is kept");
        Check(!MacroStore.ImportMacro("{\"name\":\"x\"}")!.Enabled, "a file that does not say so arrives off too");
        imported.Enabled = true;
        imported.Hotkey = new Hotkey(Vk.F1, Modifiers.Ctrl);
        Check(imported.Enabled && imported.Hotkey.Key == Vk.F1, "it can be turned on and given a hotkey as usual");
    }

    private static void ImportLimits(string folder)
    {
        var path = Path.Combine(folder, "big.clicket");
        File.WriteAllText(path, MacroStore.ExportMacro(new Macro { Name = "big", Steps = { Step.DelayStep(1) } }));
        Check(MacroStore.ImportFile(path)?.Name == "big", "a file within the limit is read");
        Check(MacroStore.ImportFile(path, maxBytes: 20) == null, "a file over the limit is refused");
        Check(MacroStore.ImportMacro("{\"name\":\"x\",\"extra\":" + new string('[', 100_000) + new string(']', 100_000) + "}") == null, "a file nested without end is refused");
        Check(MacroStore.ImportMacro("null") == null, "a file holding null is refused");

        var loops = new Macro { Name = "loops [[[ {{{ \\\" " + new string('[', 100) };
        for (var i = 0; i < 500; i++) loops.Steps.Add(new Step { Kind = StepKind.LoopStart, Count = 2 });
        for (var i = 0; i < 500; i++) loops.Steps.Add(new Step { Kind = StepKind.LoopEnd });
        Check(MacroStore.ImportMacro(MacroStore.ExportMacro(loops))?.Steps.Count == 1000, "deep loops and brackets in text are not nesting");
    }

    private static void ProgramStepsAreFoundAtAnyDepth()
    {
        var macro = new Macro { Name = "deep" };
        macro.Steps.Add(Step.KeyStep('A', 0, false, KeyAction.Press));
        Check(ProgramSteps.Of(macro).Count == 0, "keys alone run no program");
        macro.Steps.Add(new Step { Kind = StepKind.LoopStart, Count = 2 });
        macro.Steps.Add(new Step { Kind = StepKind.ImageStart });
        macro.Steps.Add(new Step { Kind = StepKind.LoopStart, Count = 2 });
        macro.Steps.Add(new Step { Kind = StepKind.Command, Command = "echo 1", Shell = ShellKind.PowerShell });
        macro.Steps.Add(new Step { Kind = StepKind.LoopEnd });
        macro.Steps.Add(new Step { Kind = StepKind.Script, Script = "Get-Date" });
        macro.Steps.Add(new Step { Kind = StepKind.ImageEnd });
        macro.Steps.Add(new Step { Kind = StepKind.LoopEnd });
        macro.Steps.Add(new Step { Kind = StepKind.Open, Target = "notepad.exe", Arguments = "a.txt" });
        var found = ProgramSteps.Of(MacroStore.ImportMacro(MacroStore.ExportMacro(macro))!);
        Check(string.Join(",", found.Select(s => s.Index)) == "4,6,9", "command, script and open steps are found inside blocks");
        Check(found[0].Title == "PowerShell" && found[0].Text == "echo 1" && found[1].Text == "Get-Date", "each says what it runs");
        Check(found[2].Text == "notepad.exe\nArguments: a.txt", "an open step shows its arguments");
        Check(ProgramSteps.Of(new Macro { Steps = { new Step { Kind = StepKind.Command } } }).Count == 1, "an empty command is listed too");
    }

    private static void ProgramTextIsComplete()
    {
        var source = "param([string] $Name = 'a')\r\n" + string.Join("\r\n", Enumerable.Range(0, 5000).Select(i => "Write-Output 'line " + i + "'"));
        var step = new Step { Kind = StepKind.Script, Script = source };
        step.SetScriptValue("Name", "b");
        var text = ProgramSteps.Of(new Macro { Steps = { step } })[0].Text;
        Check(text == "Name = b\n" + source.Replace("\r\n", "\n"), "a script is shown whole, with the values set for it");
        var command = new Step { Kind = StepKind.Command, Command = "a\u202Eb\rc\0" };
        Check(ProgramSteps.Of(new Macro { Steps = { command } })[0].Text == "a[U+202E]b\nc[U+0000]", "characters that would change how the text reads are written out");
    }

    private static void RecordedKeysAreRecognized()
    {
        var macro = new Macro { Steps = { Step.KeyStep('A', 0, false, KeyAction.Press), new Step { Kind = StepKind.Text, Text = "abc" } } };
        Check(!MacroStore.HasRecordedKeys(macro), "keys added in the editor are not recorded ones");
        var recorder = new RecordingBuilder(new RecordingOptions());
        recorder.Add(new RawEvent { Kind = RawKind.KeyDown, Vk = 'A', Scan = 30, Micros = 1000 });
        recorder.Add(new RawEvent { Kind = RawKind.KeyUp, Vk = 'A', Scan = 30, Micros = 2000 });
        Check(MacroStore.HasRecordedKeys(new Macro { Steps = recorder.Finish(null) }), "keys from a recording are");
    }

    private static void StopHotkeyIsNeverLost()
    {
        var usual = new AppSettings().StopHotkey;
        Check(!usual.IsEmpty, "there is a default stop hotkey");
        foreach (var bad in new[] { "", "junk", "0:999", "2:0", "0:" + Vk.LControl, "0:" + Vk.LButton })
            Check(AppSettings.Parse("stopHotkey=" + bad).StopHotkey == usual, "an unusable stop hotkey (" + bad + ") keeps the default");
        Check(AppSettings.Parse("stopHotkey=3:120").StopHotkey == new Hotkey(120, Modifiers.Ctrl | Modifiers.Alt), "a chosen stop hotkey is kept");
        Check(AppSettings.Parse("stopHotkey=0:" + Vk.XButton1).StopHotkey.Key == Vk.XButton1, "so is a mouse button");
    }

    /// <summary>A keyboard without hooks: what the user and Clicket press, and the mixed state Windows would report.</summary>
    private sealed class Keyboard
    {
        private readonly bool[] _windows = new bool[256];
        public readonly HotkeyMatcher Matcher = new HotkeyMatcher();

        public Keyboard(Hotkey stop, params Hotkey[] others) => Matcher.SetTriggers(new HashSet<Hotkey>(others) { stop }, stop);

        public void User(int vk, bool down)
        {
            Matcher.OnUserKey(vk, down);
            _windows[vk] = down;
        }

        public void Macro(int vk, bool down)
        {
            Matcher.OnOwnKey(vk, down);
            _windows[vk] = down;
        }

        /// <summary>A change no hook saw.</summary>
        public void Unseen(int vk, bool down) => _windows[vk] = down;

        public void Renewed() => Matcher.Restart(vk => _windows[vk]);

        public Hotkey? Press(int vk)
        {
            Matcher.OnUserKey(vk, true);
            Matcher.Reconcile(key => _windows[key]);
            return Matcher.TryMatch(vk, out var hotkey) ? hotkey : (Hotkey?)null;
        }
    }

    private static void HotkeysMatchWhatTheUserHolds()
    {
        var stop = new Hotkey(Vk.Pause, Modifiers.None);
        var play = new Hotkey(Vk.F1, Modifiers.Ctrl);
        var keys = new Keyboard(stop, play);
        Check(keys.Press(Vk.F1) == null, "a hotkey needs its modifiers");
        keys.User(Vk.LControl, true);
        Check(keys.Press(Vk.F1) == play, "and matches with them");
        keys.User(Vk.LShift, true);
        Check(keys.Press(Vk.F1) == null, "but not with more");
        Check(keys.Press(Vk.Pause) == null, "nor does the stop hotkey while nothing runs");
        keys.Matcher.MacroRunning = true;
        Check(keys.Press(Vk.F1) == null, "a running macro does not loosen other hotkeys");
        keys.User(Vk.LShift, false);
        keys.Macro(Vk.LControl, false); // a run releases its hotkey's modifiers before the first key
        Check(keys.Press(Vk.F1) == play, "a hotkey still matches after a macro released the modifier the user holds");
        keys.User(Vk.LControl, false);
        Check(keys.Press(Vk.F1) == null, "until the user lets go");
    }

    private static void StopHotkeyWorksWhateverAMacroSends()
    {
        var plain = new Hotkey(Vk.Pause, Modifiers.None);
        var keys = new Keyboard(plain);
        keys.Matcher.MacroRunning = true;
        keys.Macro(Vk.LShift, true);
        Check(keys.Press(Vk.Pause) == plain, "stop matches while a macro holds Shift");
        Check(keys.Matcher.Held == Modifiers.None, "what a macro holds is not what the user holds");
        keys.User(Vk.LControl, true);
        Check(keys.Press(Vk.Pause) == plain && keys.Matcher.Held == Modifiers.Ctrl, "stop matches with an extra modifier held by the user");

        var combo = new Hotkey(Vk.F1 + 11, Modifiers.Ctrl | Modifiers.Alt);
        var other = new Hotkey(Vk.F1 + 11, Modifiers.Ctrl | Modifiers.Alt | Modifiers.Shift);
        keys = new Keyboard(combo, other);
        keys.Matcher.MacroRunning = true;
        keys.User(Vk.LControl, true);
        keys.User(Vk.LMenu, true);
        for (var i = 0; i < 3; i++)
        {
            keys.Macro(Vk.LControl, true);
            keys.Macro(Vk.LControl, false);
            Check(keys.Press(Vk.F1 + 11) == combo, "stop matches while a macro taps one of its modifiers (" + i + ")");
        }
        keys.Macro(Vk.LMenu, false);
        keys.Macro(Vk.RShift, true);
        Check(keys.Press(Vk.F1 + 11) == combo, "and after it released one and pressed another");
        keys.User(Vk.LShift, true);
        Check(keys.Press(Vk.F1 + 11) == other, "a macro on the longer combination keeps its own hotkey");
        keys.User(Vk.LShift, false);
        keys.User(Vk.LMenu, false);
        keys.Macro(Vk.LMenu, true);
        Check(keys.Press(Vk.F1 + 11) == null, "a modifier only the macro holds does not count for stop");
    }

    private static void HotkeysCatchUpWithUnseenKeys()
    {
        var stop = new Hotkey(Vk.Pause, Modifiers.None);
        var play = new Hotkey(Vk.F1, Modifiers.Ctrl);
        var keys = new Keyboard(stop, play);
        keys.Unseen(Vk.RControl, true);
        keys.Renewed();
        Check(keys.Press(Vk.F1) == play, "a modifier held since before the hook started counts");
        keys.Unseen(Vk.RControl, false);
        Check(keys.Press(Vk.F1) == null && keys.Press(Vk.Pause) == stop, "one released on the secure desktop does not");
        keys.Unseen(Vk.LControl, true);
        Check(keys.Press(Vk.F1) == play, "one pressed there does");
        keys.Unseen(Vk.LControl, false);
        keys.Press(Vk.F1);

        // After a macro sent a modifier, Windows' state is the user's again as soon as both agree.
        keys.Macro(Vk.LControl, true);
        keys.Macro(Vk.LControl, false);
        Check(keys.Press(Vk.F1) == null, "nothing is held after the macro let go");
        keys.Unseen(Vk.LControl, true);
        Check(keys.Press(Vk.F1) == play, "and unseen presses are noticed again");

        keys.Macro(Vk.LControl, false);
        keys.Unseen(Vk.LControl, false);
        Check(keys.Press(Vk.Pause) == stop && keys.Press(Vk.F1) == play, "a modifier a macro released may be held or not: both hotkeys match");
        keys.Macro(Vk.LShift, true);
        keys.Renewed();
        Check(keys.Matcher.Held == Modifiers.None, "a renewed hook starts from Windows' state, minus what a macro holds");
    }

    private static void QuotesStayInsideTheLiteral()
    {
        Check(ScriptParams.Quote("it's") == "'it''s'", "a quote is doubled");
        Check(ScriptParams.Quote("a\u2018b\u2019c\u201Ad\u201Be") == "'a\u2018\u2018b\u2019\u2019c\u201A\u201Ad\u201B\u201Be'", "typographic single quotes are doubled too");
        Check(ScriptParams.Quote("“x” ´y`") == "'“x” ´y`'", "other marks stay as they are");
    }

    private static void StaleScriptFilesAreRemoved(string folder)
    {
        Check(ScriptFiles.DeleteStale(folder, DateTime.UtcNow) == 0, "no folder, nothing to do");
        Directory.CreateDirectory(folder);
        string Make(string name, int ageHours)
        {
            var path = Path.Combine(folder, name);
            File.WriteAllText(path, "x");
            File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddHours(-ageHours));
            return path;
        }
        var id = Guid.NewGuid().ToString("N");
        var stale = Make(Path.GetFileName(ScriptFiles.NewPath()), 48);
        var busy = Make(Path.GetFileName(ScriptFiles.NewPath()), 48);
        var recent = Make(Path.GetFileName(ScriptFiles.NewPath()), 2);
        var others = new[] { Make("script-mine.ps1", 48), Make("script-" + id + ".ps1.bak", 48), Make("my-script-" + id + ".ps1", 48), Make("notes.txt", 48) };
        using (File.OpenRead(busy)) Check(ScriptFiles.DeleteStale(folder, DateTime.UtcNow) == 1, "one stale file is removed");
        Check(!File.Exists(stale) && File.Exists(busy) && File.Exists(recent), "files in use and recent ones stay");
        Check(others.All(File.Exists), "files with other names are never touched");
    }

    private static void PicturesAreMeasuredBeforeDecoding(string folder)
    {
        PixelImage Blank(int width, int height) => new PixelImage(width, height, new byte[width * height * 4], width * 4);
        var capture = Clicket.Input.ImageCodec.Decode(Clicket.Input.ImageCodec.Encode(Blank(1600, 900)));
        Check(capture != null && capture.Width == 1600 && capture.Height == 900, "a large screen capture still reads back");

        // A small file whose header declares 60000 x 60000 pixels.
        var png = Convert.FromBase64String(Clicket.Input.ImageCodec.Encode(Blank(4, 4)));
        foreach (var at in new[] { 16, 20 }) new byte[] { 0, 0, 0xEA, 0x60 }.CopyTo(png, at);
        var crc = 0xFFFFFFFFu;
        for (var i = 12; i < 29; i++)
        {
            crc ^= png[i];
            for (var bit = 0; bit < 8; bit++) crc = (crc & 1) != 0 ? crc >> 1 ^ 0xEDB88320u : crc >> 1;
        }
        crc = ~crc;
        for (var i = 0; i < 4; i++) png[29 + i] = (byte)(crc >> (24 - 8 * i));
        Check(Clicket.Input.ImageCodec.Decode(Convert.ToBase64String(png)) == null, "a picture declaring too many pixels is not decoded");
        var path = Path.Combine(folder, "huge.png");
        File.WriteAllBytes(path, png);
        Check(Clicket.Input.ImageCodec.Load(path, out var problem) == null && problem == "TooLarge", "a file declaring too many pixels is refused as too large");
        File.WriteAllBytes(path, Convert.FromBase64String(Clicket.Input.ImageCodec.Encode(Blank(200, 100))));
        Check(Clicket.Input.ImageCodec.Load(path, out problem)?.Width == 200 && problem == null, "an ordinary picture file still loads");
    }

    private static void CallbacksNeverThrow()
    {
        Exception? seen = null;
        Clicket.Module.CallbackGuard.Run(() => throw new InvalidOperationException("x"), e => seen = e);
        Check(seen is InvalidOperationException, "a failing callback is reported");
        Clicket.Module.CallbackGuard.Run(() => throw new InvalidOperationException("x"), e => throw e);
        var ran = false;
        Clicket.Module.CallbackGuard.Run(() => ran = true, e => seen = null);
        Check(ran && seen != null, "a failing report is dropped, and a working callback just runs");
    }

    private static void ImportGetsAFreshId()
    {
        var macro = new Macro { Name = "exported" };
        var imported = MacroStore.ImportMacro(MacroStore.ExportMacro(macro));
        Check(imported != null && imported.Name == "exported" && imported.Id != macro.Id, "import keeps content with a new id");
        Check(MacroStore.ImportMacro("[1,2,3]") == null && MacroStore.ImportMacro("nonsense") == null, "non-macro files are refused");
    }

    private static void HotkeySerialization()
    {
        var hotkey = new Hotkey(Vk.XButton2, Modifiers.Ctrl | Modifiers.Win);
        Check(Hotkey.Parse(hotkey.Serialize()) == hotkey, "hotkey round-trips");
        Check(hotkey.IsMouse, "side button is a mouse hotkey");
        Check(Hotkey.Parse("x:y").IsEmpty && Hotkey.Parse("0:999").IsEmpty && Hotkey.Parse(null).IsEmpty, "bad hotkeys are empty");
        Check(new Hotkey(Vk.F1 + 11, Modifiers.Ctrl | Modifiers.Alt).ToString() == "Ctrl + Alt + F12", "hotkeys read naturally");
    }

    private static void StringsHaveBothLanguages()
    {
        var missingPt = Strings.En.Keys.Where(k => !Strings.Pt.ContainsKey(k)).ToList();
        var missingEn = Strings.Pt.Keys.Where(k => !Strings.En.ContainsKey(k)).ToList();
        Check(missingPt.Count == 0, "every key has Portuguese: " + string.Join(", ", missingPt));
        Check(missingEn.Count == 0, "every key has English: " + string.Join(", ", missingEn));
        Strings.SetLanguage(Strings.PortugueseBrazil);
        Check(Strings.Get("Play") == "Executar" && Strings.Duration(3200) == "3,2 s", "Portuguese text and numbers");
        Strings.SetLanguage(Strings.English);
        Check(Strings.Duration(850) == "850 ms" && Strings.Duration(125_000) == "2 min 05 s", "durations read naturally");
    }

    private static void HostedArguments()
    {
        var hosted = HostedOptions.TryParse(new[] { "--hosted", "--parent", "42", "--data", @"C:\data dir", "--show" });
        Check(hosted != null && hosted.ParentId == 42 && hosted.DataDirectory == @"C:\data dir" && hosted.Show, "hosted options parse");
        Check(HostedOptions.TryParse(new[] { "--hosted", "--data", "relative" }) == null, "hosted needs a rooted data folder");
        Check(HostedOptions.TryParse(new[] { "--startup" }) == null, "standalone is not hosted");
    }

    private static void LanguageFollowsStk(string folder)
    {
        var stk = Path.Combine(folder, "stk-settings.json");
        Check(LanguageResolver.Resolve("auto", stk) == Strings.English, "no SwissTechKnife means English");
        File.WriteAllText(stk, "{\"updateFrequency\":\"weekly\",\"language\":\"pt-BR\"}");
        Check(LanguageResolver.Resolve("auto", stk) == Strings.PortugueseBrazil, "auto follows SwissTechKnife");
        Check(LanguageResolver.Resolve("en", stk) == Strings.English, "an explicit choice wins");
        File.WriteAllText(stk, "{\"updateFrequency\":\"weekly\"}");
        Check(LanguageResolver.Resolve("auto", stk) == Strings.English, "SwissTechKnife without a language is English");
    }

    private static void FormatterDescribesSteps()
    {
        var press = Step.KeyStep('S', 0, false, KeyAction.Press);
        press.Modifiers = Modifiers.Ctrl;
        Check(StepFormatter.Title(press) == "Press Ctrl + S", "press with modifiers");
        Check(StepFormatter.Title(new Step { Kind = StepKind.Mouse, MouseAction = MouseAction.Scroll, Amount = -360 }) == "Scroll down 3", "scroll in notches");
        Check(StepFormatter.Title(new Step { Kind = StepKind.LoopStart, Count = 0 }) == "Repeat until stopped", "endless loop");
        Check(StepFormatter.Timing(new Step { Kind = StepKind.Delay, Ms = 100, MsMax = 250 }) == "100 ms – 250 ms", "random delay range");
    }

    /// <summary>
    /// Path playback schedules every sample at start + its timestamp. Replaying a 1000 Hz schedule with the real waiter
    /// (no input sent) measures how late each sample lands and that lateness never accumulates.
    /// </summary>
    private static void WaiterKeepsTheRecordedClock()
    {
        using var cancel = new System.Threading.ManualResetEvent(false);
        using var waiter = new Clicket.Input.PreciseWaiter(cancel);
        var frequency = System.Diagnostics.Stopwatch.Frequency;
        var lateness = new List<double>();
        var start = System.Diagnostics.Stopwatch.GetTimestamp();
        for (var i = 1; i <= 1000; i++)
        {
            var due = start + i * frequency / 1000; // one sample per millisecond, one second in total
            waiter.WaitUntil(due);
            lateness.Add((System.Diagnostics.Stopwatch.GetTimestamp() - due) * 1000.0 / frequency);
        }
        var total = (System.Diagnostics.Stopwatch.GetTimestamp() - start) * 1000.0 / frequency;
        lateness.Sort();
        var p50 = lateness[lateness.Count / 2];
        var p99 = lateness[lateness.Count * 99 / 100];
        Console.WriteLine($"path clock: 1000 samples over {total:0.0} ms, lateness p50 {p50:0.000} ms, p99 {p99:0.000} ms, max {lateness[lateness.Count - 1]:0.000} ms");
        // Shared CI runners are noisy neighbours: there only the absence of drift is asserted; locally the precision too.
        var ci = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CI"));
        Check(total < (ci ? 1100 : 1010), "a one-second path replays in one second (got " + total.ToString("0.0") + " ms)");
        if (!ci) Check(p99 < 1.0, "99% of samples land within a millisecond");

        cancel.Set();
        var cancelled = System.Diagnostics.Stopwatch.StartNew();
        var completed = waiter.Wait(TimeSpan.FromSeconds(5));
        Check(!completed && cancelled.ElapsedMilliseconds < 50, "a stop interrupts a long wait at once");
    }

    private static void ScriptParametersBecomeFields()
    {
        const string script = "# Rename files\r\n<# block, with param( inside #>\r\n[CmdletBinding()]\r\nparam(\r\n" +
            "    [Parameter(Mandatory = $false, HelpMessage = \"Target folder\")] [string] $Folder = \"$env:USERPROFILE\\Pictures\", # trailing, comment\r\n" +
            "    [ValidateSet('Date', \"Name, then date\")] [string] $Order = 'Date',\r\n" +
            "    [int] $Start = 1,\r\n    [double]$Scale=1.5,\r\n    [switch] $DryRun,\r\n    [bool] $Loud = $true,\r\n    $Plain\r\n)\r\nWrite-Output 'param(fake)'\r\n";
        var p = ScriptParams.Parse(script);
        Check(p.Count == 7, "every declared parameter is found (got " + p.Count + ")");
        if (p.Count != 7) return;
        Check(p[0].Name == "Folder" && p[0].Type == ScriptParamType.Text && p[0].Label == "Target folder" && p[0].Default == "$env:USERPROFILE\\Pictures", "text with label and default");
        Check(p[1].Type == ScriptParamType.Choice && p[1].Choices.Count == 2 && p[1].Choices[1] == "Name, then date" && p[1].Default == "Date", "ValidateSet becomes a list, commas in quotes kept");
        Check(p[2].Type == ScriptParamType.Integer && p[2].Default == "1", "int");
        Check(p[3].Type == ScriptParamType.Number && p[3].Default == "1.5", "double without spaces");
        Check(p[4].Type == ScriptParamType.Toggle && p[4].Default == "false", "switch defaults off");
        Check(p[5].Type == ScriptParamType.Toggle && p[5].Default == "true", "bool keeps $true");
        Check(p[6].Name == "Plain" && p[6].Type == ScriptParamType.Text, "untyped is text");
        Check(ScriptParams.Parse("Write-Output 1").Count == 0 && ScriptParams.Parse("param(").Count == 0 && ScriptParams.Parse(null).Count == 0, "no or broken param() means no fields");

        var values = new Dictionary<string, string> { ["Order"] = "Name, then date", ["Start"] = "7", ["DryRun"] = "true", ["Plain"] = "it's", ["Scale"] = "abc" };
        var call = ScriptParams.BuildInvocation(@"C:\t\s.ps1", p, values);
        Check(call == @"& 'C:\t\s.ps1' -Order 'Name, then date' -Start 7 -DryRun:$true -Plain 'it''s'; exit $LASTEXITCODE",
            "only set values are passed, quoted safely; bad numbers are skipped (got " + call + ")");
    }

    private static void ProgramPairsImageBlocks()
    {
        var steps = new List<Step>
        {
            new Step { Kind = StepKind.LoopStart, Count = 0 },
            new Step { Kind = StepKind.ImageStart },
            Step.MouseStep(MouseAction.Click),
            new Step { Kind = StepKind.ImageEnd },
            new Step { Kind = StepKind.LoopEnd },
        };
        var program = MacroProgram.Build(steps, out var error);
        Check(error == -1, "an image block nests inside a loop");
        Check(program.Partner[1] == 3 && program.Partner[3] == 1 && program.Partner[0] == 4, "image blocks pair like loops");
        Check(program.Depth[2] == 2 && program.Depth[3] == 1, "image blocks indent their steps");
        MacroProgram.Build(new List<Step> { new Step { Kind = StepKind.LoopStart }, new Step { Kind = StepKind.ImageEnd } }, out error);
        Check(error == 1, "an image end cannot close a loop");
        MacroProgram.Build(new List<Step> { new Step { Kind = StepKind.ImageStart } }, out error);
        Check(error == 0, "an unclosed image block is reported");
        var timed = new List<Step> { new Step { Kind = StepKind.ImageStart }, Step.DelayStep(40), new Step { Kind = StepKind.ImageEnd } };
        Check(MacroProgram.EstimateMillis(timed) == 40, "an image block's estimate is its own steps");
    }

    private static void ImageStepDefaults()
    {
        var step = new Step { Kind = StepKind.ImageStart };
        Check(step.Threshold == 90 && step.IntervalMs == 250 && step.TimeoutMs == 0 && !step.ClickImage, "image defaults: 90 %, every 250 ms, no time limit, no click");
        step.IntervalMs = 0;
        step.Threshold = 250;
        Check(step.IntervalMs == Step.MinIntervalMs && step.Threshold == 100, "interval and threshold are clamped");
        step.ImageData = "abc";
        step.ClickImage = true;
        var copy = step.Clone();
        Check(copy.ImageData == "abc" && copy.ClickImage && copy.Threshold == 100, "clone keeps the picture and its settings");
        Check(StepFormatter.Title(new Step { Kind = StepKind.ImageStart, ImageData = "x" }) == "When the image appears (90 %)", "image title");
        Check(StepFormatter.Title(new Step { Kind = StepKind.ImageStart, ImageData = "x", ClickImage = true, Threshold = 85 }) == "Find and click the image (85 %)", "image click title");
        Check(StepFormatter.Timing(new Step { Kind = StepKind.ImageStart, IntervalMs = 500 }) == "every 500 ms", "image timing is the interval");
    }

    private static void SearchAreaLimitsTheStep()
    {
        var step = new Step { Kind = StepKind.ImageStart, ImageData = "x" };
        Check(step.SearchArea.IsEmpty && StepFormatter.ImageDetail(step) == null, "an image step looks on the whole screen by default");
        Check(MacroStore.ExportMacro(new Macro { Steps = { step } }).IndexOf("area", StringComparison.Ordinal) < 0, "no area leaves the file as before");

        var area = new ScreenArea(-1200, 40, 640, 360);
        step.SearchArea = area;
        var copy = step.Clone();
        step.SearchArea = default;
        Check(step.SearchArea.IsEmpty && copy.SearchArea.Equals(area), "clearing the area does not touch an undo copy");
        var read = MacroStore.ImportMacro(MacroStore.ExportMacro(new Macro { Name = "Area", Steps = { copy } }));
        Check(read != null && read.Steps[0].SearchArea.Equals(area), "the area survives a round trip, on a monitor to the left too");
        Check(StepFormatter.ImageDetail(copy) == "area 640 × 360", "the list shows the area");
        copy.TimeoutMs = 5000;
        Check(StepFormatter.ImageDetail(copy)!.StartsWith("area 640 × 360 · gives up after ", StringComparison.Ordinal), "the list shows the area and the time limit");

        var screens = new ScreenArea(-1920, 0, 3840, 1080);
        Check(area.Intersect(screens).Equals(area), "an area inside the screens is kept whole");
        Check(new ScreenArea(1800, 1000, 400, 400).Intersect(screens).Equals(new ScreenArea(1800, 1000, 120, 80)), "an area past the edge is clipped");
        Check(new ScreenArea(1920, 0, 100, 100).Intersect(screens).IsEmpty && default(ScreenArea).Intersect(screens).IsEmpty, "an area on an unplugged monitor is empty");

        // Two copies of the picture: only the one inside the area counts, and one outside it is no match.
        var screen = Scene(800, 500, 1);
        var picture = Scene(300, 200, 12).Crop(120, 80, 40, 30)!;
        Paste(screen, picture, 60, 50);
        Paste(screen, picture, 600, 400);
        var match = new ImageMatcher(picture).Find(screen.Crop(500, 300, 250, 180)!, 0.95);
        Check(match.Found && match.X == 100 && match.Y == 100, "a search in an area finds the copy inside it (got " + match.X + "," + match.Y + ")");
        Check(!new ImageMatcher(picture).Find(screen.Crop(200, 100, 250, 180)!, 0.95).Found, "a copy outside the area is ignored");
    }

    /// <summary>A screen-like picture: a soft background, many overlapping coloured panels and per-pixel noise.</summary>
    private static PixelImage Scene(int width, int height, int seed)
    {
        var random = new Random(seed);
        var pixels = new byte[width * height * 4];
        var phase = random.NextDouble() * 10;
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var o = (y * width + x) * 4;
                for (var c = 0; c < 3; c++) pixels[o + c] = (byte)(100 + 40 * Math.Sin(x * (0.013 + 0.004 * c) + y * 0.009 + phase + c));
                pixels[o + 3] = 255;
            }
        }
        var panels = width * height / 2500;
        for (var p = 0; p < panels; p++)
        {
            int pw = random.Next(6, 90), ph = random.Next(4, 60), px = random.Next(0, width - pw), py = random.Next(0, height - ph);
            int b = random.Next(256), g = random.Next(256), r = random.Next(256);
            for (var y = py; y < py + ph; y++)
            {
                for (var x = px; x < px + pw; x++)
                {
                    var o = (y * width + x) * 4;
                    pixels[o] = (byte)b;
                    pixels[o + 1] = (byte)g;
                    pixels[o + 2] = (byte)r;
                }
            }
        }
        for (var i = 0; i < pixels.Length; i += 4)
            for (var c = 0; c < 3; c++) pixels[i + c] = (byte)Math.Max(0, Math.Min(255, pixels[i + c] + random.Next(-8, 9)));
        return new PixelImage(width, height, pixels, width * 4);
    }

    private static void Paste(PixelImage into, PixelImage picture, int x, int y, Func<byte, int, byte>? change = null)
    {
        for (var j = 0; j < picture.Height; j++)
        {
            for (var i = 0; i < picture.Width * 4; i++)
            {
                var value = picture.Pixels[j * picture.Stride + i];
                into.Pixels[(y + j) * into.Stride + x * 4 + i] = change == null ? value : change(value, i % 4);
            }
        }
    }

    private static void MatcherFindsThePicture()
    {
        var screen = Scene(800, 500, 1);
        var picture = screen.Crop(523, 311, 40, 30)!;
        var match = new ImageMatcher(picture).Find(screen, 0.9);
        Check(match.Found && match.X == 523 && match.Y == 311 && match.Score > 0.99, "finds an exact crop at its place (got " + match.X + "," + match.Y + " " + match.Score.ToString("0.000") + ")");

        var lighter = Scene(800, 500, 2);
        Paste(lighter, picture, 101, 77, (v, c) => (byte)Math.Min(255, v + 14));
        match = new ImageMatcher(picture).Find(lighter, 0.9);
        Check(match.Found && match.X == 101 && match.Y == 77, "still finds a slightly lighter copy (score " + match.Score.ToString("0.000") + ")");

        var edge = Scene(640, 400, 3);
        var corner = edge.Crop(640 - 33, 400 - 21, 33, 21)!;
        match = new ImageMatcher(corner).Find(edge, 0.95);
        Check(match.Found && match.X == 607 && match.Y == 379, "finds a picture in the bottom-right corner, odd sizes (got " + match.X + "," + match.Y + ")");
    }

    private static void MatcherRejectsWhatIsNotThere()
    {
        var picture = Scene(800, 500, 1).Crop(523, 311, 40, 30)!;
        var other = Scene(800, 500, 9);
        var match = new ImageMatcher(picture).Find(other, 0.9);
        Check(!match.Found && match.Score < 0.9, "a screen without the picture is no match (best " + match.Score.ToString("0.000") + ")");

        // Same pattern, other colours: much bluer and less red, as a button in another state would be.
        var swapped = Scene(800, 500, 4);
        Paste(swapped, picture, 200, 150, (v, c) => c == 0 ? (byte)Math.Min(255, v + 90) : c == 2 ? (byte)Math.Max(0, v - 90) : v);
        match = new ImageMatcher(picture).Find(swapped, 0.9);
        Check(!match.Found, "a copy in other colours does not match (score " + match.Score.ToString("0.000") + ")");

        var tiny = new PixelImage(2, 2, new byte[16], 8);
        Check(!new ImageMatcher(Scene(60, 40, 5)).Find(tiny, 0.5).Found, "a picture larger than the screen is no match");
    }

    private static void MatcherHandlesFlatAndThinPictures()
    {
        var screen = Scene(600, 400, 6);
        var flat = new byte[20 * 20 * 4];
        for (var i = 0; i < flat.Length; i += 4)
        {
            flat[i] = 230;
            flat[i + 1] = 40;
            flat[i + 2] = 10;
        }
        var swatch = new PixelImage(20, 20, flat, 80);
        Paste(screen, swatch, 333, 222);
        var match = new ImageMatcher(swatch).Find(screen, 0.95);
        Check(match.Found && Math.Abs(match.X - 333) <= 0 && match.Y == 222, "finds a one-colour picture (got " + match.X + "," + match.Y + ")");

        var strip = Scene(900, 500, 7);
        var thin = strip.Crop(410, 260, 120, 9)!;
        match = new ImageMatcher(thin).Find(strip, 0.9);
        Check(match.Found && match.X == 410 && match.Y == 260, "finds a wide, thin picture (got " + match.X + "," + match.Y + ")");
    }

    private static void MatcherIsFastOnAFullScreen()
    {
        var screen = Scene(2560, 1440, 8);
        var picture = screen.Crop(1800, 1000, 48, 48)!;
        var matcher = new ImageMatcher(picture);
        matcher.Find(screen, 0.9); // first run allocates the buffers
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var match = matcher.Find(screen, 0.9);
        watch.Stop();
        Console.WriteLine("Image search on 2560x1440 with a 48x48 picture: " + watch.ElapsedMilliseconds + " ms");
        Check(match.Found && match.X == 1800 && match.Y == 1000, "finds the picture on a full 1440p screen");
        Check(watch.ElapsedMilliseconds < 400, "a full-screen search stays well under half a second (" + watch.ElapsedMilliseconds + " ms)");
    }

    private static void RunLogKeepsTheLastMinute()
    {
        var log = new RunLog();
        var second = System.Diagnostics.Stopwatch.Frequency;
        log.Add(0, RunEventKind.Started, value: 1);
        log.Add(30 * second, RunEventKind.Step, 0);
        log.Add(59 * second, RunEventKind.Step, 1);
        Check(log.Next - log.First == 3, "events within a minute are all kept");
        log.Add(75 * second, RunEventKind.Finished, value: 1);
        Check(log.First == 1 && log.Next == 4, "events older than a minute before the newest are dropped");
        Check(log.TryGet(3, out var last) && last.Kind == RunEventKind.Finished && !log.TryGet(0, out _), "events are read by sequence number");

        var busy = new RunLog();
        for (var i = 0; i < RunLog.Capacity + 10; i++) busy.Add(i, RunEventKind.Step, i);
        Check(busy.Next - busy.First == RunLog.Capacity && busy.Dropped == 10, "a flood keeps the newest events up to the capacity");
        busy.Clear();
        Check(busy.Next == busy.First && busy.Dropped == 0, "clear empties the log");
        busy.Add(5, RunEventKind.Step, 0);
        Check(busy.TryGet(busy.First, out var after) && after.StepIndex == 0, "a cleared log keeps logging");
    }

    private static void Check(bool condition, string name)
    {
        if (condition) return;
        _failures++;
        Console.WriteLine("FAILED: " + name);
    }
}
