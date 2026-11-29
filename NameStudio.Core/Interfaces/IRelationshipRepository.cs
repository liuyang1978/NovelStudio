using NameStudio.Core.Entities;
namespace NameStudio.Core.Interfaces;
public interface IRelationshipRepository
{
 Task<IReadOnlyList<Relationship>> GetByPersonAsync(Guid personId);
 Task<IReadOnlyList<Relationship>> GetAllAsync(Guid worldId);
 Task<IReadOnlyList<RelationshipType>> GetTypesAsync();
 Task AddAsync(Relationship relationship);
 Task DeleteAsync(Guid id);
 Task AddTypesAsync(IEnumerable<RelationshipType> types);
}
