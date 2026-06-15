using System;
using System.Collections.Generic;
using TestTabs.Config;
using Zenject;

namespace TestTabs.Dogs
{
    /// <summary>
    /// Преобразует DTO Dog API в доменные модели пород.
    /// </summary>
    public sealed class DogBreedMapper
    {
        private readonly DogApiConfig _config;

        [Inject]
        public DogBreedMapper(DogApiConfig config)
        {
            _config = config;
        }

        public IReadOnlyList<DogBreed> MapList(DogBreedsResponseDto response)
        {
            if (response?.data == null)
            {
                throw new InvalidOperationException("Dog breeds response is empty.");
            }

            int count = Math.Min(response.data.Length, _config.MaxBreedsToShow);
            List<DogBreed> result = new List<DogBreed>(count);

            for (int i = 0; i < count; i++)
            {
                result.Add(Map(response.data[i]));
            }

            return result;
        }

        public DogBreed MapOne(DogBreedResponseDto response)
        {
            if (response?.data == null)
            {
                throw new InvalidOperationException("Dog breed response is empty.");
            }

            return Map(response.data);
        }

        private static DogBreed Map(DogBreedDto dto)
        {
            string name = dto.attributes != null ? dto.attributes.name : string.Empty;
            string description = dto.attributes != null ? dto.attributes.description : string.Empty;
            return new DogBreed(dto.id, name, description);
        }
    }
}
