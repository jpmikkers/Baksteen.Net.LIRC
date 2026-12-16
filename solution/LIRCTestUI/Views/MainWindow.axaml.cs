namespace LIRCTestUI.Views;

using System.Linq;
using Avalonia.Controls;
using Avalonia.VisualTree;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public void ScrollRelatedButtonIntoView(object vmObject)
    {
        foreach (var sv in this.GetVisualDescendants()
            .OfType<Button>()
            .Where(x => x.DataContext == vmObject))
        {
            var itemsControl = sv.GetVisualAncestors().OfType<ItemsControl>().FirstOrDefault();
            itemsControl?.ScrollIntoView(vmObject);
        }
    }
}