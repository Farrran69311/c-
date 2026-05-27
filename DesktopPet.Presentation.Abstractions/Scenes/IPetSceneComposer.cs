using DesktopPet.Application.Models;

namespace DesktopPet.Presentation.Abstractions.Scenes;

public interface IPetSceneComposer
{
    DesktopPetSceneFrame Compose(PetDashboardState dashboard);
}
