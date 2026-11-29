using NameStudio.Core.Enums;
namespace NameStudio.Core.Entities;
public class RelationshipType
{
 public string Id {get;set;}="";
 public string Name {get;set;}="";
 public string InverseTypeId {get;set;}="";
 public RelationshipCategory Category {get;set;}
 public bool IsSymmetric {get;set;}
 public bool IsSystem {get;set;}
}
