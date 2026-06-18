using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Taskflow.App.Helpers;

/// <summary>
/// A <see cref="ContentControl"/> that plays a short fade-and-slide animation
/// whenever its content changes, giving page navigation a smooth transition.
/// </summary>
public class TransitioningContentControl : ContentControl
{
    private readonly TranslateTransform _transform = new();

    public TransitioningContentControl()
    {
        RenderTransform = _transform;
    }

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        if (newContent is null) return;

        var duration = TimeSpan.FromMilliseconds(220);

        BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, duration)
        {
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        });

        _transform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(14, 0, duration)
        {
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        });
    }
}
