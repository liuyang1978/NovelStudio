using NameStudio.Core.Models;
using NameStudio.Core.Enums;
using NameStudio.Generation;
using Xunit;
namespace NameStudio.Tests;
public class NameGeneratorTests
{
 [Theory]
 [InlineData("English")]
 [InlineData("Chinese")]
 [InlineData("French")]
 public void GeneratesBothNameForms(string culture)
 {
  var generator=new NameGenerator(new JsonNameCatalog(Path.Combine(AppContext.BaseDirectory,"Data")));
  var people=generator.Generate(new NameGenerationRequest{WorldId=Guid.NewGuid(),CultureCode=culture,Gender=Gender.Female,Age=30,HistoricalYear=1650,Count=10});
  Assert.Equal(10,people.Count);
  Assert.All(people,p=>{Assert.Equal(1620,p.BirthYear);Assert.Equal(Gender.Female,p.Gender);Assert.NotEmpty(p.ChineseName);Assert.NotEmpty(p.FullName);});
  Assert.Equal(10,people.Select(p=>p.Id).Distinct().Count());
 }
}
