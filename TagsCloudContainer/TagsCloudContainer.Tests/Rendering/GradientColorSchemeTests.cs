using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Tests.Rendering;

[TestFixture]
public class GradientColorSchemeTests
{
    private readonly GradientColorScheme scheme = new();

    
    [Test]
    public void PickColors_ShouldUseFirstColor_ForMostFrequentWord_Test()
    {
        var tags = CreateTags(10, 1);

        scheme
            .PickColors(tags, [Color.Red, Color.Blue])
            .First()
            .Should()
            .Be(Color.FromArgb(Color.Red.ToArgb()));
    }

    [Test]
    public void PickColors_ShouldUseLastColor_ForRarestWord_Test()
    {
        var tags = CreateTags(10, 1);

        scheme
            .PickColors(tags, [Color.Red, Color.Blue])
            .Last()
            .Should()
            .Be(Color.FromArgb(Color.Blue.ToArgb()));
    }

    [Test]
    public void PickColors_ShouldUseIntermediatePaletteColors_ForIntermediateFrequency_Test()
    {
        var tags = CreateTags(9, 5, 1);

        scheme
            .PickColors(tags, [Color.Red, Color.Green, Color.Blue])
            .ElementAt(1)
            .Should()
            .Be(Color.FromArgb(Color.Green.ToArgb()));
    }

    private static List<Tag> CreateTags(params int[] frequencies)
    {
        return frequencies
            .Select((frequency, index) =>
                new Tag($"слово{index}", frequency, 10, new Rectangle(index * 10, 0, 10, 10)))
            .ToList();
    }
}
