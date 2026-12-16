using System.Drawing;
using TagsCloudContainer.Core.Generation;
using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.ConsoleClient;

public sealed class OptionsConverter
{
    public TagCloudRequest Convert(Options options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var maxWordsCount = options.MaxWordsCount ?? PreprocessingSettings.Default.MaxWordsCount;
        var settings = new TagCloudSettings(
            new PreprocessingSettings([], maxWordsCount),
            CreateFontSettings(options),
            CreateLayoutSettings(options),
            CreateRenderSettings(options));

        return new TagCloudRequest(options.InputPath, options.OutputPath, settings, options.ExcludedWordsPath);
    }

    private static FontSettings CreateFontSettings(Options options)
    {
        var defaults = FontSettings.Default;

        return new FontSettings(
            options.FontFamilyName ?? defaults.FamilyName,
            options.MinFontSize ?? defaults.MinSize,
            options.MaxFontSize ?? defaults.MaxSize,
            options.FontScaleName ?? defaults.ScaleName);
    }

    private static LayoutSettings CreateLayoutSettings(Options options)
    {
        var defaults = LayoutSettings.Default;

        return new LayoutSettings(
            options.LayoutAlgorithmName ?? defaults.AlgorithmName,
            options.DistanceBetweenTurns ?? defaults.DistanceBetweenTurns,
            options.AngleStepRadians ?? defaults.AngleStepRadians,
            options.RowWidth ?? defaults.RowWidth);
    }

    private static RenderSettings CreateRenderSettings(Options options)
    {
        var defaults = RenderSettings.Default;

        var imageSize = new Size(
            options.ImageWidth ?? defaults.ImageSize.Width,
            options.ImageHeight ?? defaults.ImageSize.Height);

        var background = options.BackgroundColorName is null
            ? defaults.BackgroundColor
            : ParseColor(options.BackgroundColorName);
        var colors = options.ColorNames.Select(ParseColor).ToList();

        return new RenderSettings(imageSize, background, colors.Count == 0 ? defaults.Palette : colors,
            options.ColorSchemeName ?? defaults.ColorSchemeName);
    }

    private static Color ParseColor(string colorName)
    {
        var color = Color.FromName(colorName.Trim());
        if (!color.IsKnownColor)
            throw new ArgumentException($"Unknown color '{colorName}'");

        return color;
    }
}
