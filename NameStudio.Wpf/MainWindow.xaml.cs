using System.Windows;
using NameStudio.Wpf.ViewModels;
namespace NameStudio.Wpf;
public partial class MainWindow:Window
{
 public MainWindow(MainViewModel vm)
 {
  InitializeComponent();DataContext=vm;
  Loaded+=async (_,_)=>await vm.InitializeAsync();
 }
}
