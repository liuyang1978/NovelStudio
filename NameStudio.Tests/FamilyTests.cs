using NameStudio.Core.Entities;
using NameStudio.Core.Models;
using NameStudio.Core.Enums;
using NameStudio.Generation;
using NameStudio.Relationships;
using NameStudio.Infrastructure.Database;
using NameStudio.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Xunit;
namespace NameStudio.Tests;
public class FamilyTests
{
 [Fact]
 public void ExistingSpouseIsReused()
 {
  var generator=new FamilyGenerator(new NameGenerator(new JsonNameCatalog(Path.Combine(AppContext.BaseDirectory,"Data"))));
  var world=Guid.NewGuid();
  var a=new Person{WorldId=world,CultureCode="English",BirthYear=1600,Gender=Gender.Male,FamilyName="Carter",ChineseFamilyName="卡特"};
  var b=new Person{WorldId=world,CultureCode="English",BirthYear=1601,Gender=Gender.Female};
  var plan=generator.Generate(a,1650,1,2,true,b);
  Assert.Equal(2,plan.People.Count);
  Assert.DoesNotContain(plan.Relationships,r=>r.RelationshipTypeId=="spouse");
  Assert.Equal(2,plan.Relationships.Count(r=>r.SourcePersonId==b.Id));
 }
 [Fact]
 public async Task FailedRelationshipRollsBackPeople()
 {
  var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
  try
  {
   var db=new DatabaseContext(Path.Combine(dir,"test.db"));
   await new DatabaseInitializer(db).InitializeAsync();
   var p=new Person{WorldId=DatabaseInitializer.DefaultWorldId,FullName="John Carter",BirthYear=1620};
   var edge=new Relationship{WorldId=p.WorldId,SourcePersonId=p.Id,TargetPersonId=Guid.NewGuid(),RelationshipTypeId="parent"};
   await Assert.ThrowsAsync<SqliteException>(()=>new FamilyStore(db).SaveAsync(new FamilyPlan(new[]{p},new[]{edge})));
   Assert.Null(await new PersonRepository(db).GetAsync(p.Id));
  }
  finally{SqliteConnection.ClearAllPools();if(Directory.Exists(dir))Directory.Delete(dir,true);}
 }
}
