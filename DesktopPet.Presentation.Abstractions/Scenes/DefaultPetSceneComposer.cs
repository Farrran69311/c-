using DesktopPet.Application.Models;
using DesktopPet.Core.Enums;

namespace DesktopPet.Presentation.Abstractions.Scenes;

public sealed class DefaultPetSceneComposer : IPetSceneComposer
{
    public DesktopPetSceneFrame Compose(PetDashboardState dashboard)
    {
        var pose = dashboard.Mood switch
        {
            PetMood.Sleepy => "nap",
            PetMood.Frazzled => "alert",
            PetMood.Sparkly => "bounce",
            PetMood.Gloomy => "curl",
            PetMood.Curious => "lean",
            _ => dashboard.Stage switch
            {
                PetStage.Seedling => "bob",
                PetStage.Adventurer => "proud",
                PetStage.Starlight => "showcase",
                _ => "legend"
            }
        };

        var expression = dashboard.Mood switch
        {
            PetMood.Sleepy => "sleepy",
            PetMood.Frazzled => "panic",
            PetMood.Sparkly => "happy",
            PetMood.Gloomy => "sad",
            PetMood.Curious => "curious",
            _ => "soft"
        };

        return new DesktopPetSceneFrame(
            pose,
            expression,
            dashboard.AccentHex,
            dashboard.LastStoryBeat,
            dashboard.Mood is PetMood.Sparkly or PetMood.Curious,
            dashboard.Mood == PetMood.Sleepy,
            dashboard.Mood switch
            {
                PetMood.Sleepy => 0.12f,
                PetMood.Frazzled => 0.2f,
                PetMood.Sparkly => 0.45f,
                _ => 0.3f
            });
    }
}
