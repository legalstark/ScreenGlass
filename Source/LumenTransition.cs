using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace ScreenGlass;

internal static class LumenTransition
{
    private static readonly Duration Duration = new(TimeSpan.FromMilliseconds(700));
    private static readonly SineEase Ease = new() { EasingMode = EasingMode.EaseInOut };

    // Read the animated values currently on screen, including during a reversal.
    internal static ResourceDictionary FromCurrent(ResourceDictionary current, ResourceDictionary destination)
    {
        var frame = new ResourceDictionary();
        foreach (object key in destination.Keys)
        {
            object end = destination[key];
            frame[key] = Blend(current[key], end);
        }
        return frame;
    }

    private static object Blend(object current, object end)
    {
        switch (end)
        {
            case SolidColorBrush color:
                var brush = color.Clone();
                Fade(brush, SolidColorBrush.ColorProperty, ((SolidColorBrush)current).Color);
                return brush;
            case GradientBrush gradient:
                var ramp = gradient.Clone();
                var previous = ((GradientBrush)current).GradientStops;
                for (int i = 0; i < ramp.GradientStops.Count; i++)
                    Fade(ramp.GradientStops[i], GradientStop.ColorProperty, previous[i].Color);
                return ramp;
            case DropShadowEffect shadow:
                var glow = shadow.Clone();
                Fade(glow, DropShadowEffect.ColorProperty, ((DropShadowEffect)current).Color);
                return glow;
            case TranslateTransform offset:
                double x = ((TranslateTransform)current).X;
                var slide = new TranslateTransform(x, 0);
                slide.BeginAnimation(TranslateTransform.XProperty,
                    new DoubleAnimation(x, offset.X, Duration) { EasingFunction = Ease });
                return slide;
            default:
                return end;
        }
    }

    private static void Fade(Animatable item, DependencyProperty property, Color from)
    {
        var to = (Color)item.GetValue(property);
        item.SetValue(property, from);
        item.BeginAnimation(property, new ColorAnimation(from, to, Duration) { EasingFunction = Ease });
    }
}
