namespace DesktopPet.Application.Models;

public sealed record PetActionResult(
    PetDashboardState Dashboard,
    string Feedback,
    ActionOutcomeType OutcomeType);
