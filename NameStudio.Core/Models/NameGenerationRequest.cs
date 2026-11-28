using NameStudio.Core.Enums;
namespace NameStudio.Core.Models;
public sealed class NameGenerationRequest
{
 public Guid WorldId {get;set;}
 public string CultureCode {get;set;}="English";
 public string City {get;set;}="";
 public Gender Gender {get;set;}
 public int HistoricalYear {get;set;}=1650;
 public int Age {get;set;}=25;
 public int Count {get;set;}=1;
 public string? FamilyName {get;set;}
 public string? ChineseFamilyName {get;set;}
}
