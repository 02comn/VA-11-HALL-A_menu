namespace VA11HALLA_menu.Domain.Services;

using VA11HALLA_menu.Domain.Entities;
using VA11HALLA_menu.Domain.ValueObjects;

public class DrinkMixingService
{
    public DrinkRecipe? MatchRecipe(IEnumerable<DrinkRecipe> catalog, IngredientMix mix, bool rocks, bool aged, bool blended)
    {
        return catalog.FirstOrDefault(r =>
            r.Ingredients.Adelhyde == mix.Adelhyde &&
            r.Ingredients.BronsonExtract == mix.BronsonExtract &&
            r.Ingredients.PowderedDelta == mix.PowderedDelta &&
            r.Ingredients.Flanergide == mix.Flanergide &&
            r.Ingredients.Karmotrine == mix.Karmotrine &&
            r.OnTheRocks == rocks &&
            r.IsAged == aged &&
            r.IsBlended == blended
        );
    }
}