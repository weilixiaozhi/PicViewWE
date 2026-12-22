using PicView.Core.Sizing;

namespace PicView.Tests.Sizing;

public class ImageFitterTests
{
    private const int Precision = 6;

    private static readonly ScreenSize Screen = new()
    {
        Width = 1920,
        Height = 1080,
        WorkingAreaWidth = 1920,
        WorkingAreaHeight = 1040,
        Scaling = 1
    };

    // Titlebar (30 + 2) on top and the bottom bar below, no docked gallery
    private static readonly ReservedSpace Bars = new(Top: 32, Bottom: 26, GalleryWidth: 0, GalleryHeight: 0);

    private static FitInput Input(double width, double height, FitMode mode = FitMode.AutoFit) => new()
    {
        ImageWidth = width,
        ImageHeight = height,
        Mode = mode,
        Screen = Screen,
        ScreenMargin = 15,
        ReservedSpace = Bars
    };

    private static Fit Fit(FitInput input) => ImageFitter.Fit(input);

    private static void AssertSizes(Fit fit, double windowWidth, double windowHeight, double width, double height)
    {
        Assert.Equal(windowWidth, fit.WindowWidth, Precision);
        Assert.Equal(windowHeight, fit.WindowHeight, Precision);
        Assert.Equal(width, fit.Width, Precision);
        Assert.Equal(height, fit.Height, Precision);
    }

    #region Single image

    [Fact]
    public void Fit_ImageSmallerThanAvailableArea_ShowsAtNativeSize()
    {
        var fit = Fit(Input(1000, 500));

        // Window adds the 32 + 26 of the bars below and above the image
        AssertSizes(fit, 1000, 558, 1000, 500);
        Assert.Equal(1, fit.Scale, Precision);
        Assert.True(double.IsNaN(fit.ScrollViewerWidth));
        Assert.True(double.IsNaN(fit.ScrollViewerHeight));
    }

    [Fact]
    public void Fit_ImageLargerThanAvailableArea_ShrinksToWorkAreaMinusMarginAndBars()
    {
        // Available area: 1920 - 15 wide, 1040 - 15 - 58 high; width is the tighter limit
        var fit = Fit(Input(4000, 2000));

        AssertSizes(fit, 1905, 1010.5, 1905, 952.5);
        Assert.Equal(0.47625, fit.Scale, Precision);
    }

    [Fact]
    public void Fit_ZoomToFit_ScalesSmallImageUpToAvailableHeight()
    {
        var fit = Fit(Input(400, 300) with { ZoomToFit = true });

        AssertSizes(fit, 1289.333333, 1025, 1289.333333, 967);
    }

    [Fact]
    public void Fit_TinyImage_WindowKeepsMinimumSize()
    {
        var fit = Fit(Input(100, 50));

        AssertSizes(fit, SizeDefaults.WindowMinSize, SizeDefaults.WindowMinSize, 100, 50);
    }

    [Fact]
    public void Fit_FixedWindow_FitsInsideCurrentContentSize()
    {
        var fit = Fit(Input(4000, 2000, FitMode.FixedWindow) with
        {
            WindowContentWidth = 800,
            WindowContentHeight = 600
        });

        AssertSizes(fit, 800, 458, 800, 400);
    }

    [Fact]
    public void Fit_FixedWindowWithDockedGallery_LeavesRoomForGallery()
    {
        var fit = Fit(Input(4000, 2000, FitMode.FixedWindow) with
        {
            WindowContentWidth = 800,
            WindowContentHeight = 600,
            ReservedSpace = Bars with { GalleryWidth = 100 }
        });

        AssertSizes(fit, 800, 408, 700, 350);
    }

    [Fact]
    public void Fit_Fullscreen_FillsWholeScreenIgnoringBars()
    {
        var fit = Fit(Input(4000, 2000, FitMode.Fullscreen));

        AssertSizes(fit, 1920, 1018, 1920, 960);
    }

    [Fact]
    public void Fit_OneQuarterTurn_SwapsWindowWidthAndHeight()
    {
        // Shown 2000 wide and 4000 high, so the available height is the limit
        var fit = Fit(Input(4000, 2000) with { QuarterTurns = 1 });

        AssertSizes(fit, 483.5, 1025, 967, 483.5);
    }

