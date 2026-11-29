using NameStudio.Core.Entities;
using NameStudio.Infrastructure.Database;
using NameStudio.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Xunit;
namespace NameStudio.Tests;
public class DatabaseTests
{
 [Fact]
 public async Task BilingualPersonAndRelationshipRoundTrip()
 {
  var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
  try
  {
   var db=new DatabaseContext(Path.Combine(dir,"test.db"));
   var init=new DatabaseInitializer(db);
   await init.InitializeAsync();
   await init.InitializeAsync();
   var world=DatabaseInitializer.DefaultWorldId;
   var people=new PersonRepository(db);
   var a=new Person{WorldId=world,FullName="William Carter",ChineseName="威廉·卡特",BirthYear=1610};
   var b=new Person{WorldId=world,FullName="John Carter",ChineseName="约翰·卡特",BirthYear=1640};
   await people.SaveAsync(a);await people.SaveAsync(b);
   Assert.Equal(a.Id,Assert.Single(await people.SearchAsync(world,"威廉")).Id);
   Assert.Equal(a.Id,Assert.Single(await people.SearchAsync(world,"William")).Id);
   var rel=new RelationshipRepository(db);
   await rel.AddAsync(new Relationship{WorldId=world,SourcePersonId=a.Id,TargetPersonId=b.Id,RelationshipTypeId="child"});
   Assert.Single(await rel.GetByPersonAsync(b.Id));
   await people.DeleteAsync(a.Id);
   Assert.Empty(await rel.GetByPersonAsync(b.Id));
  }
  finally {SqliteConnection.ClearAllPools();if(Directory.Exists(dir))Directory.Delete(dir,true);}
 }
}
