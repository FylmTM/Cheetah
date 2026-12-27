using PurrNet.Cheetah;

public partial class Wall : SimulatedRigidBody3D, IDamageable
{
    public int Hp;

    public void Damage(int n)
    {
        Hp -= n;
    }
}
