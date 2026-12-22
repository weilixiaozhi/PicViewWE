using Avalonia.Threading;
using PicView.Avalonia.ImageTransformations;
using PicView.Core.Keybindings;
using PicView.Core.ViewModels;

namespace PicView.Avalonia.Input;

/// <summary>
/// Zooms the image viewer of the active tab for the Actions of the same name.
/// </summary>
/// <remarks>The viewer is UI-bound, but an Action can arrive on any thread, so these run on the UI thread, inline when
/// they are already on it.</remarks>
public static class ViewerActions
{
    // The expanded gallery covers the image, and scrolling shows it at its fitted width, so neither is zoomed
    public static ValueTask ZoomIn(MainWindowViewModel vm) =>
        CannotZoom(vm, Actions.ZoomIn) ? ValueTask.CompletedTask : OnUiThread(vm, ZoomInOf);

    public static ValueTask ZoomOut(MainWindowViewModel vm) =>
        CannotZoom(vm, Actions.ZoomOut) ? ValueTask.CompletedTask : OnUiThread(vm, ZoomOutOf);

    private static bool CannotZoom(MainWindowViewModel vm, string action) =>
        !vm.Availability.Allows(action);

    internal static void ZoomIn(IZoomScrollTarget? target) => target?.ZoomIn();

    internal static void ZoomOut(IZoomScrollTarget? target) => target?.ZoomOut();

    // Cached once, so running an Action on the UI thread allocates nothing
    private static readonly Action<IZoomScrollTarget> ZoomInOf = ZoomIn;
    private static readonly Action<IZoomScrollTarget> ZoomOutOf = ZoomOut;

    private static ValueTask OnUiThread(MainWindowViewModel vm, Action<IZoomScrollTarget> action)
    {
        if (vm.WindowTabs.ActiveTab.CurrentValue.CurrentView.Value is not IZoomScrollTarget target)
        {
            return ValueTask.CompletedTask;
        }

        if (!Dispatcher.UIThread.CheckAccess())
        {
            return new ValueTask(Dispatcher.UIThread.InvokeAsync(() => action(target)).GetTask());
        }

        action(target);
        return ValueTask.CompletedTask;
    }
}
