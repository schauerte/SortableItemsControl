using System.Collections.ObjectModel;
using Avalonia.Controls;

namespace AvaloniaApplication1.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    
     public ObservableCollection<string> Values { get; set; }=
     [
         "Entry A",
         "Entry B",
         "Entry C",
         "Entry D",
         "Entry E",
         "Entry F",
         "Entry G",
         "Entry Honigkuchen"
     ];
}