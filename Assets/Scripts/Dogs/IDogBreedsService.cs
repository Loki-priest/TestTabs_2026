using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace TestTabs.Dogs
{
    /// <summary>
    /// Предоставляет асинхронный доступ к списку пород и подробностям породы.
    /// </summary>
    public interface IDogBreedsService
    {
        UniTask<IReadOnlyList<DogBreed>> GetBreedsAsync(object owner, CancellationToken cancellationToken);
        UniTask<DogBreed> GetBreedByIdAsync(string breedId, object owner, CancellationToken cancellationToken);
    }
}
