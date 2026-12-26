using System.Collections;
using PurrNet.Cheetah;
using UnityEngine;

// Objects turned off where the simulation gets to only by a coroutine's name, or through an interface: its own as
// anywhere it calls a method itself
public class Door : SimulatedIdentity, IOpens
{
    public GameObject byName;
    public GameObject byFace;
    public int age;

    [Simulate]
    void Tick()
    {
        age++;
        if (age == 2) StartCoroutine(nameof(Open)); // expect: PCS0915
    }

    IEnumerator Open()
    {
        yield return new WaitForSeconds(0.5f);
        byName.SetActive(false); // expect: PCS0938
    }

    public void Use() => byFace.SetActive(false);
}
