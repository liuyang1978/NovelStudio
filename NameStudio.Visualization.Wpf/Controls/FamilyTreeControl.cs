using System.Windows;
using NameStudio.Core.Entities;
namespace NameStudio.Visualization.Wpf.Controls;
public sealed class FamilyTreeControl:PersonGraphControl
{
 public void ShowTree(Guid root,IReadOnlyList<Person> people,IReadOnlyList<Relationship> edges,IReadOnlyDictionary<string,string> labels)
 {
  var levels=new Dictionary<Guid,int>{{root,0}};
  var queue=new Queue<Guid>();queue.Enqueue(root);
  var parentEdges=edges.Where(e=>e.RelationshipTypeId is "parent" or "child").Select(e=>e.RelationshipTypeId=="parent"?(Parent:e.SourcePersonId,Child:e.TargetPersonId):(Parent:e.TargetPersonId,Child:e.SourcePersonId)).ToArray();
  while(queue.TryDequeue(out var id))
   foreach(var e in parentEdges.Where(e=>e.Parent==id))
    if(levels.TryAdd(e.Child,levels[id]+1))queue.Enqueue(e.Child);
  foreach(var e in edges.Where(e=>e.RelationshipTypeId=="spouse"))
  {
   if(levels.TryGetValue(e.SourcePersonId,out int a))levels.TryAdd(e.TargetPersonId,a);
   else if(levels.TryGetValue(e.TargetPersonId,out int b))levels.TryAdd(e.SourcePersonId,b);
  }
  var positions=new Dictionary<Guid,Point>();
  foreach(var group in levels.GroupBy(x=>x.Value))
  {
   int i=0;foreach(var node in group)positions[node.Key]=new Point(100+190*i++,60+130*group.Key);
  }
  Draw(people,edges.Where(e=>e.RelationshipTypeId is "parent" or "child" or "spouse").ToArray(),positions,labels,root);
 }
}
