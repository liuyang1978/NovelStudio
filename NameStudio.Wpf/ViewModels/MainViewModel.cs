using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NameStudio.Core.Entities;
using NameStudio.Core.Enums;
using NameStudio.Core.Interfaces;
using NameStudio.Core.Models;
using NameStudio.Infrastructure.Database;
namespace NameStudio.Wpf.ViewModels;
public partial class MainViewModel(INameGenerator generator, IPersonRepository repository):ObservableObject
{
 public IReadOnlyList<NameCulture> Cultures=>generator.Cultures;
 public Gender[] Genders=>Enum.GetValues<Gender>();
 public ObservableCollection<Person> Generated {get;}=[];
 public ObservableCollection<Person> People {get;}=[];
 [ObservableProperty] private NameCulture? culture;
 [ObservableProperty] private Gender gender;
 [ObservableProperty] private string city="";
 [ObservableProperty] private int historicalYear=1650;
 [ObservableProperty] private int age=25;
 [ObservableProperty] private int count=5;
 [ObservableProperty] private string keyword="";
 [ObservableProperty] private string status="就绪";
 [ObservableProperty] private Person? selectedPerson;
 [ObservableProperty] private bool busy;
 private Guid WorldId=>DatabaseInitializer.DefaultWorldId;
 public async Task InitializeAsync(){Culture=Cultures.FirstOrDefault();await SearchAsync();}
 [RelayCommand]
 private void Generate()
 {
  if(Busy)return;
  try
  {
   var result=generator.Generate(new NameGenerationRequest{WorldId=WorldId,CultureCode=Culture?.CultureCode??"",City=City,Gender=Gender,HistoricalYear=HistoricalYear,Age=Age,Count=Count});
   Generated.Clear();foreach(var p in result)Generated.Add(p);
   Status=$"已生成 {Generated.Count} 人";
  }
  catch(Exception ex){Status=ex.Message;}
 }
 [RelayCommand]
 private async Task SaveGeneratedAsync()
 {
  if(Busy)return;
  Busy=true;
  try
  {
   foreach(var p in Generated.ToArray()){await repository.SaveAsync(p);Generated.Remove(p);}
   await RefreshAsync();Status="生成结果已保存";
  }
  catch(Exception ex){Status="保存失败："+ex.Message;}
  finally{Busy=false;}
 }
 [RelayCommand]
 private async Task SearchAsync()
 {
  if(Busy)return;
  Busy=true;
  try{await RefreshAsync();Status=$"找到 {People.Count} 人";}
  catch(Exception ex){Status=ex.Message;}
  finally{Busy=false;}
 }
 private async Task RefreshAsync()
 {
  var result=await repository.SearchAsync(WorldId,Keyword);
  People.Clear();foreach(var p in result)People.Add(p);
 }
 [RelayCommand]
 private async Task SavePersonAsync()
 {
  if(Busy||SelectedPerson is not Person p)return;
  Busy=true;
  try{await repository.SaveAsync(p);await RefreshAsync();Status="人物已更新";}
  catch(Exception ex){Status=ex.Message;}
  finally{Busy=false;}
 }
 [RelayCommand]
 private async Task DeletePersonAsync()
 {
  if(Busy||SelectedPerson is not Person p)return;
  if(MessageBox.Show($"删除 {p.ChineseName} 及其关联关系？","确认删除",MessageBoxButton.YesNo,MessageBoxImage.Warning)!=MessageBoxResult.Yes)return;
  Busy=true;
  try{await repository.DeleteAsync(p.Id);await RefreshAsync();Status="人物已删除";}
  catch(Exception ex){Status=ex.Message;}
  finally{Busy=false;}
 }
}
