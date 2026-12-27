using Godot;
using PurrNet.Cheetah;

public partial class BadFlatTurns : SimulatedIdentity2D
{
    [Simulate]
    void Turn()
    {
        LookAt(Vector2.Zero); // expect: PCS0200
        Rotate(0.1f); // expect: PCS0200
        Translate(Vector2.One); // expect: PCS0200
        GlobalTranslate(Vector2.One); // expect: PCS0200
        MoveLocalX(1f); // expect: PCS0200
        MoveLocalY(1f); // expect: PCS0200
        MoveLocalX(1f, true); // expect: PCS0200
        MoveLocalY(1f, scaled: true); // expect: PCS0200
        MoveLocalY(1f, Position.X > 1f); // expect: PCS0200
    }
}
