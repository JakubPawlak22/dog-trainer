namespace DogTrainer.Data;

public sealed class Exercise
{
    public const int MaxNameLength = 120;
    public const int MaxDescriptionLength = 2000;

    public Exercise(string name, string description)
    {
        Name = name.Trim();
        Description = description.Trim();
        NormalizedName = Name.Normalize().ToUpperInvariant();
    }

    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public string NormalizedName { get; private set; }
}
