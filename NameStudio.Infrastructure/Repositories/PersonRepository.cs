using Dapper;
using NameStudio.Core.Entities;
using NameStudio.Core.Interfaces;
using NameStudio.Infrastructure.Database;
namespace NameStudio.Infrastructure.Repositories;
public sealed class PersonRepository:IPersonRepository
{
 private readonly DatabaseContext db;
 public PersonRepository(DatabaseContext db){this.db=db;SqliteTypes.Initialize();}
 public async Task<Person?> GetAsync(Guid id)
 {
  await using var c=await db.OpenAsync();
  return await c.QuerySingleOrDefaultAsync<Person>("SELECT * FROM Persons WHERE Id=@id",new{id});
 }
 public async Task<IReadOnlyList<Person>> SearchAsync(Guid worldId,string keyword="")
 {
  await using var c=await db.OpenAsync();
  return (await c.QueryAsync<Person>("""
   SELECT * FROM Persons WHERE WorldId=@worldId AND
   (@q='' OR instr(lower(FullName),lower(@q))>0 OR instr(ChineseName,@q)>0 OR instr(City,@q)>0)
   ORDER BY ChineseName,FullName
   """,new{worldId,q=keyword.Trim()})).AsList();
 }
 public async Task SaveAsync(Person p)
 {
  if(p.Id==Guid.Empty||p.WorldId==Guid.Empty||p.DeathYear<p.BirthYear||
     (string.IsNullOrWhiteSpace(p.FullName)&&string.IsNullOrWhiteSpace(p.ChineseName)))
   throw new ArgumentException("Invalid person");
  p.UpdatedAt=DateTime.UtcNow;
  await using var c=await db.OpenAsync();
  var count=await c.ExecuteAsync("""
   INSERT INTO Persons(Id,WorldId,GivenName,MiddleName,FamilyName,FullName,ChineseGivenName,ChineseMiddleName,ChineseFamilyName,ChineseName,Gender,BirthYear,DeathYear,CountryCode,CultureCode,City,Occupation,SocialClass,Remark,CreatedAt,UpdatedAt)
   VALUES(@Id,@WorldId,@GivenName,@MiddleName,@FamilyName,@FullName,@ChineseGivenName,@ChineseMiddleName,@ChineseFamilyName,@ChineseName,@Gender,@BirthYear,@DeathYear,@CountryCode,@CultureCode,@City,@Occupation,@SocialClass,@Remark,@CreatedAt,@UpdatedAt)
   ON CONFLICT(Id) DO UPDATE SET GivenName=excluded.GivenName,MiddleName=excluded.MiddleName,FamilyName=excluded.FamilyName,FullName=excluded.FullName,ChineseGivenName=excluded.ChineseGivenName,ChineseMiddleName=excluded.ChineseMiddleName,ChineseFamilyName=excluded.ChineseFamilyName,ChineseName=excluded.ChineseName,Gender=excluded.Gender,BirthYear=excluded.BirthYear,DeathYear=excluded.DeathYear,CountryCode=excluded.CountryCode,CultureCode=excluded.CultureCode,City=excluded.City,Occupation=excluded.Occupation,SocialClass=excluded.SocialClass,Remark=excluded.Remark,UpdatedAt=excluded.UpdatedAt WHERE Persons.WorldId=excluded.WorldId
   """,p);
  if(count!=1)throw new InvalidOperationException("World mismatch");
 }
 public async Task DeleteAsync(Guid id)
 {
  await using var c=await db.OpenAsync();
  await c.ExecuteAsync("DELETE FROM Persons WHERE Id=@id",new{id});
 }
}
