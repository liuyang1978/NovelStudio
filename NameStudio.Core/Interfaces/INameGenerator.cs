using NameStudio.Core.Entities;
using NameStudio.Core.Models;
namespace NameStudio.Core.Interfaces;
public interface INameGenerator
{
 IReadOnlyList<NameCulture> Cultures {get;}
 IReadOnlyList<Person> Generate(NameGenerationRequest request);
}
