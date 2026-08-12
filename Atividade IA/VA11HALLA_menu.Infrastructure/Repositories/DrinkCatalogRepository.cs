namespace VA11HALLA_menu.Infrastructure.Repositories;

using System.IO;
using VA11HALLA_menu.Domain.Entities;
using VA11HALLA_menu.Domain.ValueObjects;

public class DrinkCatalogRepository
{
    public List<DrinkRecipe> GetAllRecipes()
    {
        return new List<DrinkRecipe>
        {
            new("Sugar Rush", 150m, new(FlavorCategory.Sweet, DrinkType.Soft), new(2, 0, 1, 0, 1), false, false, false),
            new("Bad Touch", 250m, new(FlavorCategory.Sour, DrinkType.Classy), new(0, 2, 2, 2, 4), true, false, false),
            new("Beer", 200m, new(FlavorCategory.Bubbly, DrinkType.Classic), new(1, 2, 1, 2, 4), false, true, false),
            new("Bleeding Jane", 200m, new(FlavorCategory.Spicy, DrinkType.Classic), new(0, 1, 3, 3, 0), false, false, true),
            new("Piano Woman", 320m, new(FlavorCategory.Sweet, DrinkType.Promo), new(2, 3, 5, 5, 3), false, false, false)
        };
    }
}