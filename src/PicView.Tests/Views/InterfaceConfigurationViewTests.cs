using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using PicView.Avalonia.CustomControls;
using PicView.Avalonia.Views.Config;
using PicView.Core.Models;
using PicView.Core.ViewModels;
using PicView.Tests.Config;

namespace PicView.Tests.Views;

/// <summary>
/// The interface rows of the Settings window. Every one is a checkbox whose text names the setting and never
/// changes: the tick shows the state, and it follows the Active Main Window's own setting.
/// </summary>
[Collection("Sequential")]
public class InterfaceConfigurationViewTests
{
    public InterfaceConfigurationViewTests()
    {
        SetDefaults();
    }

    // Review Focus 3
    [AvaloniaFact]
    public void InterfaceSettings_TextsStayTheSame_AndCheckboxesFollowTheActiveWindow_AndAClickTogglesIt()
    {
        Settings.UIProperties.ShowInterface = true;
        Settings.UIProperties.ShowBottomNavBar = true;
        Settings.UIProperties.ShowHoverNavigationBar = true;
        Settings.UIProperties.ShowAltInterfaceButtons = true;
        var core = new CoreViewModel(null, _ => new ImageModel(), StartedSettings.New());
        // As opening the Settings window does: the hover-buttons row runs that window's command
        using var settingsVm = new SettingsViewModel(core.Translation, core.GlobalSettings!);
        core.SettingsViewModel = settingsVm;
        var t = core.Translation;
        t.ShowBottomToolbar.Value = "top toolbar";
        t.ShowUI.Value = "interface";
        t.ShowFadeInButtonsOnHover.Value = "hover buttons";
        t.ShowHoverNavigationBar.Value = "hover bar";
        var a = new MainWindowViewModel(core, core.Translation, core.GlobalSettings!, core.GallerySettings);
        var b = new MainWindowViewModel(core, core.Translation, core.GlobalSettings!, core.GallerySettings);
        core.MainWindows.MainWindows.Add(a);
        core.MainWindows.MainWindows.Add(b);
        a.WindowSettings.ShowInterface.Value = false;
        a.WindowSettings.ShowBottomBar.Value = false;
        a.WindowSettings.ShowHoverBar.Value = false;
        core.MainWindows.ActiveWindow.Value = a;
        var view = new InterfaceConfigurationView { DataContext = core };
        var window = new Window { Width = 900, Height = 600, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var bottomBar = Row(view, "ShowBottomToolbarButton");
        var showInterface = Row(view, "ShowInterfaceToggleButton");
        var fadeButtons = Row(view, "ToggleFadeUIButton");
        var hoverBar = Row(view, "ToggleHoverButton");

        // The texts name the settings, so they do not change with them
        Assert.Equal("top toolbar", bottomBar.Text);
        Assert.Equal("interface", showInterface.Text);
        Assert.Equal("hover buttons", fadeButtons.Text);
        Assert.Equal("hover bar", hoverBar.Text);
        Assert.False(bottomBar.IsChecked);
        Assert.False(showInterface.IsChecked);
        Assert.False(hoverBar.IsChecked);
        Assert.True(fadeButtons.IsChecked);

        // A click writes the setting, and the text stays. Only the hover-buttons row writes on its own: the window
        // rows run an Action, which needs a window's ActionRunner, so their own writes are checked below
        Click(fadeButtons);
        Dispatcher.UIThread.RunJobs();
        Assert.False(Settings.UIProperties.ShowAltInterfaceButtons);
        Assert.False(fadeButtons.IsChecked);

        // The window rows show their window's setting, and follow it when it changes
        a.WindowSettings.ShowBottomBar.Value = true;
        a.WindowSettings.ShowInterface.Value = true;
        a.WindowSettings.ShowHoverBar.Value = true;
        Dispatcher.UIThread.RunJobs();
        Assert.True(bottomBar.IsChecked);
        Assert.True(showInterface.IsChecked);
        Assert.True(hoverBar.IsChecked);
        Assert.Equal("top toolbar", bottomBar.Text);

        // The other window keeps its own values, and the rows follow the Active Main Window
        b.WindowSettings.ShowBottomBar.Value = true;
        b.WindowSettings.ShowHoverBar.Value = false;
        core.MainWindows.ActiveWindow.Value = b;
        Dispatcher.UIThread.RunJobs();
        Assert.True(bottomBar.IsChecked);
        Assert.False(hoverBar.IsChecked);

        // What shows at once follows a change of the now active window
        b.WindowSettings.ShowBottomBar.Value = false;
        Dispatcher.UIThread.RunJobs();
        Assert.False(bottomBar.IsChecked);

        // A window stores its own settings when it closes, so the record still has what it started with
        Assert.True(Settings.UIProperties.ShowInterface);
        Assert.True(Settings.UIProperties.ShowBottomNavBar);
        Assert.True(Settings.UIProperties.ShowHoverNavigationBar);
        window.Close();
    }

    [AvaloniaFact]
    public void ActiveMainWindowClosesUnderTheView_CheckboxesFollowTheRemainingWindow_OrGoQuiet()
    {
        var core = new CoreViewModel(null, _ => new ImageModel(), StartedSettings.New());
        var t = core.Translation;
        t.ShowBottomToolbar.Value = "top toolbar";
        t.ShowHoverNavigationBar.Value = "hover bar";
        var a = new MainWindowViewModel(core, core.Translation, core.GlobalSettings!, core.GallerySettings);
        var b = new MainWindowViewModel(core, core.Translation, core.GlobalSettings!, core.GallerySettings);
        core.MainWindows.MainWindows.Add(a);
        core.MainWindows.MainWindows.Add(b);
        a.WindowSettings.ShowBottomBar.Value = false;
        a.WindowSettings.ShowHoverBar.Value = false;
        b.WindowSettings.ShowBottomBar.Value = true;
        b.WindowSettings.ShowHoverBar.Value = true;
        core.MainWindows.ActiveWindow.Value = a;
        var view = new InterfaceConfigurationView { DataContext = core };
        var window = new Window { Width = 900, Height = 600, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var bottomBar = Row(view, "ShowBottomToolbarButton");
        var hoverBar = Row(view, "ToggleHoverButton");
        Assert.False(bottomBar.IsChecked);

        // As CloseAsync does: the closing window's settings are disposed, and the Active Main Window re-pointed
        a.WindowSettings.Dispose();
        core.MainWindows.MainWindows.Remove(a);
        core.MainWindows.ActiveWindow.Value = b;
        Dispatcher.UIThread.RunJobs();

        Assert.True(bottomBar.IsChecked);
        Assert.True(hoverBar.IsChecked);
        Assert.Equal("top toolbar", bottomBar.Text);

        // The last one closes: nothing is active, and a click does nothing
        b.WindowSettings.Dispose();
        core.MainWindows.MainWindows.Remove(b);
        core.MainWindows.ActiveWindow.Value = null;
        Dispatcher.UIThread.RunJobs();
        foreach (var button in new[] { bottomBar, hoverBar })
        {
            var exception = Record.Exception(() => Click(button));
            Assert.Null(exception);
        }

        Dispatcher.UIThread.RunJobs();
        Assert.False(a.WindowSettings.ShowBottomBar.Value);
        Assert.False(a.WindowSettings.ShowHoverBar.Value);
        Assert.True(b.WindowSettings.ShowBottomBar.Value);
        Assert.True(b.WindowSettings.ShowHoverBar.Value);
        window.Close();
    }

    private static TextToggleButton Row(InterfaceConfigurationView view, string name) =>
        Assert.IsType<TextToggleButton>(view.FindControl<TextToggleButton>(name));

    private static void Click(ToggleButton button) =>
        button.Command?.Execute(button.CommandParameter);
}
