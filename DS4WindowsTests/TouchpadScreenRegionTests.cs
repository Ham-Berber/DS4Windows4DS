using System.IO;
using System.Xml.Serialization;
using DS4Windows;
using DS4WinWPF.DS4Control.DTOXml;

namespace DS4WindowsTests;

[TestClass]
public class TouchpadScreenRegionTests
{
    private static TouchpadAbsMouseSettings Region() => new()
    {
        useScreenRegion = true,
        regionLeft = 704,
        regionTop = 540,
        regionWidth = 512,
        regionHeight = 384,
    };

    [TestMethod]
    [DataRow(0.0, 0.0, 704, 540)]
    [DataRow(1.0, 0.0, 1215, 540)]
    [DataRow(0.0, 1.0, 704, 923)]
    [DataRow(1.0, 1.0, 1215, 923)]
    [DataRow(0.5, 0.5, 960, 732)]
    [DataRow(-0.5, 1.5, 704, 923)]
    public void TouchPositionStaysInsideRegion(double x, double y,
        int pixelX, int pixelY)
    {
        Region().MapToScreenRegion(x, y, 0, 0, 0, 0, 1920, 1080,
            out double outX, out double outY);

        Assert.AreEqual((pixelX + 0.5) / 1920, outX, 1e-9);
        Assert.AreEqual((pixelY + 0.5) / 1080, outY, 1e-9);
    }

    [TestMethod]
    public void RegionFollowsTheChosenDisplayOrigin()
    {
        // Chosen display sits to the left of the main display.
        Region().MapToScreenRegion(0, 0, -1920, 0, -1920, 0, 3840, 1080,
            out double outX, out double outY);

        Assert.AreEqual(704.5 / 3840, outX, 1e-9);
        Assert.AreEqual(540.5 / 1080, outY, 1e-9);
    }

    [TestMethod]
    public void RegionRoundTripsThroughProfileXml()
    {
        var source = new BackingStore();
        Load("<DS4Windows />", source);
        TouchpadAbsMouseSettings settings = source.touchpadAbsMouse[0];
        settings.useScreenRegion = true;
        settings.regionLeft = 704;
        settings.regionTop = 540;
        settings.regionWidth = 512;
        settings.regionHeight = 384;

        var destination = new BackingStore();
        Load(Save(source), destination);

        TouchpadAbsMouseSettings loaded = destination.touchpadAbsMouse[0];
        Assert.IsTrue(loaded.useScreenRegion);
        Assert.AreEqual(704, loaded.regionLeft);
        Assert.AreEqual(540, loaded.regionTop);
        Assert.AreEqual(512, loaded.regionWidth);
        Assert.AreEqual(384, loaded.regionHeight);
    }

    [TestMethod]
    public void UnusedRegionIsOmittedAndOlderProfilesClearIt()
    {
        var source = new BackingStore();
        Load("<DS4Windows />", source);
        Assert.IsFalse(Save(source).Contains("ScreenRegion"));

        var destination = new BackingStore();
        destination.touchpadAbsMouse[0].useScreenRegion = true;
        destination.touchpadAbsMouse[0].regionLeft = 704;
        Load("<DS4Windows />", destination);

        Assert.IsTrue(destination.touchpadAbsMouse[0].HasDefaultScreenRegion);
    }

    private static XmlSerializer Serializer() =>
        new(typeof(ProfileDTO), ProfileDTO.GetAttributeOverrides());

    private static void Load(string xml, BackingStore destination)
    {
        using var reader = new StringReader(xml);
        var dto = (ProfileDTO)Serializer().Deserialize(reader);
        dto.DeviceIndex = 0;
        dto.MapTo(destination);
    }

    private static string Save(BackingStore source)
    {
        var dto = new ProfileDTO { DeviceIndex = 0 };
        dto.MapFrom(source);
        using var writer = new StringWriter();
        Serializer().Serialize(writer, dto);
        return writer.ToString();
    }
}
