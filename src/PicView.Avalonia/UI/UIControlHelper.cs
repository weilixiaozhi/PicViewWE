using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using PicView.Avalonia.CustomControls;
using PicView.Avalonia.Views.Main;
using PicView.Avalonia.Views.Menu;
using PicView.Avalonia.Views.UC;
using PicView.Core.ViewModels;
using DropDownMenu = PicView.Avalonia.Views.Menu.DropDownMenu;

namespace PicView.Avalonia.UI;

public class UIControlHelper
{
    public const double MenuWidth = 361;
    public const double FileMenuArrowCenter = 50;
    public const double SettingsMenuArrowCenter = 339;

    public MainWindow? GetMainWindow { get; private set; }
    public MainView? GetMainView { get; private set; }
    public DraggableTabControl? GetMainTabControl { get; private set; }
    public Control? GetTitlebar { get; private set; }
    public EditableTitlebar? GetEditableTitlebar { get; private set; }
    public BottomBar? GetBottomBar { get; private set; }
    public DropDownMenu? GetDropDownMenu { get; private set; }
    public ToolTipMessage? GetToolTipMessage { get; private set; }
    public FileMenu? GetFileMenu { get; private set; }
    public SettingsMenu? GetSettingsMenu { get; private set; }

    public void Initialize(MainWindow mainWindow)
    {
        GetMainWindow = mainWindow;
        GetMainView = mainWindow.SharedMainView;
        GetTitlebar = mainWindow.SharedTitleBar;
        GetEditableTitlebar = mainWindow.SharedTitleBar.FindControl<EditableTitlebar>("EditableTitlebar");
        GetBottomBar = mainWindow.SharedBottomBar;
        GetToolTipMessage = GetMainView?.MainPanel.FindControl<ToolTipMessage>("ToolTipMessage");
        GetMainTabControl = GetMainView.MainTabControl;
    }
    
    public void AddDropDownMenu(MainWindow mainWindow)
    {
        var dropDownMenu = new DropDownMenu(mainWindow)
        {
            Name = "DropDownMenu",
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(3, 0, 3, 0),
            IsVisible = false,
            HorizontalAlignment = HorizontalAlignment.Right,
            ZIndex = 9
        };
        GetMainView.MainPanel.Children.Add(dropDownMenu);
        GetDropDownMenu = dropDownMenu;
    }

    public void AddFileMenu(MainWindowViewModel vm)
    {
        var fileMenu = new FileMenu
        {
            Name = "FileMenu",
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalAlignment = HorizontalAlignment.Left,
            IsVisible = false,
            DataContext = vm,
            ZIndex = 9
        };
        GetMainView.MainPanel.Children.Add(fileMenu);
        GetFileMenu = fileMenu;
    }
    
    public void AddSettingsMenu(MainWindowViewModel vm)
    {
        var settingsMenu = new SettingsMenu
        {
            Name = "SettingsMenu",
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalAlignment = HorizontalAlignment.Left,
            IsVisible = false,
            DataContext = vm,
            ZIndex = 9
        };
        GetMainView.MainPanel.Children.Add(settingsMenu);
        GetSettingsMenu = settingsMenu;
    }

    /// <summary>
    ///     Places a toolbar popup under the button that opens it, with the popup's arrow pointing at the button's
    ///     center, kept inside the main panel.
    /// </summary>
    public void PlaceMenuUnderButton(Control? menu, Control? anchor, double arrowCenter)
    {
        if (menu is null || anchor is null || GetMainView is not { } mainView)
        {
            return;
        }

        if (anchor.TranslatePoint(new Point(anchor.Bounds.Width / 2, 0), mainView.MainPanel) is not { } point)
        {
            return;
        }

        var maxLeft = Math.Max(4, mainView.MainPanel.Bounds.Width - MenuWidth - 4);
        var left = Math.Clamp(point.X - arrowCenter, 4, maxLeft);
        menu.Margin = new Thickness(left, 0, 0, 0);
    }
}