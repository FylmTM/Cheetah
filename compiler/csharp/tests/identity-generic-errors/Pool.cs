// A method with type parameters is called for another entity as any is (tests/identity-given). What its `where` asks of a
// type is what Purr's can, and one the engine's code calls runs on this machine alone, so
// it can't change the match.

using PurrNet.Cheetah;

public class Pool : SimulatedIdentity
{
    public int handed;

    [Simulate]
    void Settle()
    {
        if (handed > 100)
            Count();
    }

    public void Count()
    {
        handed++;
    }

    public T Hand<T>(T kept) where T : SimulatedIdentity // expect: PCS0035
    {
        Count();
        return kept;
    }

    public T Never<T>(T kept)
    {
        Count();
        return kept;
    }

    void OnMouseDown() => Never(1); // expect: PCS0506
}
