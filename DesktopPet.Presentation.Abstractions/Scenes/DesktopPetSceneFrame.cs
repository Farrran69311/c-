namespace DesktopPet.Presentation.Abstractions.Scenes;

public sealed record DesktopPetSceneFrame(
    string PoseKey,
    string ExpressionKey,
    string AccentHex,
    string BubbleText,
    bool ShowSparkles,
    bool IsSleeping,
    float BounceStrength);
