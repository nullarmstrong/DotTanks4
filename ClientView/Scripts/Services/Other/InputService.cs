using Godot;
using NECS.Harness.Model;

public partial class InputService : IService
{
    public static InputEx io;
    public override void InitializeProcess()
    {
        io = new InputEx();
        this.AddChild(io);
    }

    public override void OnDestroyReaction()
    {
        
    }

    public override void PostInitializeProcess()
    {
        
    }
}