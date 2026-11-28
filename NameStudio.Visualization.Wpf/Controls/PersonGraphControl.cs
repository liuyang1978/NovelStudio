using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NameStudio.Core.Entities;
using NameStudio.Core.Enums;
namespace NameStudio.Visualization.Wpf.Controls;
public class PersonGraphControl:UserControl
{
 private readonly Canvas canvas=new(){Background=Brushes.White};
 private readonly ScaleTransform scale=new(1,1);
 private readonly TranslateTransform offset=new();
 private Point? drag;
 public event Action<Person>? PersonSelected;
 public PersonGraphControl()
 {
  var transforms=new TransformGroup();transforms.Children.Add(scale);transforms.Children.Add(offset);
  canvas.RenderTransform=transforms;Content=new Border{Child=canvas,ClipToBounds=true,Background=Brushes.White};
  PreviewMouseWheel+=(s,e)=>{var p=e.GetPosition(this);double old=scale.ScaleX;double next=Math.Clamp(old*(e.Delta>0?1.15:1/1.15),0.15,4);offset.X=p.X-(p.X-offset.X)*next/old;offset.Y=p.Y-(p.Y-offset.Y)*next/old;scale.ScaleX=scale.ScaleY=next;e.Handled=true;};
  PreviewMouseDown+=(s,e)=>{if(e.ChangedButton==MouseButton.Middle){drag=e.GetPosition(this);CaptureMouse();e.Handled=true;}};
  PreviewMouseMove+=(s,e)=>{if(drag is Point p){var q=e.GetPosition(this);offset.X+=q.X-p.X;offset.Y+=q.Y-p.Y;drag=q;}};
  PreviewMouseUp+=(s,e)=>{if(e.ChangedButton==MouseButton.Middle){drag=null;ReleaseMouseCapture();}};
  LostMouseCapture+=(s,e)=>drag=null;
 }
 public NameDisplayMode DisplayMode {get;set;}=NameDisplayMode.Both;
 public void ClearGraph(){canvas.Children.Clear();ResetView();}
 public void ResetView(){scale.ScaleX=scale.ScaleY=1;offset.X=offset.Y=0;}
 protected void Draw(IReadOnlyList<Person> people,IReadOnlyList<Relationship> edges,IReadOnlyDictionary<Guid,Point> positions,IReadOnlyDictionary<string,string> labels,Guid root)
 {
  canvas.Children.Clear();ResetView();
  foreach(var r in edges)
  {
   if(!positions.TryGetValue(r.SourcePersonId,out var a)||!positions.TryGetValue(r.TargetPersonId,out var b))continue;
   var line=new Line{X1=a.X,Y1=a.Y,X2=b.X,Y2=b.Y,Stroke=r.RelationshipTypeId=="spouse"?Brushes.MediumVioletRed:Brushes.SlateGray,StrokeThickness=1.5};
   canvas.Children.Add(line);
   var text=new TextBlock{Text=labels.TryGetValue(r.RelationshipTypeId,out var label)?label:r.RelationshipTypeId,Background=Brushes.White,FontSize=11};
   Canvas.SetLeft(text,(a.X+b.X)/2);Canvas.SetTop(text,(a.Y+b.Y)/2);canvas.Children.Add(text);
  }
  foreach(var p in people)
  {
   if(!positions.TryGetValue(p.Id,out var pos))continue;
   var button=new Button{Width=160,Height=62,Padding=new Thickness(4),Background=p.Id==root?Brushes.LightSkyBlue:Brushes.AliceBlue,Content=new TextBlock{Text=p.GetDisplayName(DisplayMode)+"\n"+p.BirthYear+"年",TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap},ToolTip=p.City+" "+p.Occupation};
   button.Click+=(s,e)=>PersonSelected?.Invoke(p);
   Canvas.SetLeft(button,pos.X-80);Canvas.SetTop(button,pos.Y-31);canvas.Children.Add(button);
  }
 }
}
