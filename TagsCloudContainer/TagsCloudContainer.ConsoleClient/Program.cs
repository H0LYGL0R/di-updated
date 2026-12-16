using TagsCloudContainer.ConsoleClient.Installers;
using Zenject;

namespace TagsCloudContainer.ConsoleClient;

public static class Program
{
    public static int Main(string[] args) => Run(args, Console.Out, Console.Error);

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        var container = new DiContainer();
        TagCloudInstaller.Install(container);
        ConsoleClientInstaller.Install(container);

        return container
            .Resolve<ConsoleClient>()
            .Run(args, output, error);
    }
}
