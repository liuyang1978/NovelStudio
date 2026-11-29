using System.Text.Json;
using NameStudio.Core.Models;
namespace NameStudio.Generation;
public sealed class JsonNameCatalog
{
 public IReadOnlyList<NameCulture> Cultures {get;}
 public JsonNameCatalog(string directory)
 {
  var cultures=new List<NameCulture>();
  foreach(var file in Directory.EnumerateFiles(directory,"*.json").OrderBy(x=>x))
  {
   var c=JsonSerializer.Deserialize<NameCulture>(File.ReadAllText(file),new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??throw new InvalidDataException(file);
   if(string.IsNullOrWhiteSpace(c.CultureCode)||string.IsNullOrWhiteSpace(c.CountryCode)||cultures.Any(x=>x.CultureCode==c.CultureCode))throw new InvalidDataException(file);
   foreach(var list in new[]{c.MaleNames,c.FemaleNames,c.FamilyNames})
    if(list.Count==0||list.Any(x=>x.Weight<=0||string.IsNullOrWhiteSpace(x.Name)||string.IsNullOrWhiteSpace(x.ChineseName)))throw new InvalidDataException(file);
   cultures.Add(c);
  }
  if(cultures.Count==0)throw new InvalidDataException("No name cultures");
  Cultures=cultures.AsReadOnly();
 }
}
