using PurrNet.Cheetah;

public partial class Box : SimulatedIdentity
{
    public int Hp;
    public int Armor = 4;
    public VisibilityGroup Group;

    public void Heal(int by)
    {
        Hp += by;
    }

    [Simulate]
    void Count()
    {
        Hp++;
    }
}
