using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Clicket.Core;

namespace Clicket.Ui;

/// <summary>One line of what a macro would run; the first line of a step also names the step.</summary>
public sealed class ReviewRow
{
    public string? Header { get; set; }
    public Brush? Accent { get; set; }
    public string Text { get; set; } = "";
}

/// <summary>
/// Shown before importing a macro that runs programs: its name and the full text of every Command, Script and Open step.
/// Cancel has the focus and is the default button; Esc and a click outside cancel too.
/// </summary>
public partial class ImportReview : UserControl
{
    /// <summary>Longer lines are split over rows, so only what is on screen is ever laid out.</summary>
    private const int MaxRowLength = 2000;
    private TaskCompletionSource<bool>? _answer;

    public ImportReview() => InitializeComponent();

    /// <summary>True while a question waits for its answer; the window's own shortcuts are off then.</summary>
    public bool IsAsking => _answer != null;

    /// <summary>Completes with true only when the user chooses to import.</summary>
    public Task<bool> AskAsync(string name, List<ProgramStep> steps, bool animate = true)
    {
        _answer?.TrySetResult(false);
        var answer = _answer = new TaskCompletionSource<bool>();
        MacroName.Text = name.Length == 0 ? Strings.Get("NewMacroName") : name;
        Rows.ItemsSource = BuildRows(steps);
        BeginAnimation(OpacityProperty, null);
        Visibility = Visibility.Visible;
        if (animate && SystemParameters.ClientAreaAnimation)
        {
            var duration = Artwork.Token<Duration>("Motion.Slow");
            var ease = Artwork.Token<IEasingFunction>("Motion.Emphasized");
            BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, Artwork.Token<Duration>("Motion.Normal")));
            CardScale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.96, 1, duration) { EasingFunction = ease });
            CardScale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.96, 1, duration) { EasingFunction = ease });
        }
        UpdateLayout();
        CancelButton.Focus();
        return answer.Task;
    }

    public void Cancel() => Answer(false);

    private void Answer(bool import)
    {
        var answer = _answer;
        if (answer == null) return;
        _answer = null;
        Hide();
        answer.TrySetResult(import);
    }

    private void Hide()
    {
        if (!SystemParameters.ClientAreaAnimation)
        {
            Collapse();
            return;
        }
        var fade = new DoubleAnimation(0, Artwork.Token<Duration>("Motion.Fast"));
        fade.Completed += (s, e) =>
        {
            if (!IsAsking) Collapse(); // the next file may already be on screen
        };
        BeginAnimation(OpacityProperty, fade);
    }

    private void Collapse()
    {
        BeginAnimation(OpacityProperty, null);
        Visibility = Visibility.Collapsed;
        Rows.ItemsSource = null;
    }

    private static List<ReviewRow> BuildRows(List<ProgramStep> steps)
    {
        var rows = new List<ReviewRow>();
        foreach (var step in steps)
        {
            string? header = Strings.Format("ImportReviewStep", step.Index + 1, step.Title);
            var accent = Artwork.Token<Brush>("Brush.Cat." + StepFormatter.CategoryKey(step.Kind));
            foreach (var line in step.Text.Split('\n'))
            {
                var start = 0;
                do
                {
                    var length = Math.Min(MaxRowLength, line.Length - start);
                    if (start + length < line.Length && char.IsHighSurrogate(line[start + length - 1])) length--;
                    rows.Add(new ReviewRow { Header = header, Accent = accent, Text = line.Substring(start, length) });
                    header = null;
                    start += length;
                }
                while (start < line.Length);
            }
        }
        return rows;
    }

    private void OnImport(object sender, RoutedEventArgs e) => Answer(true);

    private void OnCancel(object sender, RoutedEventArgs e) => Answer(false);

    private void OnScrimClick(object sender, MouseButtonEventArgs e) => Answer(false);
}
