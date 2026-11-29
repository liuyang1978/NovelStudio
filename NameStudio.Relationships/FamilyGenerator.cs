using NameStudio.Core.Entities;
using NameStudio.Core.Enums;
using NameStudio.Core.Interfaces;
using NameStudio.Core.Models;
namespace NameStudio.Relationships;
public sealed class FamilyGenerator(INameGenerator names)
{
 public FamilyPlan Generate(Person founder,int year,int generations,int childrenPerFamily,bool spouses=true,Person? existingSpouse=null)
 {
  if(founder.Id==Guid.Empty||founder.WorldId==Guid.Empty||generations is <1 or >4||childrenPerFamily is <1 or >4||year is <1601 or >1700||!founder.IsAlive(year)||founder.GetAge(year)<18)throw new ArgumentException("Invalid family request");
  if(existingSpouse!=null&&(existingSpouse.Id==founder.Id||existingSpouse.WorldId!=founder.WorldId))throw new ArgumentException("Invalid existing spouse");
  var people=new List<Person>();var edges=new List<Relationship>();
  void Link(Person a,Person b,string type,int start)=>edges.Add(new Relationship{WorldId=founder.WorldId,SourcePersonId=a.Id,TargetPersonId=b.Id,RelationshipTypeId=type,StartYear=start});
  Person Make(Person parent,int birth,Gender gender,bool inherit)=>names.Generate(new NameGenerationRequest{WorldId=parent.WorldId,CultureCode=parent.CultureCode,City=parent.City,HistoricalYear=year,Age=year-birth,Gender=gender,FamilyName=inherit?parent.FamilyName:null,ChineseFamilyName=inherit?parent.ChineseFamilyName:null}).Single();
  void Expand(Person parent,int depth)
  {
   if(depth==0||parent.BirthYear+18>year)return;
   int first=parent.BirthYear+22;
   if(first>year)return;
   Person? spouse=parent.Id==founder.Id?existingSpouse:null;
   if(spouse==null&&spouses)
   {
    spouse=Make(parent,parent.BirthYear+Random.Shared.Next(-2,3),parent.Gender==Gender.Female?Gender.Male:Gender.Female,false);
    people.Add(spouse);Link(parent,spouse,"spouse",first-1);
   }
   for(int i=0;i<childrenPerFamily;i++)
   {
    int birth=first+i*2;if(birth>year||parent.DeathYear<=birth)break;
    if(spouse!=null&&(spouse.GetAge(birth)<18||!spouse.IsAlive(birth)))continue;
    var child=Make(parent,birth,Gender.Unknown,true);people.Add(child);
    Link(parent,child,"parent",birth);if(spouse!=null)Link(spouse,child,"parent",birth);
    Expand(child,depth-1);
   }
  }
  Expand(founder,generations);return new FamilyPlan(people,edges);
 }
}