    [Fact]
    public void Fit_QuarterTurnOfTallImage_FillsAvailableWidth()
    {
        // Shown 3000 wide and 1000 high, so it shrinks to 1905 wide and 635 high
        var fit = Fit(Input(1000, 3000) with { QuarterTurns = 1 });

        AssertSizes(fit, 1905, 693, 635, 1905);
        Assert.Equal(0.635, fit.Scale, Precision);
    }

    [Theory]
    [InlineData(0, 500)]
    [InlineData(500, 0)]
    public void Fit_NoPixelSize_ReturnsEmptyFit(double width, double height)
    {
        var fit = Fit(Input(width, height));

        Assert.Equal(default, fit);
    }

    #endregion

    #region Side by side

    private static FitInput Pair(double width, double height, double secondWidth, double secondHeight,
        FitMode mode = FitMode.AutoFit) =>
        Input(width, height, mode) with { SecondImageWidth = secondWidth, SecondImageHeight = secondHeight };

    [Fact]
    public void Fit_PairOfDifferentHeights_ScalesBothToTheTallerHeight()
    {
        // 1000x500 is scaled to 2000x1000 to match, so the pair is 3000x1000
        var fit = Fit(Pair(1000, 500, 1000, 1000));

        AssertSizes(fit, 1905, 693, 1905, 635);
    }

    [Fact]
    public void Fit_PairWithoutZoomToFit_ShowsAtNativeSize()
    {
        var fit = Fit(Pair(1000, 500, 500, 500));

        AssertSizes(fit, 1500, 558, 1500, 500);
        Assert.Equal(1, fit.Scale, Precision);
    }

    [Fact]
    public void Fit_PairWithZoomToFit_ScalesUpToAvailableWidth()
    {
        var fit = Fit(Pair(1000, 500, 500, 500) with { ZoomToFit = true });

        AssertSizes(fit, 1905, 693, 1905, 635);
        Assert.Equal(1.27, fit.Scale, Precision);
    }

    [Fact]
    public void Fit_PairInFixedWindowWithDockedGallery_LeavesRoomForGallery()
    {
        var fit = Fit(Pair(1000, 500, 500, 500, FitMode.FixedWindow) with
        {
            WindowContentWidth = 800,
            WindowContentHeight = 600,
            ReservedSpace = Bars with { GalleryWidth = 100 }
        });

        AssertSizes(fit, 800, SizeDefaults.WindowMinSize, 700, 233.333333);
    }

    [Fact]
    public void Fit_SmallPair_WindowKeepsMinimumSize()
    {
        var fit = Fit(Pair(100, 100, 100, 100, FitMode.FixedWindow) with
        {
            WindowContentWidth = 200,
            WindowContentHeight = 200
        });

        AssertSizes(fit, SizeDefaults.WindowMinSize, SizeDefaults.WindowMinSize, 200, 100);
    }

    [Fact]
    public void Fit_PairInFullscreen_FillsWholeScreen()
    {
        var fit = Fit(Pair(2000, 1000, 2000, 1000, FitMode.Fullscreen) with
        {
            WindowContentWidth = 1000,
            WindowContentHeight = 800
        });

        AssertSizes(fit, 1920, 538, 1920, 480);
    }

    [Fact]
    public void Fit_PairWithQuarterTurn_SwapsWindowWidthAndHeight()
    {
        // The 1500x500 pair is shown 500 wide and 1500 high, so the available height is the limit
        var fit = Fit(Pair(1000, 500, 500, 500) with { QuarterTurns = 1 });

        AssertSizes(fit, 322.333333, 1025, 967, 322.333333);
    }

    #endregion

    [Fact]
    public void WindowAvailableArea_TakesTheReservedSpaceFromTheWindow()
    {
        var (width, height) = ImageFitter.WindowAvailableArea(800, 600, Bars with { GalleryWidth = 100 });

        Assert.Equal(700, width);
        Assert.Equal(600 - 32 - 26, height);
    }

    #region Zoom Resizes Window (ADR-0047)

    [Fact]
    public void Fit_WindowZoomFactor_WindowWrapsTheZoomedImage()
    {
        var fit = Fit(Input(400, 400) with { WindowZoomFactor = 2 });

        // The image keeps its fitted size and Fit Scale; the window and the area it is shown in take the zoomed size
        AssertSizes(fit, 800, 858, 400, 400);
        Assert.Equal(1, fit.Scale, Precision);
        Assert.Equal(800, fit.ViewportWidth, Precision);
        Assert.Equal(800, fit.ViewportHeight, Precision);
    }

