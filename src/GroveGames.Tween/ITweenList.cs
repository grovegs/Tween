using GroveGames.Scheduling;

namespace GroveGames.Tween;

internal interface ITweenList
{
    public int Count { get; }
    public void Update(float[] deltaTimes, int count);
    public bool IsActive(int slot, int version);
    public bool Cancel(int slot, int version);
    public void SetSequenceTimeMode(int sequenceSlot, int sequenceVersion, TimeMode timeMode);
}
