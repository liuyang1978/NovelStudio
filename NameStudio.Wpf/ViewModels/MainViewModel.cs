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
public partial class MainViewModel(INameGenerator generator, IPersonRepository repository, NameStudio.Relationships.FamilyGenerator familyGenerator, IFamilyStore familyStore, NameStudio.Relationships.RelationshipService relationshipService, IRelationshipRepository relationshipRepository):ObservableObject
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
 public async Task InitializeAsync(){Culture=Cultures.FirstOrDefault();await SearchAsync();await LoadFamilyPeopleAsync();}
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
   await familyStore.SaveAsync(new FamilyPlan(Generated.ToArray(),Array.Empty<Relationship>()));Generated.Clear();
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

 public ObservableCollection<Person> FamilyPeople {get;}=[];
 public ObservableCollection<Person> FamilyPreview {get;}=[];
 public ObservableCollection<RelationshipType> RelationTypes {get;}=[];
 public ObservableCollection<RelationRow> RelatedPeople {get;}=[];
 public sealed record RelationRow(Guid Id,string Name,string Role);
 [ObservableProperty] private Person? founder;
 [ObservableProperty] private Person? relationTarget;
 [ObservableProperty] private RelationshipType? relationType;
 [ObservableProperty] private RelationRow? selectedRelation;
 [ObservableProperty] private int generations=2;
 [ObservableProperty] private int childrenPerFamily=2;
 [ObservableProperty] private bool generateSpouses=true;
 [ObservableProperty] private string familyKeyword="";
 [ObservableProperty] private string customRole="";
 [ObservableProperty] private string inverseRole="";
 private FamilyPlan? plan;
 partial void OnFounderChanged(Person? value){plan=null;FamilyPreview.Clear();RelatedPeople.Clear();}
 private async Task RunFamilyAsync(Func<Task> action)
 {
  if(Busy)return;Busy=true;
  try{await action();}catch(Exception ex){Status=ex.Message;}finally{Busy=false;}
 }
 [RelayCommand]
 private Task LoadFamilyPeopleAsync()=>RunFamilyAsync(async()=>{
  var id=Founder?.Id;
  var rows=await repository.SearchAsync(WorldId,FamilyKeyword);
  FamilyPeople.Clear();foreach(var p in rows)FamilyPeople.Add(p);
  Founder=FamilyPeople.FirstOrDefault(p=>p.Id==id);
  RelationTypes.Clear();foreach(var t in await relationshipRepository.GetTypesAsync())RelationTypes.Add(t);
  Status=$"找到 {FamilyPeople.Count} 人";
 });
 [RelayCommand]
 private async Task PreviewFamilyAsync()
 {
  if(Busy||Founder==null)return;
  Busy=true;plan=null;FamilyPreview.Clear();
  try{
   var founder=Founder;
   var edges=await relationshipRepository.GetByPersonAsync(founder.Id);
   var spouses=edges.Where(r=>r.RelationshipTypeId=="spouse"&&(!r.StartYear.HasValue||r.StartYear<=HistoricalYear)&&(!r.EndYear.HasValue||r.EndYear>HistoricalYear)).ToArray();
   if(spouses.Length>1)throw new InvalidOperationException("存在多个配偶，请先确认关系");
   Person? spouse=null;
   if(spouses.Length==1){var r=spouses[0];spouse=await repository.GetAsync(r.SourcePersonId==founder.Id?r.TargetPersonId:r.SourcePersonId);}
   if(Founder?.Id!=founder.Id)return;
   plan=familyGenerator.Generate(founder,HistoricalYear,Generations,ChildrenPerFamily,GenerateSpouses,spouse);
   foreach(var p in plan.People)FamilyPreview.Add(p);
   Status=$"预览：{plan.People.Count} 人，{plan.Relationships.Count} 条关系";
  }catch(Exception ex){Status=ex.Message;}finally{Busy=false;}
 }
 [RelayCommand]
 private Task SaveFamilyAsync()=>RunFamilyAsync(async()=>{
  if(plan==null||plan.People.Count==0)return;
  await familyStore.SaveAsync(plan);plan=null;FamilyPreview.Clear();
  Status="家族已保存";await RefreshAsync();
 });
 private async Task RefreshRelationsAsync()
 {
  RelatedPeople.Clear();if(Founder==null)return;
  foreach(var r in await relationshipService.GetRelatedAsync(Founder.Id))
  {
   var p=await repository.GetAsync(r.PersonId);
   if(p!=null)RelatedPeople.Add(new RelationRow(r.RelationshipId,p.GetDisplayName(NameDisplayMode.Both),r.Role));
  }
 }
 [RelayCommand]
 private Task LoadRelationsAsync()=>RunFamilyAsync(RefreshRelationsAsync);
 [RelayCommand]
 private Task AddRelationAsync()=>RunFamilyAsync(async()=>{
  if(Founder==null||RelationTarget==null||RelationType==null)return;
  await relationshipService.AddAsync(Founder.Id,RelationTarget.Id,RelationType.Id,HistoricalYear);
  await RefreshRelationsAsync();Status="关系已建立";
 });
 [RelayCommand]
 private Task DeleteRelationAsync()=>RunFamilyAsync(async()=>{
  if(SelectedRelation==null)return;
  await relationshipRepository.DeleteAsync(SelectedRelation.Id);await RefreshRelationsAsync();Status="关系已删除";
 });
 [RelayCommand]
 private Task AddCustomTypeAsync()=>RunFamilyAsync(async()=>{
  var name=CustomRole.Trim();var inverse=InverseRole.Trim();
  if(name.Length==0||inverse.Length==0)throw new ArgumentException("请输入正反向关系名称");
  var id=Guid.NewGuid().ToString("N");var other=name==inverse?id:Guid.NewGuid().ToString("N");
  var types=new List<RelationshipType>{new(){Id=id,Name=name,InverseTypeId=other,IsSymmetric=id==other,Category=RelationshipCategory.Custom}};
  if(id!=other)types.Add(new(){Id=other,Name=inverse,InverseTypeId=id,Category=RelationshipCategory.Custom});
  await relationshipRepository.AddTypesAsync(types);
  RelationTypes.Clear();foreach(var t in await relationshipRepository.GetTypesAsync())RelationTypes.Add(t);
  Status="自定义关系已添加";
 });

 public async Task<(IReadOnlyList<Person> People,IReadOnlyList<Relationship> Edges,IReadOnlyDictionary<string,string> Labels)> LoadGraphAsync()
 {
  var people=await repository.SearchAsync(WorldId);
  var edges=await relationshipRepository.GetAllAsync(WorldId);
  var labels=(await relationshipRepository.GetTypesAsync()).ToDictionary(t=>t.Id,t=>t.Name);
  return (people,edges,labels);
 }
}
