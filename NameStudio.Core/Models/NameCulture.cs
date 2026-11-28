namespace NameStudio.Core.Models;
public sealed class NamePart
{
 public string Name {get;set;}="";
 public string ChineseName {get;set;}="";
 public int Weight {get;set;}=1;
}
public sealed class NameCulture
{
 public string CountryCode {get;set;}="";
 public string CultureCode {get;set;}="";
 public string ChineseName {get;set;}="";
 public bool FamilyNameFirst {get;set;}
 public string Separator {get;set;}=" ";
 public string ChineseSeparator {get;set;}="·";
 public string Source {get;set;}="";
 public List<NamePart> MaleNames {get;set;}=[];
 public List<NamePart> FemaleNames {get;set;}=[];
 public List<NamePart> FamilyNames {get;set;}=[];
}
