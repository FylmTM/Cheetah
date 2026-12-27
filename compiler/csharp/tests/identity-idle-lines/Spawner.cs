// A line that reads a Transform or a GameObject in a field and does nothing with it yet, as one is while its method is
// being written, is the simulation's and no error: nothing of it is Unity's. Each line has a field of its own, as a
// field is an entity in every line once one says so.
using System.Collections.Generic;
using PurrNet.Cheetah;
using UnityEngine;

public class Spawner : SimulatedIdentity
{
    public Mover mover;
    public int joined;
    public Vector3 at;
    public List<Transform> alone, counted, beside, placed, read, made, owned, drawn, counts, walked, looped, asked, within;
    public Transform[] row, rowPlaced, lined;
    public Transform one, onePlaced;
    public GameObject panel, panelPlaced, tested;
    public List<GameObject> panels, panelsPlaced;

    [On<Events.PlayerJoined>]
    void Alone(Events.PlayerJoined e)
    {
        var point = alone[joined % alone.Count];
    }

    [On<Events.PlayerJoined>]
    void Counted(Events.PlayerJoined e)
    {
        var point = counted[joined % counted.Count];
        joined++;
    }

    [On<Events.PlayerJoined>]
    void Beside(Events.PlayerJoined e)
    {
        var point = beside[joined % beside.Count];
        Instantiate(mover);
    }

    [On<Events.PlayerJoined>]
    void Placed(Events.PlayerJoined e)
    {
        var p = placed[joined % placed.Count].position; // expect: PCS0938
    }

    [On<Events.PlayerJoined>]
    void Read(Events.PlayerJoined e)
    {
        var point = read[joined % read.Count];
        at = point.position; // expect: PCS0938
    }

    [On<Events.PlayerJoined>]
    void Made(Events.PlayerJoined e)
    {
        var point = made[joined % made.Count];
        Instantiate(mover, point.position, point.rotation); // expect: PCS0938
    }

    [On<Events.PlayerJoined>]
    void Owned(Events.PlayerJoined e)
    {
        var point = owned[joined % owned.Count];
        joined++;
        var cat = Instantiate(mover, point.position, point.rotation); // expect: PCS0938
        cat.GiveOwnership(e.player);
    }

    // The other kinds of field
    [On<Events.PlayerJoined>]
    void Kinds(Events.PlayerJoined e)
    {
        var a = row[joined];
        var b = rowPlaced[joined].position; // expect: PCS0938
        var c = one;
        var d = onePlaced.rotation; // expect: PCS0938
        var f = panel;
        var g = panelPlaced.transform.position; // expect: PCS0938
        var h = panels[0];
        var i = panelsPlaced[0].transform.position; // expect: PCS0938
    }

    // ...and the lines a method starts with: a count, a loop and a test with nothing in them yet, a local only
    // another such line reads
    [On<Events.PlayerJoined>]
    void Started(Events.PlayerJoined e)
    {
        var count = counts.Count;
        foreach (var point in walked) { }
        for (int i = 0; i < looped.Count; i++) { }
        if (asked.Count > 0) { }
        if (tested != null) { }
        if (joined > 0)
        {
            var point = within[0];
        }
        var first = lined[0];
        var same = first;
    }

    // What a [View] reads the place of is an entity too
    [On<Events.PlayerJoined>]
    void Drawn(Events.PlayerJoined e)
    {
        var point = drawn[0];
    }

    [View]
    void Draw()
    {
        foreach (var point in drawn) Debug.DrawLine(point.position, transform.position);
    }
}
