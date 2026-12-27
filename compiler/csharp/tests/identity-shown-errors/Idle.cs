// A line that does nothing yet is refused all the same where what it reads is Unity's own (identity-idle-lines has the
// ones that aren't): a component of Unity's, an object only a [View] turns, a local a line of Unity's reads. And so is
// one that moves an object no other line says is the match's.
using System.Collections.Generic;
using PurrNet.Cheetah;
using UnityEngine;

public partial class Idle : SimulatedIdentity
{
    public int joined;
    public Renderer body;
    public List<Renderer> bodies;
    public Animator animator;
    public List<Transform> points, models;
    public GameObject gameOver, burst;

    [On<Events.PlayerJoined>]
    void Joined(Events.PlayerJoined e)
    {
        joined++;
        var a = body; // expect: PCS0548
        var b = bodies[0].transform.position; // expect: PCS0548
        var c = animator; // expect: PCS0548
        var d = points[0].GetComponent<Renderer>(); // expect: PCS0548
        var over = gameOver; // expect: PCS0548
        var fx = burst; // expect: PCS0548
        fx.GetComponent<ParticleSystem>().Play(); // expect: PCS0548
        models[0].localPosition = Vector3.up; // expect: PCS0548
    }

    [View]
    void Show() => gameOver.SetActive(joined > 1);
}
