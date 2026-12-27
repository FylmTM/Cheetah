using PurrNet.Cheetah;

public partial class Truck : Unit, IPaid
{
    public int load;
    public int hauls;
    public Unit next;

    public void Pay(int by) => load += by;

    // Its own component is `truck` as Purr has it, and so is the name of the one it tests
    [Simulate]
    void Haul()
    {
        if (hauls == 0) return;
        if (next is Truck truck)
        {
            next = null;
            truck.load = hauls; // expect: PCS0906
        }
        hauls = 0;
    }
}
