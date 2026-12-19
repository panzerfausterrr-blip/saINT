using System.Runtime.Versioning;

internal static class Program
{
    [SupportedOSPlatform("linux")]
    private static int Main(string[] args)
    {
        if (!OperatingSystem.IsLinux())
        {
            Console.Error.WriteLine("saininit runs on Linux only.");
            return 1;
        }

        if (!InitOptions.TryParse(args, out var options, out var error))
        {
            Console.Error.WriteLine($"saininit: {error}");
            InitOptions.PrintUsage(Console.Error);
            return 2;
        }

        if (options is null)
        {
            InitOptions.PrintUsage(Console.Out);
            return 0;
        }

        try
        {
            return new ProcessSupervisor(options).Run();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"saininit: {ex.Message}");
            return 1;
        }
    }
}
