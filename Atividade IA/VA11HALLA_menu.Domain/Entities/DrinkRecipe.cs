namespace VA11HALLA_menu.Domain.Entities;

using VA11HALLA_menu.Domain.ValueObjects;

public class DrinkRecipe
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public FlavorProfile Profile { get; private set; }
    public IngredientMix Ingredients { get; private set; }
    public bool OnTheRocks { get; private set; }
    public bool IsAged { get; private set; }
    public bool IsBlended { get; private set; }

    public DrinkRecipe(string name, decimal price, FlavorProfile profile, IngredientMix ingredients, bool rocks, bool aged, bool blended)
    {
        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        Profile = profile;
        Ingredients = ingredients;
        OnTheRocks = rocks;
        IsAged = aged;
        IsBlended = blended;
    }
}