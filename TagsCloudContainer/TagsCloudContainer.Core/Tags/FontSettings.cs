namespace TagsCloudContainer.Core.Tags;

public sealed record FontSettings
{
    public const string DefaultScaleName = LinearFontSizeCalculator.Name;

    public static FontSettings Default { get; } =
        new(DefaultFamilyName, DefaultMinSize, DefaultMaxSize, DefaultScaleName);

    public string FamilyName { get; }
    public float MinSize { get; }
    public float MaxSize { get; }
    public string ScaleName { get; }

    private const string DefaultFamilyName = "Arial";
    private const float DefaultMinSize = 12;
    private const float DefaultMaxSize = 72;

    public FontSettings(string familyName, float minSize, float maxSize, string scaleName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(familyName);
        if (!float.IsFinite(minSize) || minSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(minSize), minSize,
                "Min font size must be positive finite number");
        if (!float.IsFinite(maxSize) || maxSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxSize), maxSize,
                "Max font size must be positive finite number");
        
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(maxSize, minSize);
        
        ArgumentException.ThrowIfNullOrWhiteSpace(scaleName);

        FamilyName = familyName;
        MinSize = minSize;
        MaxSize = maxSize;
        ScaleName = scaleName;
    }
}
