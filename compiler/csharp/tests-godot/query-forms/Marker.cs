using PurrNet.Cheetah;

public partial class Marker : SimulatedIdentity
{
    public int Hp;

    [Simulate]
    void Count()
    {
        Hp++;
    }
}
