using System.Windows;
using NameStudio.Wpf.ViewModels;
using NameStudio.Core.Entities;
using NameStudio.Core.Enums;
namespace NameStudio.Wpf;
public partial class MainWindow:Window
{
 private readonly MainViewModel vm;
 public MainWindow(MainViewModel vm)
 {
  this.vm=vm;InitializeComponent();DataContext=vm;
  Loaded+=async (_,_)=>await vm.InitializeAsync();
  vm.WorldChanged+=()=>{FamilyTree.ClearGraph();RelationGraph.ClearGraph();};
  FamilyTree.PersonSelected+=ShowPerson;RelationGraph.PersonSelected+=ShowPerson;
 }
 private void ShowPerson(Person p)=>MessageBox.Show($"{p.GetDisplayName(vm.DisplayMode)}\n出生：{p.BirthYear}\n城市：{p.City}\n职业：{p.Occupation}\n{p.Remark}","人物详情");
 private async void ShowTree_Click(object sender,RoutedEventArgs e)=>await ShowAsync(true);
 private async void ShowGraph_Click(object sender,RoutedEventArgs e)=>await ShowAsync(false);
 private async Task ShowAsync(bool tree)
 {
  if(vm.Founder==null){vm.Status="请选择人物";return;}
  var id=vm.Founder.Id;
  try{var world=vm.ActiveWorld?.Id;var data=await vm.LoadGraphAsync();if(world!=vm.ActiveWorld?.Id)return;FamilyTree.DisplayMode=RelationGraph.DisplayMode=vm.DisplayMode;if(tree)FamilyTree.ShowTree(id,data.People,data.Edges,data.Labels);else RelationGraph.ShowGraph(id,data.People,data.Edges,data.Labels);vm.Status="图形已更新";}
  catch(Exception ex){vm.Status=ex.Message;}
 }
}
