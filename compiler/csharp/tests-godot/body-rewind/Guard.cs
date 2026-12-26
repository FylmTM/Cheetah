using PurrNet.Cheetah;

public partial class Guard : SimulatedCharacterBody3D
{
    [On<Events.Spawned>]
    void Begin() => Rewind = true;

    public int Hits;

    [Command, WithOwnership]
    public void Reset() { (Rewind, Hits) = (true, 0); }
}
