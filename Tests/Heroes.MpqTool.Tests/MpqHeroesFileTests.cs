using System.Buffers.Binary;
using System.Text;

namespace Heroes.MpqTool.Tests;

[TestClass]
public class MpqHeroesFileTests
{
    private readonly string _mpqDirectory = "HeroesMpqFiles";

    [TestMethod]
    public void OpenForReplayFile1Test()
    {
        MpqHeroesArchive mpqHeroesArchive = MpqHeroesFile.Open(Path.Join(_mpqDirectory, "replayFile1.StormR"));

        Assert.HasCount(14, mpqHeroesArchive.MpqArchiveEntries);
        Assert.AreEqual("replay.details", mpqHeroesArchive.MpqArchiveEntries[0].FileName);
        Assert.AreEqual("replay.initData", mpqHeroesArchive.MpqArchiveEntries[1].FileName);
        Assert.AreEqual("replay.server.battlelobby", mpqHeroesArchive.MpqArchiveEntries[2].FileName);
        Assert.AreEqual("replay.game.events", mpqHeroesArchive.MpqArchiveEntries[3].FileName);
        Assert.AreEqual("replay.message.events", mpqHeroesArchive.MpqArchiveEntries[4].FileName);
        Assert.AreEqual("replay.load.info", mpqHeroesArchive.MpqArchiveEntries[5].FileName);
        Assert.AreEqual("replay.sync.events", mpqHeroesArchive.MpqArchiveEntries[6].FileName);
    }

    [TestMethod]
    public void OpenForS2maFile1Test()
    {
        MpqHeroesArchive mpqHeroesArchive = MpqHeroesFile.Open(Path.Join(_mpqDirectory, "mapModFile1.s2ma"));

        Assert.HasCount(66, mpqHeroesArchive.MpqArchiveEntries);
        Assert.AreEqual("t3CellFlags", mpqHeroesArchive.MpqArchiveEntries[0].FileName);
        Assert.AreEqual("DocumentInfo.version", mpqHeroesArchive.MpqArchiveEntries[1].FileName);
        Assert.AreEqual("CellAttribute_Pnp", mpqHeroesArchive.MpqArchiveEntries[2].FileName);
        Assert.AreEqual("CellAttribute_Pde", mpqHeroesArchive.MpqArchiveEntries[3].FileName);
        Assert.AreEqual("Base.StormData\\GameData\\GameUIData.xml", mpqHeroesArchive.MpqArchiveEntries[4].FileName);
        Assert.AreEqual("Objects", mpqHeroesArchive.MpqArchiveEntries[5].FileName);
        Assert.AreEqual("MapInfo", mpqHeroesArchive.MpqArchiveEntries[6].FileName);
    }

    [TestMethod]
    public void Open_EmtpyFileName_ThrowsException()
    {
        Assert.ThrowsExactly<ArgumentException>(() => MpqHeroesFile.Open(string.Empty));
    }

    [TestMethod]
    [DataRow("", DisplayName = "Empty")]
    [DataRow("Standard Data: Test.StormMod\r\n", DisplayName = "Shorter than a header")]
    [DataRow("Standard Data: HeroesTest.StormMod", DisplayName = "Longer than a header")]
    public void Open_NotAnMpqFile_ThrowsException(string content)
    {
        AssertHeaderNotFound(Encoding.UTF8.GetBytes(content));
    }

    [TestMethod]
    public void Open_UserDataHeaderPointsPastEnd_ThrowsException()
    {
        byte[] data = new byte[64];
        "MPQ\x1B"u8.CopyTo(data);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(8), 0x400); // offset of the MPQ header

        AssertHeaderNotFound(data);
    }

    [TestMethod]
    public void Open_ExtendedHeaderIsCutOff_ThrowsException()
    {
        byte[] data = new byte[40]; // a format version 1 header is 44 bytes
        "MPQ\x1A"u8.CopyTo(data);
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(12), 1); // format version

        AssertHeaderNotFound(data);
    }

    private static void AssertHeaderNotFound(byte[] data)
    {
        using MemoryStream stream = new(data);

        MpqHeroesToolException exception = Assert.ThrowsExactly<MpqHeroesToolException>(() => MpqHeroesFile.Open(stream));

        Assert.AreEqual("Could not locate the header", exception.Message);
    }
}
