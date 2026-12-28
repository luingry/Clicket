using System;
using System.Collections.Generic;
using System.Text;

namespace Clicket.Core;

/// <summary>A step that starts something on the PC, with the full text of what it starts.</summary>
public sealed class ProgramStep
{
    public ProgramStep(int index, StepKind kind, string title, string text)
    {
        Index = index;
        Kind = kind;
        Title = title;
        Text = text;
    }

    /// <summary>Position in the macro's step list.</summary>
    public int Index { get; }
    public StepKind Kind { get; }
    public string Title { get; }
    public string Text { get; }
}

/// <summary>
/// The Command, Script and Open steps of a macro, for the review shown before an import. The step list is flat, so steps
/// inside loops and image blocks are found at any depth.
/// </summary>
public static class ProgramSteps
{
    public static bool Runs(StepKind kind) => kind == StepKind.Command || kind == StepKind.Script || kind == StepKind.Open;

    public static List<ProgramStep> Of(Macro macro)
    {
        var found = new List<ProgramStep>();
        for (var i = 0; i < macro.Steps.Count; i++)
        {
            var step = macro.Steps[i];
            if (Runs(step.Kind)) found.Add(new ProgramStep(i, step.Kind, Title(step), Text(step)));
        }
        return found;
    }

    private static string Title(Step step)
    {
        switch (step.Kind)
        {
            case StepKind.Command: return Strings.Get(step.Shell == ShellKind.PowerShell ? "ShellPowerShell" : "ShellCmd");
            case StepKind.Script: return Strings.Get("CatScript");
            default: return Strings.Get("CatOpen");
        }
    }

    /// <summary>Nothing is shortened: what is not shown here could not be judged.</summary>
    private static string Text(Step step)
    {
        var text = new StringBuilder();
        switch (step.Kind)
        {
            case StepKind.Command:
                text.Append(step.Command);
                break;
            case StepKind.Script:
                foreach (var value in step.ScriptValues()) text.Append(value.Key).Append(" = ").Append(value.Value).Append('\n');
                text.Append(step.Script);
                break;
            default:
                text.Append(step.Target);
                if (!string.IsNullOrWhiteSpace(step.Arguments)) text.Append('\n').Append(Strings.Format("ImportReviewArguments", step.Arguments!));
                break;
        }
        var shown = Visible(text.ToString()).Trim('\n');
        return shown.Trim().Length == 0 ? Strings.Get("DescNone") : shown;
    }

    /// <summary>Line ends as \n, and characters that reorder or hide the text around them written out as codes.</summary>
    private static string Visible(string text)
    {
        var shown = new StringBuilder(text.Length);
        foreach (var c in text.Replace("\r\n", "\n").Replace('\r', '\n'))
        {
            var reorders = c == '\u061C' || c == '\u200E' || c == '\u200F' || c >= '\u202A' && c <= '\u202E' || c >= '\u2066' && c <= '\u2069';
            if (reorders || char.IsControl(c) && c != '\n' && c != '\t') shown.Append("[U+").Append(((int)c).ToString("X4")).Append(']');
            else shown.Append(c);
        }
        return shown.ToString();
    }
}
