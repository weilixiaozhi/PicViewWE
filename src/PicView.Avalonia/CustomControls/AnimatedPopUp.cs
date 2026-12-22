using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using PicView.Core.ViewModels;

namespace PicView.Avalonia.CustomControls;

[TemplatePart("PART_Overlay", typeof(Panel))]
[TemplatePart("PART_Border", typeof(Border))]
public class AnimatedPopUp : ContentControl
{
    public static readonly AvaloniaProperty<bool> ClickingOutsideClosesProperty =
        AvaloniaProperty.Register<AnimatedPopUp, bool>(nameof(ClickingOutsideCloses));

    private Border? _partBorder;
    private Panel? _partOverlay;

    protected AnimatedPopUp()
    {
        Loaded += delegate { _ = AnimatedOpening(); };
    }

    public bool ClickingOutsideCloses
    {
        get => (bool)GetValue(ClickingOutsideClosesProperty)!;
        set => SetValue(ClickingOutsideClosesProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(AnimatedPopUp);

    /// <summary>
    /// Runs the pop-up's default action, which <see cref="Input.ContextualActionHandler.Confirm"/> means in a dialog.
    /// </summary>
    /// <returns><c>false</c> when the pop-up has no default action.</returns>
    public virtual ValueTask<bool> ConfirmAsync() => ValueTask.FromResult(false);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _partOverlay = e.NameScope.Find<Panel>("PART_Overlay");
        _partBorder = e.NameScope.Find<Border>("PART_Border");

        _partOverlay?.Opacity = 0;
        _partBorder?.Opacity = 0;

        if (_partOverlay != null)
        {
            _partOverlay.PointerPressed += async (_, _) => await OnOverlayPointerPressed().ConfigureAwait(false);
        }
    }

    private async Task OnOverlayPointerPressed()
    {
        if (!ClickingOutsideCloses)
        {
            return;
        }

        if (_partBorder is { IsPointerOver: false })
        {
            await AnimatedClosing().ConfigureAwait(false);
        }
    }

    public Task AnimatedOpening()
    {
        if (TopLevel.GetTopLevel(this) is not MainWindow mainWindow)
        {
            return Task.CompletedTask;
        }
        
        // A dialog replaces the drop-down menu
        if (mainWindow.DataContext is MainWindowViewModel vm)
        {
            vm.TopTitlebarViewModel.CloseDropDownMenu();
        }

        IsHitTestVisible = true;
        IsVisible = true;
        if (_partOverlay is not null)
        {
            _partOverlay.Opacity = 1;
        }
        if (_partBorder is not null)
        {
            _partBorder.Opacity = 1;
            _partBorder.RenderTransform = null;
        }
        return Task.CompletedTask;
    }

    public Task AnimatedClosing(bool remove = true)
    {
        MainWindow mainWindow;
        if (TopLevel.GetTopLevel(this) is MainWindow topLevelMainWindow)
        {
            mainWindow = topLevelMainWindow;
        }
        else
        {
            if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime
                {
                    MainWindow: MainWindow desktopMainWindow
                })
            {
                return Task.CompletedTask;
            }
            mainWindow = desktopMainWindow;
        }
        
        if (remove)
        {
            mainWindow.UIHelper.GetMainView.MainPanel.Children.Remove(this);
        }
        else
        {
            IsHitTestVisible = false;
            IsVisible = false;
        }
        return Task.CompletedTask;
    }
}
