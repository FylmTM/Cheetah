using Godot;
using PurrNet.Cheetah;

// A turn about an axis as a Basis, and what LookAt and Rotate do written with Quaternion, as PCS0200 says to
public partial class Turner : SimulatedIdentity
{
    public Vector3 Way, Target, Axis = Vector3.Up;
    public float Angle;

    [Simulate]
    void Bases()
    {
        Way = new Basis(Vector3.Up, 1f) * Vector3.Forward;
        var turn = new Basis(Vector3.Up, Way.X);
        Way += turn * Vector3.Right;
    }

    [Simulate]
    void Turns()
    {
        Quaternion = new Quaternion(Basis.LookingAt(Target - Position));
        Quaternion = new Quaternion(Axis, Angle) * Quaternion;
        Quaternion *= new Quaternion(Axis, Angle);
        Position += Quaternion * Way;
    }
}
