using System.Windows;
using System.Windows.Controls;

namespace WpfGallery;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        DataContext = new GalleryViewModel();
        InitializeComponent();
    }

    private void UpdateExplicit(object sender, RoutedEventArgs e) =>
        ExplicitInput.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
}