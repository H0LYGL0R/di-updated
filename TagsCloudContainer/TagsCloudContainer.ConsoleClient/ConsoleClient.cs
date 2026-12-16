using CommandLine;
using TagsCloudContainer.Core.Generation;

namespace TagsCloudContainer.ConsoleClient;

public sealed class ConsoleClient(OptionsConverter optionsConverter, ITagCloudGenerator generator)
{
    public const int SuccessExitCode = 0;
    public const int FailureExitCode = 1;

    public int Run(IEnumerable<string> args, TextWriter output, TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        using var parser = new Parser(settings => settings.HelpWriter = error);
        return parser
            .ParseArguments<Options>(args)
            .MapResult(options => Generate(options, output, error), _ => FailureExitCode);
    }

    private int Generate(Options options, TextWriter output, TextWriter error)
    {
        try
        {
            var request = optionsConverter.Convert(options);
            generator.Generate(request);

            output.WriteLine($"Tag cloud saved to '{Path.GetFullPath(request.OutputPath)}'");
            return SuccessExitCode;
        }
        catch (Exception exception)
        {
            error.WriteLine(exception.Message);
            return FailureExitCode;
        }
    }
}
