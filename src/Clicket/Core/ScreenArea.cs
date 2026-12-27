using System;

namespace Clicket.Core;

/// <summary>A rectangle of the screen in physical pixels; left and top are negative on monitors left of or above the main one.</summary>
public readonly struct ScreenArea : IEquatable<ScreenArea>
{
    public ScreenArea(int left, int top, int width, int height)
    {
        Left = left;
        Top = top;
        Width = width;
        Height = height;
    }

    public int Left { get; }
    public int Top { get; }
    public int Width { get; }
    public int Height { get; }

    public bool IsEmpty => Width <= 0 || Height <= 0;

    /// <summary>The part both rectangles share; empty when they do not touch.</summary>
    public ScreenArea Intersect(ScreenArea other)
    {
        if (IsEmpty || other.IsEmpty) return default;
        var left = Math.Max(Left, other.Left);
        var top = Math.Max(Top, other.Top);
        var right = Math.Min((long)Left + Width, (long)other.Left + other.Width);
        var bottom = Math.Min((long)Top + Height, (long)other.Top + other.Height);
        return right <= left || bottom <= top ? default : new ScreenArea(left, top, (int)(right - left), (int)(bottom - top));
    }

    public bool Equals(ScreenArea other) => Left == other.Left && Top == other.Top && Width == other.Width && Height == other.Height;
    public override bool Equals(object? obj) => obj is ScreenArea other && Equals(other);
    public override int GetHashCode() => unchecked(((Left * 397 ^ Top) * 397 ^ Width) * 397 ^ Height);
}
