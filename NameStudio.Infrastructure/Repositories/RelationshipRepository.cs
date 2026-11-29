using Dapper;
using NameStudio.Core.Entities;
using NameStudio.Core.Interfaces;
using NameStudio.Infrastructure.Database;
namespace NameStudio.Infrastructure.Repositories;
public sealed class RelationshipRepository:IRelationshipRepository
{
 private readonly DatabaseContext db;
 public RelationshipRepository(DatabaseContext db){this.db=db;SqliteTypes.Initialize();}
 public async Task<IReadOnlyList<Relationship>> GetByPersonAsync(Guid personId)
 {
  await using var c=await db.OpenAsync();
  return (await c.QueryAsync<Relationship>("SELECT * FROM Relationships WHERE SourcePersonId=@personId OR TargetPersonId=@personId",new{personId})).AsList();
 }
 public async Task<IReadOnlyList<Relationship>> GetAllAsync(Guid worldId)
 {
  await using var c=await db.OpenAsync();
  return (await c.QueryAsync<Relationship>("SELECT * FROM Relationships WHERE WorldId=@worldId",new{worldId})).AsList();
 }
 public async Task<IReadOnlyList<RelationshipType>> GetTypesAsync()
 {
  await using var c=await db.OpenAsync();
  return (await c.QueryAsync<RelationshipType>("SELECT * FROM RelationshipTypes ORDER BY IsSystem DESC,Name")).AsList();
 }
 public async Task AddAsync(Relationship r)
 {
  if(r.Id==Guid.Empty||r.SourcePersonId==r.TargetPersonId||r.EndYear<r.StartYear||r.Strength is <0 or >100)throw new ArgumentException("Invalid relationship");
  await using var c=await db.OpenAsync();
  await c.ExecuteAsync("""
   INSERT INTO Relationships VALUES(@Id,@WorldId,@SourcePersonId,@TargetPersonId,@RelationshipTypeId,@StartYear,@EndYear,@Strength,@Remark,@CreatedAt,@UpdatedAt)
   """,r);
 }
 public async Task DeleteAsync(Guid id)
 {
  await using var c=await db.OpenAsync();
  await c.ExecuteAsync("DELETE FROM Relationships WHERE Id=@id",new{id});
 }
 public async Task AddTypesAsync(IEnumerable<RelationshipType> types)
 {
  var list=types.ToList();
  foreach(var t in list)
   if(string.IsNullOrWhiteSpace(t.Id)||string.IsNullOrWhiteSpace(t.Name)||t.IsSymmetric!=(t.Id==t.InverseTypeId))throw new ArgumentException("Invalid type");
  await using var c=await db.OpenAsync();
  await using var tx=c.BeginTransaction();
  await c.ExecuteAsync("INSERT INTO RelationshipTypes VALUES(@Id,@Name,@InverseTypeId,@Category,@IsSymmetric,0)",list,tx);
  var invalid=await c.ExecuteScalarAsync<int>("SELECT count(*) FROM RelationshipTypes a LEFT JOIN RelationshipTypes b ON a.InverseTypeId=b.Id WHERE b.Id IS NULL OR b.InverseTypeId<>a.Id OR b.IsSymmetric<>a.IsSymmetric",transaction:tx);
  if(invalid>0)throw new InvalidOperationException("Invalid inverse type");
  await tx.CommitAsync();
 }
}
