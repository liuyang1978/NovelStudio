using System.Data;
using Dapper;
namespace NameStudio.Infrastructure.Database;
internal static class SqliteTypes
{
 static SqliteTypes()
 {
  SqlMapper.RemoveTypeMap(typeof(Guid));
  SqlMapper.RemoveTypeMap(typeof(Guid?));
  SqlMapper.AddTypeHandler(new GuidHandler());
 }
 public static void Initialize(){}
 private sealed class GuidHandler:SqlMapper.TypeHandler<Guid>
 {
  public override Guid Parse(object value)=>value is Guid g?g:Guid.Parse((string)value);
  public override void SetValue(IDbDataParameter p,Guid value){p.DbType=DbType.String;p.Value=value.ToString("D");}
 }
}
