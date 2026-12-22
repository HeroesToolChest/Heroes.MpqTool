using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Heroes.MpqTool.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net10_0)]
public class MpqBenchmarks
{
    private readonly string _replaysFolder = "Replays";
    private readonly string _replayFile = "replayFile2.StormR";
    private readonly string _s2maFile = "mapModFile1.s2ma";

    [Benchmark]
    public void ParseReplay()
    {
        MpqHeroesFile.Open(Path.Join(_replaysFolder, _replayFile));
    }

    [Benchmark]
    public void ParseS2ma()
    {
        MpqHeroesFile.Open(Path.Join(_replaysFolder, _s2maFile));
    }

    [Benchmark]
    public void DecompressReplay()
    {
        DecompressAll(_replayFile);
    }

    [Benchmark]
    public void DecompressS2ma()
    {
        DecompressAll(_s2maFile);
    }

    private void DecompressAll(string file)
    {
        using MpqHeroesArchive archive = MpqHeroesFile.Open(Path.Join(_replaysFolder, file));

        foreach (MpqHeroesArchiveEntry entry in archive.MpqArchiveEntries)
        {
            if (entry.Exists)
                archive.DecompressEntry(entry).Dispose();
        }
    }
}
