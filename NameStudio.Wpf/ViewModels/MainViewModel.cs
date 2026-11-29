using System.Collections.ObjectModel;
using System.Windows;
using NameStudio.Infrastructure.Configuration;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NameStudio.Core.Entities;
using NameStudio.Core.Enums;
using NameStudio.Core.Interfaces;
using NameStudio.Core.Models;
using NameStudio.Infrastructure.Database;
namespace NameStudio.Wpf.ViewModels;
public partial class MainViewModel(INameGenerator generator, IPersonRepository repository, NameStudio.Relationships.FamilyGenerator familyGenerator, IFamilyStore familyStore, NameStudio.Relationships.RelationshipService relationshipService, IRelationshipRepository relationshipRepository,IWorldRepository worldRepository,SettingsService settingsService,BackupService backupService):ObservableObject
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
 private Guid WorldId=>ActiveWorld?.Id??DatabaseInitializer.DefaultWorldId;
 public async Task InitializeAsync()
 {
  try{
   AppSettings settings;
   try{settings=settingsService.Load();}catch{settings=new AppSettings();Status="配置读取失败，使用默认配置";}
   Culture=Cultures.FirstOrDefault(c=>c.CultureCode==settings.DefaultCultureCode)??Cultures.FirstOrDefault();
   City=settings.DefaultCity;Age=Math.Clamp(settings.DefaultAge,0,120);Count=Math.Clamp(settings.DefaultCount,1,1000);
   DisplayMode=settings.NameDisplayMode;
   foreach(var w in await worldRepository.GetAllAsync())Worlds.Add(w);
   ActiveWorld=Worlds.FirstOrDefault(w=>w.Id==settings.CurrentWorldId)??Worlds.First();
   TargetWorld=ActiveWorld;HistoricalYear=ActiveWorld.CurrentYear;
   await SearchAsync();await LoadFamilyPeopleAsync();
  }catch(Exception ex){Status=ex.Message;}
 }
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

 public ObservableCollection<World> Worlds {get;}=[];
 public NameDisplayMode[] DisplayModes=>Enum.GetValues<NameDisplayMode>();
 [ObservableProperty] private NameDisplayMode displayMode=NameDisplayMode.Both;
 [ObservableProperty] private World? activeWorld;
 [ObservableProperty] private World? targetWorld;
 [ObservableProperty] private string newWorldName="";
 [ObservableProperty] private int newWorldYear=1650;
 public event Action? WorldChanged;
 [RelayCommand]
 private Task SwitchWorldAsync()=>RunFamilyAsync(async()=>{
  if(TargetWorld==null||TargetWorld.Id==WorldId)return;
  if((Generated.Count>0||plan!=null)&&MessageBox.Show("切换世界将清除未保存的预览，继续？","确认",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
  ActiveWorld=TargetWorld;HistoricalYear=ActiveWorld.CurrentYear;
  Generated.Clear();People.Clear();FamilyPeople.Clear();Founder=null;RelationTarget=null;SelectedPerson=null;SelectedRelation=null;plan=null;FamilyPreview.Clear();RelatedPeople.Clear();Keyword="";FamilyKeyword="";
  WorldChanged?.Invoke();
  await RefreshAsync();
  foreach(var p in await repository.SearchAsync(WorldId))FamilyPeople.Add(p);
  SavePreferences();Status="已切换历史世界";
 });
 [RelayCommand]
 private Task CreateWorldAsync()=>RunFamilyAsync(async()=>{
  if(string.IsNullOrWhiteSpace(NewWorldName)||NewWorldYear is <1601 or >1700)throw new ArgumentException("请输入世界名称及有效年份");
  var w=new World{Name=NewWorldName.Trim(),CurrentYear=NewWorldYear};
  await worldRepository.SaveAsync(w);Worlds.Add(w);TargetWorld=w;NewWorldName="";Status="世界已创建，请点击切换";
 });
 private void SavePreferences()=>settingsService.Save(new AppSettings{CurrentWorldId=WorldId,DefaultCultureCode=Culture?.CultureCode??"English",DefaultCity=City,DefaultAge=Age,DefaultCount=Count,NameDisplayMode=DisplayMode});
 [RelayCommand]
 private Task SaveSettingsAsync()=>RunFamilyAsync(async()=>{
  if(ActiveWorld==null||HistoricalYear is <1601 or >1700||Age is <0 or >120||Count is <1 or >1000)throw new ArgumentException("设置超出有效范围");
  ActiveWorld.CurrentYear=HistoricalYear;await worldRepository.SaveAsync(ActiveWorld);SavePreferences();Status="设置已保存";
 });
 [RelayCommand]
 private Task BackupAsync()=>RunFamilyAsync(async()=>{
  var dialog=new Microsoft.Win32.SaveFileDialog{Filter="SQLite 数据库|*.db",FileName="NameStudio-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".db"};
  if(dialog.ShowDialog()!=true)return;
  await backupService.BackupAsync(dialog.FileName);Status="数据库备份成功："+dialog.FileName;
 });
}
