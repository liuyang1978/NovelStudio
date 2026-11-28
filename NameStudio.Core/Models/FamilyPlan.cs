using NameStudio.Core.Entities;
namespace NameStudio.Core.Models;
public sealed record FamilyPlan(IReadOnlyList<Person> People,IReadOnlyList<Relationship> Relationships);
public sealed record RelatedPerson(Guid PersonId,string Role,Guid RelationshipId);
