using NameStudio.Core.Entities;
using NameStudio.Core.Enums;
using NameStudio.Core.Interfaces;
using NameStudio.Core.Models;
namespace NameStudio.Generation;
public sealed class NameGenerator(JsonNameCatalog catalog):INameGenerator
{
 public IReadOnlyList<NameCulture> Cultures=>catalog.Cultures;
 public IReadOnlyList<Person> Generate(NameGenerationRequest r)
 {
  if(r.WorldId==Guid.Empty||r.HistoricalYear is <1601 or >1700||r.Age is <0 or >120||r.Count is <1 or >1000||!Enum.IsDefined(r.Gender))throw new ArgumentException("Invalid generation request");
  var c=Cultures.SingleOrDefault(x=>x.CultureCode==r.CultureCode)??throw new ArgumentException("Unknown culture");
  if(string.IsNullOrWhiteSpace(r.FamilyName)!=string.IsNullOrWhiteSpace(r.ChineseFamilyName))throw new ArgumentException("Both family name forms required");
  var result=new List<Person>();
  for(int i=0;i<r.Count;i++)
  {
   var gender=r.Gender==Gender.Unknown?(Random.Shared.Next(2)==0?Gender.Male:Gender.Female):r.Gender;
   var given=Pick(gender==Gender.Male?c.MaleNames:c.FemaleNames);
   var family=string.IsNullOrWhiteSpace(r.FamilyName)?Pick(c.FamilyNames):new NamePart{Name=r.FamilyName!,ChineseName=r.ChineseFamilyName!};
   family=AdjustFamily(c.CultureCode,gender,family);
   result.Add(new Person{WorldId=r.WorldId,Gender=gender,BirthYear=r.HistoricalYear-r.Age,CountryCode=c.CountryCode,CultureCode=c.CultureCode,City=r.City,GivenName=given.Name,ChineseGivenName=given.ChineseName,FamilyName=family.Name,ChineseFamilyName=family.ChineseName,FullName=Join(given.Name,family.Name,c.Separator,c.FamilyNameFirst),ChineseName=Join(given.ChineseName,family.ChineseName,c.ChineseSeparator,c.FamilyNameFirst)});
  }
  return result;
 }
 private static NamePart AdjustFamily(string culture,Gender gender,NamePart part)
 {
  string n=part.Name,zh=part.ChineseName;
  if(culture=="Russian")
  {
   if(gender==Gender.Female&&(n.EndsWith("ов")||n.EndsWith("ев")||n.EndsWith("ин"))){n+="а";zh=zh.EndsWith("夫")?zh[..^1]+"娃":zh+"娜";}
   else if(gender==Gender.Male&&(n.EndsWith("ова")||n.EndsWith("ева")||n.EndsWith("ина"))){n=n[..^1];if(zh.EndsWith("娃"))zh=zh[..^1]+"夫";else if(zh.EndsWith("娜"))zh=zh[..^1];}
  }
  if(culture=="Polish")
  {
   if(gender==Gender.Female&&(n.EndsWith("ski")||n.EndsWith("cki"))){n=n[..^1]+"a";if(zh.EndsWith("基"))zh=zh[..^1]+"卡";}
   else if(gender==Gender.Male&&(n.EndsWith("ska")||n.EndsWith("cka"))){n=n[..^1]+"i";if(zh.EndsWith("卡"))zh=zh[..^1]+"基";}
  }
  return new NamePart{Name=n,ChineseName=zh,Weight=part.Weight};
 }
 private static string Join(string given,string family,string separator,bool first)=>first?family+separator+given:given+separator+family;
 private static NamePart Pick(List<NamePart> parts)
 {
  long n=Random.Shared.NextInt64(parts.Sum(x=>(long)x.Weight));
  foreach(var p in parts){n-=p.Weight;if(n<0)return p;}
  throw new InvalidOperationException();
 }
}
