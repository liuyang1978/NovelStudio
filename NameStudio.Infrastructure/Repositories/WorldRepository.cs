using Dapper;
using NameStudio.Core.Entities;
using NameStudio.Core.Interfaces;
using NameStudio.Infrastructure.Database;
namespace NameStudio.Infrastructure.Repositories;
public sealed class WorldRepository:IWorldRepository
{
 private readonly DatabaseContext db;
 public WorldRepository(DatabaseContext db){this.db=db;SqliteTypes.Initialize();}
 public async Task<IReadOnlyList<World>> GetAllAsync()
 {
  await using var c=await db.OpenAsync();
  return (await c.QueryAsync<World>("SELECT * FROM Worlds ORDER BY CreatedAt")).AsList();
 }
 public async Task SaveAsync(World w)
 {
  if(w.Id==Guid.Empty||string.IsNullOrWhiteSpace(w.Name))throw new ArgumentException("Invalid world");
  w.UpdatedAt=DateTime.UtcNow;
  await using var c=await db.OpenAsync();
  await c.ExecuteAsync("""
   INSERT INTO Worlds VALUES(@Id,@Name,@CurrentYear,@Description,@CreatedAt,@UpdatedAt)
   ON CONFLICT(Id) DO UPDATE SET Name=excluded.Name,CurrentYear=excluded.CurrentYear,Description=excluded.Description,UpdatedAt=excluded.UpdatedAt
   """,w);
 }
}
