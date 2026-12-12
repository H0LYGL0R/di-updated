using System.Drawing;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Core.Rendering;

public sealed class GradientColorScheme : IColorScheme
{
    public const string SchemeName = "gradient";

    public string Name => SchemeName;

    public IReadOnlyList<Color> PickColors(IReadOnlyList<Tag> tags, IReadOnlyList<Color> palette)
    {
        ArgumentNullException.ThrowIfNull(tags);
        ArgumentNullException.ThrowIfNull(palette);
        
        if (palette.Count == 0)
            throw new ArgumentException("Palette should contain at least one color", nameof(palette));

        if (tags.Count == 0)
            return [];

        var maxFrequency = tags.Max(tag => tag.Frequency);
        
        var minFrequency = tags.Min(tag => tag.Frequency);
        return tags
            .Select(tag => GetColor(tag.Frequency, minFrequency, maxFrequency, palette))
            .ToList();
    }

    private static Color GetColor(int frequency, int minFrequency, int maxFrequency, IReadOnlyList<Color> palette)
    {
        if (minFrequency == maxFrequency)
            return palette[0];

        var rarity = (double)(maxFrequency - frequency) / (maxFrequency - minFrequency);
        var palettePosition = rarity * (palette.Count - 1);
        
        var fromIndex = (int)Math.Floor(palettePosition);
        var toIndex = Math.Min(fromIndex + 1, palette.Count - 1);
        
        var ratio = palettePosition - fromIndex;

        return Interpolate(palette[fromIndex], palette[toIndex], ratio);
    }

    private static Color Interpolate(Color from, Color to, double ratio)
    {
        return Color.FromArgb(
            Interpolate(from.A, to.A, ratio),
            Interpolate(from.R, to.R, ratio),
            Interpolate(from.G, to.G, ratio),
            Interpolate(from.B, to.B, ratio));
    }

    private static int Interpolate(int from, int to, double ratio)
    {
        return (int)Math.Round(from + (to - from) * ratio);
    }
}
