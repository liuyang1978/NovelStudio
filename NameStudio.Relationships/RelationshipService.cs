using NameStudio.Core.Entities;
using NameStudio.Core.Interfaces;
using NameStudio.Core.Models;
namespace NameStudio.Relationships;
public sealed class RelationshipService(IPersonRepository people,IRelationshipRepository relationships)
{
 public async Task<IReadOnlyList<RelatedPerson>> GetRelatedAsync(Guid id)
 {
  var types=(await relationships.GetTypesAsync()).ToDictionary(t=>t.Id);
  return (await relationships.GetByPersonAsync(id)).Select(r=>r.SourcePersonId==id?new RelatedPerson(r.TargetPersonId,types[types[r.RelationshipTypeId].InverseTypeId].Name,r.Id):new RelatedPerson(r.SourcePersonId,types[r.RelationshipTypeId].Name,r.Id)).ToArray();
 }
 public async Task AddAsync(Guid source,Guid target,string type,int? year=null)
 {
  var a=await people.GetAsync(source)??throw new ArgumentException("Unknown source");
  var b=await people.GetAsync(target)??throw new ArgumentException("Unknown target");
  if(source==target||a.WorldId!=b.WorldId)throw new ArgumentException("Invalid persons");
  var t=(await relationships.GetTypesAsync()).Single(x=>x.Id==type);
  if(type=="child"){(a,b)=(b,a);type="parent";}
  var all=await relationships.GetAllAsync(a.WorldId);
  if(all.Any(r=>r.EndYear==null&&((r.SourcePersonId==a.Id&&r.TargetPersonId==b.Id&&r.RelationshipTypeId==type)||(r.SourcePersonId==b.Id&&r.TargetPersonId==a.Id&&r.RelationshipTypeId==(type=="parent"?"child":t.InverseTypeId)))))throw new InvalidOperationException("Duplicate relationship");
  if(type=="parent"&&((long)b.BirthYear-a.BirthYear<18||a.DeathYear<=b.BirthYear))throw new ArgumentException("Invalid parent age");
  if(type=="parent")
  {
   var visited=new HashSet<Guid>();var queue=new Queue<Guid>();queue.Enqueue(b.Id);
   while(queue.TryDequeue(out var id))
   {
    if(id==a.Id)throw new InvalidOperationException("Family cycle");
    if(!visited.Add(id))continue;
    foreach(var r in all)
    {
     if(r.RelationshipTypeId=="parent"&&r.SourcePersonId==id)queue.Enqueue(r.TargetPersonId);
     if(r.RelationshipTypeId=="child"&&r.TargetPersonId==id)queue.Enqueue(r.SourcePersonId);
    }
   }
   year=b.BirthYear;
  }
  if(type=="spouse"&&year.HasValue&&(!a.IsAlive(year.Value)||!b.IsAlive(year.Value)||a.GetAge(year.Value)<18||b.GetAge(year.Value)<18))throw new ArgumentException("Invalid marriage year");
  await relationships.AddAsync(new Relationship{WorldId=a.WorldId,SourcePersonId=a.Id,TargetPersonId=b.Id,RelationshipTypeId=type,StartYear=year});
 }
}
