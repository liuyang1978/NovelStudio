using Dapper;
using NameStudio.Core.Interfaces;
using NameStudio.Core.Models;
using NameStudio.Infrastructure.Database;
namespace NameStudio.Infrastructure.Repositories;
public sealed class FamilyStore:IFamilyStore
{
 private readonly DatabaseContext db;
 public FamilyStore(DatabaseContext db){this.db=db;SqliteTypes.Initialize();}
 public async Task SaveAsync(FamilyPlan plan)
 {
  await using var c=await db.OpenAsync();
  await using var tx=c.BeginTransaction();
  foreach(var p in plan.People)
  {
   if(p.Id==Guid.Empty||p.WorldId==Guid.Empty||p.DeathYear<p.BirthYear||string.IsNullOrWhiteSpace(p.FullName))throw new ArgumentException("Invalid person");
   await c.ExecuteAsync("""
   INSERT INTO Persons(Id,WorldId,GivenName,MiddleName,FamilyName,FullName,ChineseGivenName,ChineseMiddleName,ChineseFamilyName,ChineseName,Gender,BirthYear,DeathYear,CountryCode,CultureCode,City,Occupation,SocialClass,Remark,CreatedAt,UpdatedAt)
   VALUES(@Id,@WorldId,@GivenName,@MiddleName,@FamilyName,@FullName,@ChineseGivenName,@ChineseMiddleName,@ChineseFamilyName,@ChineseName,@Gender,@BirthYear,@DeathYear,@CountryCode,@CultureCode,@City,@Occupation,@SocialClass,@Remark,@CreatedAt,@UpdatedAt)
   
   """,p,tx);
  }
  foreach(var r in plan.Relationships)
   await c.ExecuteAsync("INSERT INTO Relationships VALUES(@Id,@WorldId,@SourcePersonId,@TargetPersonId,@RelationshipTypeId,@StartYear,@EndYear,@Strength,@Remark,@CreatedAt,@UpdatedAt)",r,tx);
  await tx.CommitAsync();
 }
}
