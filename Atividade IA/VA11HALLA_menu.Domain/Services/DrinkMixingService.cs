namespace VA11HALLA_menu.Domain.Services;

using VA11HALLA_menu.Domain.Entities;
using VA11HALLA_menu.Domain.ValueObjects;

public class DrinkMixingService
{
    public (DrinkRecipe? Recipe, bool IsBig) MatchRecipe(
        IEnumerable<DrinkRecipe> catalog,
        IngredientMix mix,
        bool rocks,
        bool aged,
        bool blended)
    {
        foreach (var recipe in catalog)
        {
            // 1. Exact Match (Standard Drink)
            bool isExactMatch =
                recipe.Ingredients.Adelhyde == mix.Adelhyde &&
                recipe.Ingredients.BronsonExtract == mix.BronsonExtract &&
                recipe.Ingredients.PowderedDelta == mix.PowderedDelta &&
                recipe.Ingredients.Flanergide == mix.Flanergide &&
                recipe.Ingredients.Karmotrine == mix.Karmotrine &&
                recipe.OnTheRocks == rocks &&
                recipe.IsAged == aged &&
                recipe.IsBlended == blended;

            if (isExactMatch) return (recipe, false);

            // 2. Doubled Match (Big Drink Rule)
            bool isBigMatch =
                mix.Adelhyde == recipe.Ingredients.Adelhyde * 2 &&
                mix.BronsonExtract == recipe.Ingredients.BronsonExtract * 2 &&
                mix.PowderedDelta == recipe.Ingredients.PowderedDelta * 2 &&
                mix.Flanergide == recipe.Ingredients.Flanergide * 2 &&
                mix.Karmotrine == recipe.Ingredients.Karmotrine * 2 &&
                recipe.OnTheRocks == rocks &&
                recipe.IsAged == aged &&
                recipe.IsBlended == blended;

            if (isBigMatch) return (recipe, true);
        }

        return (null, false);
    }
}