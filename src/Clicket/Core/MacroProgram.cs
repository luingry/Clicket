using System;
using System.Collections.Generic;

namespace Clicket.Core;

/// <summary>
/// The executable form of a macro's flat step list: every loop start knows its end and vice versa.
/// Built once per run; validation runs the same code, so the editor and the player can never disagree.
/// </summary>
public sealed class MacroProgram
{
    private MacroProgram(IReadOnlyList<Step> steps, int[] partner, int[] depth)
    {
        Steps = steps;
        Partner = partner;
        Depth = depth;
    }

    public IReadOnlyList<Step> Steps { get; }

    /// <summary>For a block start (loop or image), the index of its end, and for an end, its start; -1 otherwise.</summary>
    public int[] Partner { get; }

    /// <summary>Nesting depth of each step, for indentation.</summary>
    public int[] Depth { get; }

    /// <summary>True for the steps that open a block: a loop or an image search.</summary>
    public static bool IsBlockStart(StepKind kind) => kind == StepKind.LoopStart || kind == StepKind.ImageStart;

    public static bool IsBlockEnd(StepKind kind) => kind == StepKind.LoopEnd || kind == StepKind.ImageEnd;

    /// <summary>The end marker that closes a block of this kind.</summary>
    public static StepKind EndOf(StepKind start) => start == StepKind.ImageStart ? StepKind.ImageEnd : StepKind.LoopEnd;

    /// <summary>
    /// Pairs blocks (loops and image searches, nested in any order). An end that closes nothing or closes the other kind
    /// of block, or a start left open, is reported with the first offending index.
    /// </summary>
    public static MacroProgram Build(IReadOnlyList<Step> steps, out int errorIndex)
    {
        var partner = new int[steps.Count];
        var depth = new int[steps.Count];
        var open = new Stack<int>();
        errorIndex = -1;
        for (var i = 0; i < steps.Count; i++)
        {
            partner[i] = -1;
            depth[i] = open.Count;
            var kind = steps[i].Kind;
            if (IsBlockStart(kind))
            {
                open.Push(i);
            }
            else if (IsBlockEnd(kind))
            {
                if (open.Count == 0 || EndOf(steps[open.Peek()].Kind) != kind)
                {
                    if (errorIndex < 0) errorIndex = i;
                    continue;
                }
                var start = open.Pop();
                partner[start] = i;
                partner[i] = start;
                depth[i] = open.Count;
            }
        }
        if (open.Count > 0 && errorIndex < 0)
        {
            var first = int.MaxValue;
            foreach (var index in open) first = Math.Min(first, index);
            errorIndex = first;
        }
        return new MacroProgram(steps, partner, depth);
    }

    /// <summary>
    /// Approximate time of one pass in milliseconds, or null when a loop repeats forever. Open loops are kept in a list,
    /// not on the call stack, so any nesting depth is fine.
    /// </summary>
    public static long? EstimateMillis(IReadOnlyList<Step> steps)
    {
        var program = Build(steps, out var error);
        if (error >= 0) return null;
        var before = new Stack<long>(); // the time before each open loop
        long total = 0;
        for (var i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            switch (step.Kind)
            {
                case StepKind.Delay:
                    total = Add(total, step.MsMax > step.Ms ? ((long)step.Ms + step.MsMax) / 2 : step.Ms);
                    break;
                case StepKind.Path:
                    total = Add(total, PathCodec.Measure(step.PathData).Micros / 1000);
                    break;
                case StepKind.Text:
                    total = Add(total, (long)(step.Text?.Length ?? 0) * step.CharDelay);
                    break;
                case StepKind.LoopStart:
                    if (step.Count <= 0) return null;
                    before.Push(total);
                    total = 0;
                    break;
                case StepKind.LoopEnd:
                    var start = steps[program.Partner[i]];
                    total = total > long.MaxValue / start.Count ? long.MaxValue : total * start.Count;
                    total = Add(before.Pop(), Add(total, (long)start.LoopPauseMs * (start.Count - 1)));
                    break;
                // An image block adds only its own steps: the search lasts as long as the picture takes to appear.
            }
        }
        return total;
    }

    /// <summary>Nested loops multiply fast: the sum stops at the largest number instead of wrapping around.</summary>
    private static long Add(long a, long b) => b > 0 && a > long.MaxValue - b ? long.MaxValue : a + b;
}
