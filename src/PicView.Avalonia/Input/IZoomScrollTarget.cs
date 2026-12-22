using Avalonia;

namespace PicView.Avalonia.Input;

/// <summary>
/// What the mouse wheel zooms in a window: its image viewer.
/// </summary>
public interface IZoomScrollTarget
{
    void ZoomIn();

    void ZoomOut();

    /// <summary>
    /// Zooms in or out towards <paramref name="pointer"/>, in the viewer's zoom control's coordinates.
    /// </summary>
    void ZoomAt(bool zoomIn, Point pointer);
}
