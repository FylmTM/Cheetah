using PurrNet.Cheetah;

namespace Storage // expect: PCS0038
{
    public partial class BadStorage : SimulatedIdentity
    {
        public int Hp;

        [Simulate]
        void Count()
        {
            Hp++;
        }
    }
}
