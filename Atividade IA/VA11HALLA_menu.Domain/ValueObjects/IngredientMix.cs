namespace VA11HALLA_menu.Domain.ValueObjects;

public record IngredientMix
{
    public int Adelhyde { get; init; }
    public int BronsonExtract { get; init; }
    public int PowderedDelta { get; init; }
    public int Flanergide { get; init; }
    public int Karmotrine { get; init; }

    public int TotalUnits => Adelhyde + BronsonExtract + PowderedDelta + Flanergide + Karmotrine;

    public IngredientMix(int ad, int br, int de, int fl, int ka)
    {
        if (ad + br + de + fl + ka > 20)
            throw new ArgumentException("Shaker capacity cannot exceed 20 units.");

        Adelhyde = ad;
        BronsonExtract = br;
        PowderedDelta = de;
        Flanergide = fl;
        Karmotrine = ka;
    }
}