using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using PicView.Avalonia.CustomControls;
using PicView.Avalonia.UI;
using PicView.Core.ViewModels;

namespace PicView.Avalonia.Views.UC.Buttons;
public partial class ClickArrowLeft : UserControl
{
    public ClickArrowLeft()
    {
        InitializeComponent();
        Loaded += delegate
        {
            ApplyHover();
            if (Application.Current.DataContext is not CoreViewModel)
            {
                return;
            }
            AddHandler(PointerPressedEvent, ManagePointerPressed, RoutingStrategies.Tunnel);
            PolyButton.Click += (_, _) =>
            {
                if (DataContext is not TabViewModel { ParentWindowContext: var vm })
                {
                    return;
                }

                vm.ClickedButton = ClickedButton.ClickArrowLeft;
                vm.TopTitlebarViewModel.CloseDropDownMenu();
                UIHelper.SetButtonInterval(PolyButton);
            };
            
            // The empty area around the button has no background, so it doesn't take presses (e.g., panning) from
            // the viewer beneath; the pointer is instead tracked over the parent to show the button nearby
            _ = Parent is Control parent
                ? new HoverFadeButtonHandler(this, PolyButton, parent)
                : new HoverFadeButtonHandler(this, PolyButton);
        };
    }
    
    private void ApplyHover()
    {
        PolyButton.PointerEntered += (_, _) => ArrowPolygon.Opacity = 1;
        PolyButton.PointerExited += (_, _) => ArrowPolygon.Opacity = 0.55;
    }

    private void ManagePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!PolyButton.IsPointerOver)
        {
            return;
        }
        
        if ( TopLevel.GetTopLevel(this) is not MainWindow mainWindow)
        {
            return;
        }
        var props = e.Properties;

        if (props.IsRightButtonPressed)
        {
            mainWindow.AddNavigationDialog();
        }
    }
}