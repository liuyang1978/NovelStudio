namespace NameStudio.Core.Entities;
public class World
{
 public Guid Id {get;set;}=Guid.NewGuid();
 public string Name {get;set;}="默认历史世界";
 public int CurrentYear {get;set;}=1650;
 public string Description {get;set;}="";
 public DateTime CreatedAt {get;set;}=DateTime.UtcNow;
 public DateTime UpdatedAt {get;set;}=DateTime.UtcNow;
}
