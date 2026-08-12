namespace VA11HALLA_menu.WebUI.Controllers;

using Microsoft.AspNetCore.Mvc;
using VA11HALLA_menu.Application.DTOs;
using VA11HALLA_menu.Domain.Services;
using VA11HALLA_menu.Domain.ValueObjects;
using VA11HALLA_menu.Infrastructure.Repositories;

public class BartenderController : Controller
{
    private readonly DrinkMixingService _mixingService;
    private readonly DrinkCatalogRepository _repository;

    public BartenderController(DrinkMixingService mixingService, DrinkCatalogRepository repository)
    {
        _mixingService = mixingService;
        _repository = repository;
    }

    // GET: /Bartender
    public IActionResult Index()
    {
        var recipes = _repository.GetAllRecipes();
        return View(recipes);
    }

    // POST: /Bartender/Mix
    [HttpPost]
    public IActionResult Mix([FromBody] MixDrinkRequestDto request)
    {
        var mix = new IngredientMix(request.Adelhyde, request.BronsonExtract, request.PowderedDelta, request.Flanergide, request.Karmotrine);
        bool isBlended = request.MixDurationSeconds >= 5;

        var catalog = _repository.GetAllRecipes();
        var match = _mixingService.MatchRecipe(catalog, mix, request.OnTheRocks, request.IsAged, isBlended);

        if (match == null)
        {
            return Json(new DrinkResultDto(false, "Bad Mix / Trash", 0m, "Foul", "Waste", "An unpalatable mix. Nobody wants to drink this."));
        }

        return Json(new DrinkResultDto(true, match.Name, match.Price, match.Profile.PrimaryFlavor.ToString(), match.Profile.Type.ToString(), "A perfectly crafted BTC certified drink."));
    }
}