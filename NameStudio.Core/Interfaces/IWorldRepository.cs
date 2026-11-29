using NameStudio.Core.Entities;
namespace NameStudio.Core.Interfaces;
public interface IWorldRepository
{
 Task<IReadOnlyList<World>> GetAllAsync();
 Task SaveAsync(World world);
}
