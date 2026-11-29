using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using NameStudio.Core.Interfaces;
using NameStudio.Infrastructure.Database;
using NameStudio.Infrastructure.Repositories;
namespace NameStudio.Wpf;
public partial class App:Application
{
 private ServiceProvider? provider;
 protected override async void OnStartup(StartupEventArgs e)
 {
  base.OnStartup(e);
  try
  {
   var services=new ServiceCollection();
   services.AddSingleton<DatabaseContext>(_=>new DatabaseContext());
   services.AddSingleton<DatabaseInitializer>();
   services.AddSingleton<IPersonRepository,PersonRepository>();
   services.AddSingleton<IWorldRepository,WorldRepository>();
   services.AddSingleton<IRelationshipRepository,RelationshipRepository>();
   services.AddSingleton(_=>new NameStudio.Generation.JsonNameCatalog(System.IO.Path.Combine(AppContext.BaseDirectory,"Data")));
   services.AddSingleton<INameGenerator,NameStudio.Generation.NameGenerator>();
   services.AddSingleton<NameStudio.Wpf.ViewModels.MainViewModel>();
   services.AddSingleton<IFamilyStore,FamilyStore>();
   services.AddSingleton<NameStudio.Relationships.FamilyGenerator>();
   services.AddSingleton<NameStudio.Relationships.RelationshipService>();
   services.AddSingleton<NameStudio.Infrastructure.Configuration.SettingsService>(_=>new());
   services.AddSingleton<BackupService>();
   services.AddSingleton<MainWindow>();
   provider=services.BuildServiceProvider();
   await provider.GetRequiredService<DatabaseInitializer>().InitializeAsync();
   MainWindow=provider.GetRequiredService<MainWindow>();
   ShutdownMode=ShutdownMode.OnMainWindowClose;
   MainWindow.Show();
  }
  catch(Exception ex){MessageBox.Show(ex.ToString(),"初始化失败");Shutdown(-1);}
 }
 protected override void OnExit(ExitEventArgs e){provider?.Dispose();base.OnExit(e);}
}
