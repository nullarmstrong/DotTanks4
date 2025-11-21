using Godot;
using NECS.Harness.Model;

public partial class TimeService : IService
{
    private static float timeSinceLevelLoadStorage;
    public static float timeSinceLevelLoad { get => timeSinceLevelLoadStorage; }

    public static float time { get; }

    private static float lastProcessDelta;

    public static float deltaTime { get => lastProcessDelta; }

    public override void Update(float delta)
    {
        lastProcessDelta = delta;
        timeSinceLevelLoadStorage += delta;
    }

    public static float fixedTime { get; }

    public static float unscaledTime { get; }

    public static float unscaledDeltaTime { get; }

    private static float lastFixedDeltaTime;
    public static float fixedDeltaTime { get => lastFixedDeltaTime; }

    public override void FixedUpdate(float delta)
    {
        lastFixedDeltaTime = delta;
    }

    public static float maximumDeltaTime { get; set; }

    public static float smoothDeltaTime { get; }

    public static float timeScale { get; set; }

    int frameCount { get; }

    int renderedFrameCount { get; }

    public static float realtimeSinceStartup { get; }

    int captureFramerate { get; set; }
    public override void InitializeProcess()
    {

    }

    public override void OnDestroyReaction()
    {

    }

    public override void PostInitializeProcess()
    {

    }
}