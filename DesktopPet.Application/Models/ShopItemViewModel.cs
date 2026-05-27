namespace DesktopPet.Application.Models;

public sealed record ShopItemViewModel(
    string ItemId,
    string Title,
    string Description,
    string CategoryLabel,
    string AccentHex,
    int CoinCost,
    int GemCost,
    int BundleQuantity);
