using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace okno;

public partial class MainWindow : Window
{
    private static readonly IBrush[] HoverColors =
    [
        Brushes.HotPink,
        Brushes.Gold,
        Brushes.Cyan,
        Brushes.LightPink,
        Brushes.Violet,
        Brushes.DeepPink,
        Brushes.White
    ];

    private int _colorIndex;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        // Blokuj wszystkie klawisze - oznacz zdarzenie jako obsłużone
        e.Handled = true;
    }

    private void OnMuminPointerEntered(object? sender, PointerEventArgs e)
    {
        MuminText.Foreground = HoverColors[_colorIndex];
        _colorIndex = (_colorIndex + 1) % HoverColors.Length;
    }
}