    [Fact]
    public void Fit_WindowZoomFactorPastTheAvailableArea_WindowStopsThere()
    {
        // Available area: 1905 wide, 1040 - 15 - 58 = 967 high
        var fit = Fit(Input(1000, 500) with { WindowZoomFactor = 3 });

        AssertSizes(fit, 1905, 1025, 1000, 500);
        Assert.Equal(1905, fit.ViewportWidth, Precision);
        Assert.Equal(967, fit.ViewportHeight, Precision);
    }

    [Fact]
    public void Fit_WindowZoomFactor_GrowthLimitIsWhereBothSidesFillTheAvailableArea()
    {
        var fit = Fit(Input(1000, 500) with { WindowZoomFactor = 1 });

        // The width is full at 1.905, the height at 1.934
        Assert.Equal(967 / 500d, fit.WindowGrowthLimit, Precision);
    }

    [Fact]
    public void Fit_WindowZoomFactorBelowOne_WindowShrinksWithTheImage()
    {
        var fit = Fit(Input(1000, 800) with { WindowZoomFactor = 0.5 });

        AssertSizes(fit, 500, 458, 1000, 800);
        Assert.Equal(500, fit.ViewportWidth, Precision);
        Assert.Equal(400, fit.ViewportHeight, Precision);
    }

    [Fact]
    public void Fit_WindowZoomFactorBelowOne_WindowKeepsItsMinimumSize()
    {
        var fit = Fit(Input(400, 400) with { WindowZoomFactor = 0.25 });

        Assert.Equal(SizeDefaults.WindowMinSize, fit.WindowWidth);
        Assert.Equal(SizeDefaults.WindowMinSize, fit.WindowHeight);
        Assert.Equal(100, fit.ViewportWidth, Precision);
    }

    [Fact]
    public void Fit_WindowZoomFactorOnATurnedImage_ViewportIsBeforeTheTurn()
    {
        var fit = Fit(Input(400, 300) with { WindowZoomFactor = 2, QuarterTurns = 1 });

        // Shown 300 wide and 400 high, so the window is 600 by 800 plus the bars
        AssertSizes(fit, 600, 858, 400, 300);
        Assert.Equal(800, fit.ViewportWidth, Precision);
        Assert.Equal(600, fit.ViewportHeight, Precision);
    }

    [Fact]
    public void Fit_WindowZoomFactorOnAPair_WindowWrapsTheZoomedPair()
    {
        var fit = Fit(Input(400, 300) with
        {
            SecondImageWidth = 400, SecondImageHeight = 300, WindowZoomFactor = 1.5
        });

        AssertSizes(fit, 1200, 508, 800, 300);
    }

    [Theory]
    [InlineData(FitMode.FixedWindow)]
    [InlineData(FitMode.Fullscreen)]
    public void Fit_WindowZoomFactor_OnlyAutoFitFollowsIt(FitMode mode)
    {
        var input = Input(400, 300, mode) with
        {
            WindowContentWidth = 800, WindowContentHeight = 600
        };

        var fit = Fit(input with { WindowZoomFactor = 2 });

        Assert.Equal(Fit(input), fit);
        Assert.Equal(0, fit.ViewportWidth);
        Assert.Equal(0, fit.WindowGrowthLimit);
    }

    #endregion

    [Fact]
    public void StartUpMenuWindowSize_LargeScreen_IsItsOwnSize()
    {
        var (width, height) = ImageFitter.StartUpMenuWindowSize(new ScreenSize { Width = 1920, Height = 1080 });

        Assert.Equal(1000, width);
        Assert.Equal(470, height);
    }

    [Fact]
    public void StartUpMenuWindowSize_SmallScreen_ShrinksToSixtyPercentOfIt()
    {
        // 60% of 1280 is 768, which sets the scale
        var (width, height) = ImageFitter.StartUpMenuWindowSize(new ScreenSize { Width = 1280, Height = 1024 });

        Assert.Equal(768, width, 6);
        Assert.Equal(470 * 768 / 1000d, height, 6);
    }

    [Fact]
    public void StartUpMenuWindowSize_TinyScreen_KeepsTheMinimumSize()
    {
        var (width, height) = ImageFitter.StartUpMenuWindowSize(new ScreenSize { Width = 640, Height = 480 });

        Assert.Equal(384, width, 6);
        Assert.Equal(SizeDefaults.WindowMinSize, height);
    }
}
