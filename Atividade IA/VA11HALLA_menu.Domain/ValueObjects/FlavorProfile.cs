namespace VA11HALLA_menu.Domain.ValueObjects;

public enum FlavorCategory { Sweet, Sour, Bitter, Spicy, Bubbly }
public enum DrinkType { Soft, Classy, Classic, Promo, Manly, Girly }

public record FlavorProfile(FlavorCategory PrimaryFlavor, DrinkType Type);