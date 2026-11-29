using System.Text.Json;
namespace NameStudio.Infrastructure.Configuration;
public sealed class SettingsService
{
 public static string DefaultPath=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NameStudio","Config","settings.json");
 private readonly string path;
 private readonly object gate=new();
 public SettingsService():this(DefaultPath){}
 public SettingsService(string path){this.path=Path.GetFullPath(path);}
 public AppSettings Load(){lock(gate){return File.Exists(path)?JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path))??new():new();}}
 public void Save(AppSettings settings)
 {
  lock(gate)
  {
   Directory.CreateDirectory(Path.GetDirectoryName(path)!);
   var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
   try{File.WriteAllText(temp,JsonSerializer.Serialize(settings,new JsonSerializerOptions{WriteIndented=true}));File.Move(temp,path,true);}
   finally{if(File.Exists(temp))File.Delete(temp);}
  }
 }
}
