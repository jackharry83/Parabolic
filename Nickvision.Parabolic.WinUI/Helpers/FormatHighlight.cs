using Microsoft.UI.Xaml;

namespace Nickvision.Parabolic.WinUI.Helpers;

public static class FormatHighlight
{
    public static Visibility Best(string label) => label.StartsWith('★') ? Visibility.Visible : Visibility.Collapsed;

    public static Visibility Normal(string label) => label.StartsWith('★') ? Visibility.Collapsed : Visibility.Visible;
}
