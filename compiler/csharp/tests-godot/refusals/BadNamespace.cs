using PurrNet.Cheetah;

namespace component // expect: PCS0038
{
    public partial class BadNamespace : SimulatedIdentity
    {
        public int Hp;

        [Simulate]
        void Count()
        {
            Hp++;
        }
    }
}
