using Godot;
using PurrNet.Cheetah;

// The same lines on a node that is no body
public partial class Mount : SimulatedIdentity
{
    public Vector3 target;

    [Simulate]
    void Turn()
    {
        var axis = Vector3.Up;
        float angle = 0.1f;
        var offset = Vector3.One;
        var up = Vector3.Up;
        GlobalRotation = new Quaternion(Basis.LookingAt(target - GlobalPosition)).GetEuler();
        GlobalRotation = new Quaternion(Basis.LookingAt(GlobalPosition - target, up)).GetEuler();
        bool useModelFront = target.X > 1f;
        GlobalRotation = new Quaternion(Basis.LookingAt((useModelFront ? GlobalPosition - target : target - GlobalPosition))).GetEuler();
        Quaternion = new Quaternion(axis, angle) * Quaternion;
        Quaternion *= new Quaternion(axis, angle);
        Position += Transform.Basis * offset;
        GlobalPosition += offset;
    }
}
