using Microsoft.Data.Sqlite;
namespace NameStudio.Infrastructure.Database;
public sealed class DatabaseContext
{
 public static string DefaultPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NameStudio","Database","NameStudio.db");
 private readonly string _connectionString;
 public DatabaseContext():this(DefaultPath){}
 public DatabaseContext(string path)
 {
  var full=Path.GetFullPath(path);
  Directory.CreateDirectory(Path.GetDirectoryName(full)!);
  _connectionString=new SqliteConnectionStringBuilder{DataSource=full,ForeignKeys=true,DefaultTimeout=10}.ToString();
 }
 public async Task<SqliteConnection> OpenAsync()
 {
  var c=new SqliteConnection(_connectionString);
  try { await c.OpenAsync(); return c; }
  catch { await c.DisposeAsync(); throw; }
 }
}
