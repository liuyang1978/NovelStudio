using NameStudio.Core.Enums;
namespace NameStudio.Infrastructure.Configuration;
public sealed class AppSettings
{
 public Guid CurrentWorldId {get;set;}
 public string DefaultCultureCode {get;set;}="English";
 public string DefaultCity {get;set;}="";
 public int DefaultAge {get;set;}=25;
 public int DefaultCount {get;set;}=5;
 public NameDisplayMode NameDisplayMode {get;set;}=NameDisplayMode.Both;
}
