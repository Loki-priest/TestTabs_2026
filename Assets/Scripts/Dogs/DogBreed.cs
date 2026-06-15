namespace TestTabs.Dogs
{
    /// <summary>
    /// Описывает доменную модель породы собаки для UI и popup-окна.
    /// </summary>
    public readonly struct DogBreed
    {
        public readonly string Id;
        public readonly string Name;
        public readonly string Description;

        public DogBreed(string id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }
    }
}
