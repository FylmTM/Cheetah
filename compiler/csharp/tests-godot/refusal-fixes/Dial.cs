using Godot;
using PurrNet.Cheetah;

public partial class Dial : SimulatedIdentity2D
{
    public Vector2 target;

    [Simulate]
    void Turn()
    {
        float angle = 0.1f, delta = 2f;
        var offset = Vector2.One;
        GlobalRotation = (target - GlobalPosition).Angle();
        Rotation += angle;
        Position += offset;
        GlobalPosition += offset;
        Position += Vector2.Right.Rotated(Rotation) * delta;
        Position += Vector2.Down.Rotated(Rotation) * delta;
        Position += Vector2.Right.Rotated(Rotation) * Scale.X * delta;
        Position += Vector2.Down.Rotated(Rotation) * Scale.Y * delta;
        bool scaled = target.X > 1f;
        Position += Vector2.Down.Rotated(Rotation) * (scaled ? Scale.Y : 1f) * delta;
    }
}
