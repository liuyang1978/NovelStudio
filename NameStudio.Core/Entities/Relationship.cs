namespace NameStudio.Core.Entities;
public class Relationship
{
 public Guid Id {get;set;}=Guid.NewGuid();
 public Guid WorldId {get;set;}
 public Guid SourcePersonId {get;set;}
 public Guid TargetPersonId {get;set;}
 public string RelationshipTypeId {get;set;}="";
 public int? StartYear {get;set;}
 public int? EndYear {get;set;}
 public int Strength {get;set;}=50;
 public string Remark {get;set;}="";
 public DateTime CreatedAt {get;set;}=DateTime.UtcNow;
 public DateTime UpdatedAt {get;set;}=DateTime.UtcNow;
}
