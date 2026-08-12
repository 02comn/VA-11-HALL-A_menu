namespace VA11HALLA_menu.Application.DTOs;

public record MixDrinkRequestDto(
    int Adelhyde,
    int BronsonExtract,
    int PowderedDelta,
    int Flanergide,
    int Karmotrine,
    bool OnTheRocks,
    bool IsAged,
    int MixDurationSeconds
);

public record DrinkResultDto(
    bool IsSuccess,
    string DrinkName,
    decimal Price,
    string Flavor,
    string Type,
    string Description
);