using NameStudio.Core.Entities;
using NameStudio.Core.Enums;
using Xunit;
namespace NameStudio.Tests;
public class SmokeTests
{
 [Fact] public void BilingualName()
 {
  var p=new Person { FullName="William Carter", ChineseName="威廉·卡特" };
  Assert.Equal("威廉·卡特 (William Carter)",p.GetDisplayName(NameDisplayMode.Both));
 }
 [Fact] public void HistoricalAge() => Assert.Equal(32,new Person{BirthYear=1618}.GetAge(1650));
}
