using CommandLine;

namespace TagsCloudContainer.ConsoleClient;

public sealed class Options
{
    [Option('i', "input", Required = true, HelpText = "Text file with one word per line (.txt or .docx)")]
    public string InputPath { get; init; } = string.Empty;

    [Option('o', "output", Required = true, HelpText = "Result image file (.png, .jpg, .jpeg or .bmp)")]
    public string OutputPath { get; init; } = string.Empty;

    [Option("exclude", HelpText = "File with words that must not get into the cloud, one per line")]
    public string? ExcludedWordsPath { get; init; }

    [Option("max-words", HelpText = "Max number of the most frequent words in the cloud")]
    public int? MaxWordsCount { get; init; }

    [Option("font", HelpText = "Font family name, for example Arial")]
    public string? FontFamilyName { get; init; }

    [Option("min-font-size", HelpText = "Font size of the rarest word in pixels")]
    public float? MinFontSize { get; init; }

    [Option("max-font-size", HelpText = "Font size of the most frequent word in pixels")]
    public float? MaxFontSize { get; init; }

    [Option("font-scale", HelpText = "How font size grow with word frequency - linear or logarithm")]
    public string? FontScaleName { get; init; }

    [Option("width", HelpText = "Image width in pixels")]
    public int? ImageWidth { get; init; }

    [Option("height", HelpText = "Image height in pixels")]
    public int? ImageHeight { get; init; }

    [Option("background", HelpText = "Background color name, for example White")]
    public string? BackgroundColorName { get; init; }

    [Option("colors", Separator = ',', HelpText = "Word color names separated by commas, for example Red,Blue")]
    public IEnumerable<string> ColorNames { get; init; } = [];

    [Option("color-scheme", HelpText = "How words are colored - cyclic, frequency or gradient")]
    public string? ColorSchemeName { get; init; }

    [Option("algorithm", HelpText = "Layout algorithm, for example circular or rows")]
    public string? LayoutAlgorithmName { get; init; }

    [Option("spiral-step", HelpText = "Distance between spiral turns in pixels")]
    public double? DistanceBetweenTurns { get; init; }

    [Option("angle-step", HelpText = "Spiral angle step in radians")]
    public double? AngleStepRadians { get; init; }

    [Option("row-width", HelpText = "Row width in pixels for rows algorithm")]
    public int? RowWidth { get; init; }
}
