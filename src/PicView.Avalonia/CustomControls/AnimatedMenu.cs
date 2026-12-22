using Avalonia;
using Avalonia.Controls;
using PicView.Core.DebugTools;
using R3;

namespace PicView.Avalonia.CustomControls;

public class AnimatedMenu : UserControl, IDisposable
{
    public static readonly AvaloniaProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<AnimatedMenu, bool>(nameof(IsOpen));

    private readonly IDisposable _disposable;

    public bool IsOpen
    {
        get => (bool)(GetValue(IsOpenProperty) ?? false);
        set => SetValue(IsOpenProperty, value);
    }
    
    protected AnimatedMenu()
    {
        _disposable = this.GetObservable(IsOpenProperty).ToObservable()
            .Skip(1)
            .Subscribe(isOpen => IsVisible = isOpen,
                DebugHelper.LogError(nameof(AnimatedMenu), nameof(IsOpenProperty)));
    }
    
    public virtual void Dispose()
    {
        _disposable.Dispose();
        GC.SuppressFinalize(this);
    }
}
