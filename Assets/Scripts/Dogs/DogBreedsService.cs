using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TestTabs.Config;
using TestTabs.Core.Networking;
using Zenject;

namespace TestTabs.Dogs
{
    /// <summary>
    /// Ставит в сетевую очередь запросы списка пород и подробностей выбранной породы.
    /// </summary>
    public sealed class DogBreedsService : IDogBreedsService
    {
        public const string BreedsListRequestKey = "dogs.breeds.list";
        public const string BreedDetailsRequestKey = "dogs.breed.details";

        private readonly IRequestQueue _requestQueue;
        private readonly DogApiConfig _config;
        private readonly DogBreedMapper _mapper;

        [Inject]
        public DogBreedsService(IRequestQueue requestQueue, DogApiConfig config, DogBreedMapper mapper)
        {
            _requestQueue = requestQueue;
            _config = config;
            _mapper = mapper;
        }

        public UniTask<IReadOnlyList<DogBreed>> GetBreedsAsync(object owner, CancellationToken cancellationToken)
        {
            string url = $"{_config.BaseUrl.TrimEnd('/')}/breeds?page[size]={_config.MaxBreedsToShow}";
            JsonGetRequest<DogBreedsResponseDto, IReadOnlyList<DogBreed>> request = new JsonGetRequest<DogBreedsResponseDto, IReadOnlyList<DogBreed>>(
                url,
                _mapper.MapList,
                CreateHeaders(),
                _config.RequestTimeoutSeconds);

            return _requestQueue.EnqueueAsync(request, owner, BreedsListRequestKey, cancellationToken);
        }

        public UniTask<DogBreed> GetBreedByIdAsync(string breedId, object owner, CancellationToken cancellationToken)
        {
            string url = $"{_config.BaseUrl.TrimEnd('/')}/breeds/{breedId}";
            JsonGetRequest<DogBreedResponseDto, DogBreed> request = new JsonGetRequest<DogBreedResponseDto, DogBreed>(
                url,
                _mapper.MapOne,
                CreateHeaders(),
                _config.RequestTimeoutSeconds);

            return _requestQueue.EnqueueAsync(request, owner, BreedDetailsRequestKey, cancellationToken);
        }

        private Dictionary<string, string> CreateHeaders()
        {
            return new Dictionary<string, string>
            {
                { "User-Agent", _config.UserAgent },
                { "Accept", "application/json" }
            };
        }
    }
}
