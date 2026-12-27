using PurrNet.Cheetah;
using UnityEngine;

// A text's last character by `^1`, and a Rect's parts set each on its own: its place and its size
public class Zone : SimulatedIdentity
{
    public string text = "abc";
    public char last;
    public Rect area;

    [Simulate]
    void Read()
    {
        if (text.Length > 0) last = text[^1];
    }

    [Simulate]
    void Parts()
    {
        area.position = new Vector2(1f, 2f);
        area.size += new Vector2(1f, 0f);
        area.center = Vector2.one;
    }
}
