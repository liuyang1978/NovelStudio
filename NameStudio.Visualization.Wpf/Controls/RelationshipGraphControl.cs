using System.Windows;
using NameStudio.Core.Entities;
namespace NameStudio.Visualization.Wpf.Controls;
public sealed class RelationshipGraphControl:PersonGraphControl
{
 public void ShowGraph(Guid root,IReadOnlyList<Person> people,IReadOnlyList<Relationship> edges,IReadOnlyDictionary<string,string> labels)
 {
  var direct=edges.Where(e=>e.SourcePersonId==root||e.TargetPersonId==root).ToArray();
  var ids=direct.Select(e=>e.SourcePersonId==root?e.TargetPersonId:e.SourcePersonId).Distinct().Where(id=>id!=root).ToArray();
  double radius=Math.Max(180,ids.Length*190/(2*Math.PI));
  var center=new Point(radius+100,radius+55);
  var positions=new Dictionary<Guid,Point>{{root,center}};
  for(int i=0;i<ids.Length;i++){double angle=2*Math.PI*i/ids.Length-Math.PI/2;positions[ids[i]]=new Point(center.X+radius*Math.Cos(angle),center.Y+radius*Math.Sin(angle));}
  Draw(people,direct,positions,labels,root);
 }
}
