using Godot;
using PurrNet.Cheetah;

// Node3D's own moves the match doesn't have, each said with what to write
public partial class BadTurns : SimulatedIdentity
{
    [Export] public BadStats Stats; // expect: PCS0910
    public int Hp;

    [Simulate]
    void Turn()
    {
        LookAt(Vector3.Zero); // expect: PCS0200
        RotateY(1f); // expect: PCS0200
        Translate(Vector3.Up); // expect: PCS0200
        Rotate(Vector3.Up, 1f); // expect: PCS0200
        Hp = Stats.Hp; // expect: PCS0542
    }
}
