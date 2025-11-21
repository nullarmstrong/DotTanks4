using Godot;
using UnityMockAnalog.Physics;

public partial class LockPositionDebug : Node3D
{
    [Export]
    public bool LockPosition;

    [Export]
    public NodePath targetPath;

    [Export]
    public Node3D target;

    [Export]
    public Vector3 LockedPosition;

    public override void _Ready()
    {
        base._Ready();
        target = this.GetNode(targetPath) as Node3D;
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (LockPosition)
        {
            target.GlobalPosition = this.LockedPosition;
            (target as RigidBody3D).LinearVelocity = Vector3.Zero;
            (target as RigidBody3D).AngularVelocity = Vector3.Zero;

        }
        else
        {
            this.LockedPosition = target.GlobalPosition;
        }
    }
}