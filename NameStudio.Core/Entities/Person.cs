using NameStudio.Core.Enums;
namespace NameStudio.Core.Entities;
public class Person
{
 public Guid Id {get;set;}=Guid.NewGuid();
 public Guid WorldId {get;set;}
 public string GivenName {get;set;}="";
 public string MiddleName {get;set;}="";
 public string FamilyName {get;set;}="";
 public string FullName {get;set;}="";
 public string ChineseGivenName {get;set;}="";
 public string ChineseMiddleName {get;set;}="";
 public string ChineseFamilyName {get;set;}="";
 public string ChineseName {get;set;}="";
 public Gender Gender {get;set;}
 public int BirthYear {get;set;}
 public int? DeathYear {get;set;}
 public string CountryCode {get;set;}="";
 public string CultureCode {get;set;}="";
 public string City {get;set;}="";
 public string Occupation {get;set;}="";
 public string SocialClass {get;set;}="";
 public string Remark {get;set;}="";
 public DateTime CreatedAt {get;set;}=DateTime.UtcNow;
 public DateTime UpdatedAt {get;set;}=DateTime.UtcNow;
 public int? GetAge(int year)=>year<BirthYear?null:Math.Min(year,DeathYear??year)-BirthYear;
 public bool IsAlive(int year)=>year>=BirthYear&&(!DeathYear.HasValue||year<DeathYear);
 public string GetDisplayName(NameDisplayMode mode) {
  var zh=string.IsNullOrWhiteSpace(ChineseName)?FullName:ChineseName;
  var original=string.IsNullOrWhiteSpace(FullName)?zh:FullName;
  return mode switch {
   NameDisplayMode.Chinese=>zh,
   NameDisplayMode.Original=>original,
   _=>zh==original?zh:$"{zh} ({original})"
  };
 }
}
