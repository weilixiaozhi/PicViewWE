using Avalonia;
using PicView.Avalonia.Input;
using PicView.Core.ImageDecoding;
using PicView.Core.IPlatform;
using PicView.Core.Models;
using PicView.Core.ViewModels;
using R3;

namespace PicView.Tests.Input;

// Its fixture shows files in a tab, which records them in the app-wide File History
[Collection("Sequential")]
public class ViewerActionsTests
{
    [Fact]
    public void ZoomIn_CallsZoomIn()
    {
        var viewer = new RecordingViewer();

        ViewerActions.ZoomIn(viewer);

        Assert.Equal(["ZoomIn"], viewer.Calls);
    }

    [Fact]
    public void ZoomOut_CallsZoomOut()
    {
        var viewer = new RecordingViewer();

        ViewerActions.ZoomOut(viewer);

        Assert.Equal(["ZoomOut"], viewer.Calls);
    }

    [Fact]
    public void AnyAction_NoViewer_DoesNothingAndDoesNotThrow()
    {
        IZoomScrollTarget? none = null;

        ViewerActions.ZoomIn(none);
        ViewerActions.ZoomOut(none);
    }

    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Zoom_ZoomsTheActiveTabsViewer(bool zoomIn)
    {
        var (vm, viewer) = WindowShowing();

        await (zoomIn ? ViewerActions.ZoomIn(vm) : ViewerActions.ZoomOut(vm));

        Assert.Equal([zoomIn ? "ZoomIn" : "ZoomOut"], viewer.Calls);
    }

    private static (MainWindowViewModel Vm, RecordingViewer Viewer) WindowShowing()
    {
        SetDefaults();
        var vm = new MainWindowViewModel(null!, null!, null!, null!);
        var viewer = new RecordingViewer();
        var tab = vm.WindowTabs.ActiveTab.CurrentValue;
        // Zoom needs a shown image (ADR-0054)
        tab.Display(new ImageModel
        {
            FileInfo = new FileInfo("a.jpg"), Image = new object(), ImageType = ImageType.Bitmap
        });
        tab.SetViews(new FakeViews(viewer));
        return (vm, viewer);
    }

    private sealed class FakeViews(object view) : ITabViews
    {
        public IReadOnlyBindableReactiveProperty<object?> View { get; } = new BindableReactiveProperty<object?>(view);

        public void Dispose() { }
    }

    private sealed class RecordingViewer : IZoomScrollTarget
    {
        public List<string> Calls { get; } = [];

        public void ZoomIn() => Calls.Add("ZoomIn");

        public void ZoomOut() => Calls.Add("ZoomOut");

        public void ZoomAt(bool zoomIn, Point pointer)
        {
        }
    }
}
