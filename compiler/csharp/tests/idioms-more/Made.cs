using System;
using System.Collections.Generic;
using System.Linq;
using PurrNet.Cheetah;

public enum Mood { Wander, Chase = 3, Rest }

// Lists, sets and dictionaries read where they're made, with no name of their own: `new[] { 1, 2 }.Contains(hp)`. Each
// has the type C# gives it, whatever its values are written as: `new float[] { 1, 2 }[0] / 2` is a half.
public class Made : SimulatedIdentity
{
    public int ticks;
    public Mood mood;
    public string team = "red";
    public float half = 0.5f;
    public double wide;
    public long big = 2;
    public byte small = 2;

    [Simulate]
    void Count()
    {
        ticks++;
        mood = ticks % 3 == 0 ? Mood.Chase : ticks % 3 == 1 ? Mood.Rest : Mood.Wander;
    }

    public int found;

    [Simulate]
    void Finds()
    {
        int n = ticks % 5;
        found = 0;
        if (new[] { 1, 2 }.Contains(n)) found |= 1;
        if (!new List<int> { 1, 3 }.Contains(n)) found |= 2;
        if (n is 2 or 4) found |= 4;
        if (new[] { Mood.Chase, Mood.Rest }.Contains(mood)) found |= 8;
        if (new List<string> { "red", "blue" }.Contains(team)) found |= 16;
        if (Array.IndexOf(new[] { 4, 3, 2 }, n) > 0) found |= 32;
        if (new List<int> { 4, 3, 2 }.IndexOf(n) == 2) found |= 64;
        if (new HashSet<int> { 1, 2 }.Contains(n)) found |= 128;
        if (new Dictionary<int, string> { { 1, "one" }, { 4, "four" } }.ContainsKey(n)) found |= 256;
        if (new[] { 1, 2 }.Any(one => one > n)) found |= 512;
    }

    public int typed;

    [Simulate]
    void Typed()
    {
        half = ticks % 4 * 0.5f;
        big = ticks % 4;
        small = (byte)(ticks % 4);
        typed = 0;
        if (new List<float> { 1, 2 }.Contains(half)) typed |= 1;
        if (new float[] { 1, 2 }.Contains(half)) typed |= 2;
        if (new List<long> { 1, 2 }.Contains(big)) typed |= 4;
        if (new HashSet<long> { 1, 2 }.Contains(big)) typed |= 8;
        if (new List<int> { small, small }.Contains(ticks % 3)) typed |= 16;
        if (Array.IndexOf(new float[] { 1, 0 }, half) == 1) typed |= 32;
        half = new float[] { 1, 2 }[ticks % 2] / 4;
        wide = new List<double> { 1, 2 }[ticks % 2] / 8;
        big = new long[] { 1, 2 }[ticks % 2] << 40;
    }

    public int read;
    public int rounds;

    [Simulate]
    void Reads()
    {
        read = new[] { 10, 20, 30 }[ticks % 3] + new[] { 1, 2 }.Length + new List<int> { 1, 2, 3 }.Count;
        read += new[] { 10, read, 30 }.Max();
        read += (int)(new Dictionary<int, float> { { 0, 1 }, { 1, 3 } }.GetValueOrDefault(ticks % 2) / 2 * 100);
        foreach (var one in new[] { 4, 5 }) read += one;
        foreach (var one in new float[] { 1, 2 }) read += (int)(one / 2 * 1000);
        int at = ticks % 6;
        rounds = 0;
        while (new List<int> { 2, 3, 4 }.Contains(at))
        {
            at++;
            rounds++;
        }
    }
}
