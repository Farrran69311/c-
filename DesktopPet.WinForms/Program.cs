using DesktopPet.Application.Contracts;
using DesktopPet.Application.Services;
using DesktopPet.Infrastructure.Persistence;
using DesktopPet.Presentation.Abstractions.Scenes;
using DesktopPet.WinForms.Infrastructure;

namespace DesktopPet.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        IPetGameRepository repository = new JsonPetGameRepository();
        var petService = new PetGameService(repository);
        IPetSceneComposer sceneComposer = new DefaultPetSceneComposer();

        System.Windows.Forms.Application.Run(new PetApplicationContext(petService, sceneComposer));
    }
}
