namespace Scarp.AutoFarm.Models;

public sealed class FarmSession
{
    public DateTime StartedAt { get; set; }
    public DateTime EndedAt { get; set; }
    public string Server { get; set; } = "TR Ezel";
    public string Character { get; set; } = "";
    public string Area { get; set; } = "";
    public long YangEarned { get; set; }
    public long YangSpent { get; set; }
    public long NetYang => YangEarned - YangSpent;
    public TimeSpan Duration => EndedAt - StartedAt;
}
