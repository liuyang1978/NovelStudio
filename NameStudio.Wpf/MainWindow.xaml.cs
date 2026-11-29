using System.Windows;
using System.ComponentModel;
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
 protected override void OnClosing(CancelEventArgs e)
 {
  base.OnClosing(e);
  if(e.Cancel)return;
  if(vm.Busy)
  {
   e.Cancel=true;
   MessageBox.Show(this,"正在处理数据，请等待操作完成后再退出。","提示",MessageBoxButton.OK,MessageBoxImage.Information);
   return;
  }
  var message=vm.Generated.Count>0||vm.FamilyPreview.Count>0
   ?"存在未保存的生成结果，退出后将丢失。确定退出 NameStudio 吗？"
   :"确定退出 NameStudio 吗？";
  e.Cancel=MessageBox.Show(this,message,"退出确认",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes;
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
