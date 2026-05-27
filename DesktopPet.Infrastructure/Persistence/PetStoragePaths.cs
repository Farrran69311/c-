namespace DesktopPet.Infrastructure.Persistence;

public static class PetStoragePaths
{
    public static string GetDefaultRoot()
    {
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DesktopPetSuite");
    }
}
