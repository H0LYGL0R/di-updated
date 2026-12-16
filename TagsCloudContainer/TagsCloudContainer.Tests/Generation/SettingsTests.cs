using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Tests.Generation;

[TestFixture]
public class SettingsTests
{
    [TestCase(-1)]
    [TestCase(0)]
    public void PreprocessingSettings_ShouldThrow_WhenMaxWordsCountIsNotPositive_Test(int limit)
    {
        var createSettings = () => new PreprocessingSettings([], limit);

        createSettings
            .Should()
            .Throw<ArgumentOutOfRangeException>();
    }

    [TestCase(12f, 12f)]
    [TestCase(12f, 10f)]
    [TestCase(0f, 12f)]
    [TestCase(float.NaN, 12f)]
    [TestCase(12f, float.PositiveInfinity)]
    public void FontSettings_ShouldThrow_WhenSizeRangeIsInvalid_Test(float min, float max)
    {
        var createSettings = () => new FontSettings("Arial", min, max, "linear");

        createSettings
            .Should()
            .Throw<ArgumentOutOfRangeException>();
    }

    [TestCase(0, 1, 1)]
    [TestCase(1, 0, 1)]
    [TestCase(1, 1, 0)]
    [TestCase(double.PositiveInfinity, 1, 1)]
    [TestCase(1, double.NaN, 1)]
    public void LayoutSettings_ShouldThrow_WhenStepOrRowWidthIsInvalid_Test(double distance, double angle, int width)
    {
        var createSettings = () => new LayoutSettings("rows", distance, angle, width);

        createSettings
            .Should()
            .Throw<ArgumentOutOfRangeException>();
    }

    [TestCase(0, 1)]
    [TestCase(1, 0)]
    [TestCase(-1, 1)]
    public void RenderSettings_ShouldThrow_WhenImageSizeIsInvalid_Test(int width, int height)
    {
        var createSettings = () => new RenderSettings(new Size(width, height), Color.White, [Color.Black], "cyclic");

        createSettings
            .Should()
            .Throw<ArgumentOutOfRangeException>();
    }
}
