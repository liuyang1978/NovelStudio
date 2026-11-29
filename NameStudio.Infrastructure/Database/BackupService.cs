using Microsoft.Data.Sqlite;
namespace NameStudio.Infrastructure.Database;
public sealed class BackupService(DatabaseContext db)
{
 public async Task BackupAsync(string destination)
 {
  var path=Path.GetFullPath(destination);
  Directory.CreateDirectory(Path.GetDirectoryName(path)!);
  if(File.Exists(path))throw new IOException("备份文件已存在，请选择新文件");
  var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
  try
  {
   await using(var source=await db.OpenAsync())
   await using(var target=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=temp,Pooling=false}.ToString()))
   {await target.OpenAsync();source.BackupDatabase(target);}
   File.Move(temp,path);
  }
  finally{if(File.Exists(temp))File.Delete(temp);}
 }
}
