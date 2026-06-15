using System;

namespace TestTabs.Dogs
{
    /// <summary>
    /// DTO ответа Dog API со списком пород.
    /// </summary>
    [Serializable]
    public sealed class DogBreedsResponseDto
    {
        public DogBreedDto[] data;
    }

    /// <summary>
    /// DTO ответа Dog API с одной породой.
    /// </summary>
    [Serializable]
    public sealed class DogBreedResponseDto
    {
        public DogBreedDto data;
    }

    /// <summary>
    /// DTO элемента породы из Dog API.
    /// </summary>
    [Serializable]
    public sealed class DogBreedDto
    {
        public string id;
        public DogBreedAttributesDto attributes;
    }

    /// <summary>
    /// DTO атрибутов породы из Dog API.
    /// </summary>
    [Serializable]
    public sealed class DogBreedAttributesDto
    {
        public string name;
        public string description;
    }
}
