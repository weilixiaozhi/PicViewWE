using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace PicView.Avalonia.UI;

/// <summary>
///     Shows or hides a button (or button group) based on pointer proximity, with no fade animation.
/// </summary>
public class HoverFadeButtonHandler : IDisposable
{
    private readonly Control? _childButton;
    private readonly Control _mainButton;
    private readonly Control? _trackingArea;
    private bool _isInZone;

    /// <summary>
    ///     Initializes the hover show/hide logic for a button or button group.
    /// </summary>
    /// <param name="mainButton">The main button or parent control.</param>
    /// <param name="childButton">Optional child button (e.g., an icon inside the button).</param>
    public HoverFadeButtonHandler(Control mainButton, Control? childButton = null)
    {
        _mainButton = mainButton ?? throw new ArgumentNullException(nameof(mainButton));
        _childButton = childButton;

        AttachEvents();
    }

    /// <summary>
    ///     Initializes the hover show/hide logic where the pointer proximity zone is the bounds of
    ///     <paramref name="mainButton" />, tracked through pointer movement on <paramref name="trackingArea" />.
    ///     This lets <paramref name="mainButton" /> have no hit-testable background, so its empty area doesn't take
    ///     presses (such as panning) from the controls beneath it.
    /// </summary>
    /// <param name="mainButton">The control whose bounds are the proximity zone, and which is shown or hidden.</param>
    /// <param name="childButton">Optional child button (e.g., an icon inside the button).</param>
    /// <param name="trackingArea">An ancestor whose pointer movement is tracked.</param>
    public HoverFadeButtonHandler(Control mainButton, Control? childButton, Control trackingArea)
    {
        _mainButton = mainButton ?? throw new ArgumentNullException(nameof(mainButton));
        _childButton = childButton;
        _trackingArea = trackingArea ?? throw new ArgumentNullException(nameof(trackingArea));

        _trackingArea.AddHandler(InputElement.PointerMovedEvent, OnTrackingAreaPointerMoved,
            RoutingStrategies.Tunnel, handledEventsToo: true);
        _trackingArea.AddHandler(InputElement.PointerExitedEvent, OnTrackingAreaPointerExited,
            RoutingStrategies.Direct, handledEventsToo: true);
    }

    private void OnTrackingAreaPointerMoved(object? sender, PointerEventArgs e)
    {
        // A control that is not hit-testable (e.g., the hover bar with its fade buttons off) isn't shown, as before
        var isInZone = _mainButton.IsEffectivelyVisible && _mainButton.IsHitTestVisible &&
                       new Rect(_mainButton.Bounds.Size).Contains(e.GetPosition(_mainButton));
        if (isInZone == _isInZone)
        {
            return;
        }

        _isInZone = isInZone;
        if (isInZone)
        {
            OnPointerEntered(sender, e);
        }
        else
        {
            SetOpacity(0);
        }
    }

    private void OnTrackingAreaPointerExited(object? sender, PointerEventArgs e)
    {
        if (!_isInZone)
        {
            return;
        }

        _isInZone = false;
        SetOpacity(0);
    }

    private void AttachEvents()
    {
        _mainButton.PointerEntered += OnPointerEntered;
        _mainButton.PointerExited += OnPointerExited;
        if (_childButton == null)
        {
            return;
        }

        _childButton.PointerEntered += OnPointerEntered;
        _childButton.PointerExited += OnPointerExited;
    }

    private void OnPointerEntered(object? sender, PointerEventArgs e)
    {
        SetOpacity(ShouldShowButton() ? 1 : 0);
    }

    private void OnPointerExited(object? sender, PointerEventArgs e)
    {
        if (!IsPointerOver())
        {
            SetOpacity(0);
        }
    }

    private static bool ShouldShowButton() => Settings.UIProperties.ShowAltInterfaceButtons;

    /// <summary>
    ///     Checks if the pointer is over the main button or the child button.
    /// </summary>
    private bool IsPointerOver()
    {
        if (_mainButton?.IsPointerOver == true)
        {
            return true;
        }

        return _childButton?.IsPointerOver == true;
    }

    private void SetOpacity(double opacity)
    {
        _mainButton.Opacity = opacity;
        _childButton?.Opacity = opacity;
    }

    public void Dispose()
    {
        if (_trackingArea != null)
        {
            _trackingArea.RemoveHandler(InputElement.PointerMovedEvent, OnTrackingAreaPointerMoved);
            _trackingArea.RemoveHandler(InputElement.PointerExitedEvent, OnTrackingAreaPointerExited);
        }

        _mainButton.PointerEntered -= OnPointerEntered;
        _mainButton.PointerExited -= OnPointerExited;

        if (_childButton != null)
        {
            _childButton.PointerEntered -= OnPointerEntered;
            _childButton.PointerExited -= OnPointerExited;
        }

        GC.SuppressFinalize(this);
    }
}
