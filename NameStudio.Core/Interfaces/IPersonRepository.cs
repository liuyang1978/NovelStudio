using NameStudio.Core.Entities;
namespace NameStudio.Core.Interfaces;
public interface IPersonRepository
{
 Task<Person?> GetAsync(Guid id);
 Task<IReadOnlyList<Person>> SearchAsync(Guid worldId,string keyword="");
 Task SaveAsync(Person person);
 Task DeleteAsync(Guid id);
}
