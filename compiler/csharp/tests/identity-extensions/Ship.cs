using System.Collections.Generic;
using PurrNet.Cheetah;

public class Cargo { public int count; }
public struct Place { public int row; }

public sealed class Ship : SimulatedIdentity
{
    public Race race;
    public int credits;
    public List<int> scores = new List<int>();
    public Cargo cargo = new Cargo();
}
