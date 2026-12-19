using System.Globalization;

internal sealed record InitOptions(string[] Command, TimeSpan GracePeriod)
{
    public static bool TryParse(string[] args, out InitOptions? options, out string error)
    {
        options = null;
        error = "Invalid arguments.";

        var gracePeriod = TimeSpan.FromSeconds(10);
        var index = 0;

        while (index < args.Length && args[index] != "--")
        {
            var option = args[index++];
            if (option is "-h" or "--help")
            {
                error = string.Empty;
                return true;
            }

            if (option != "--grace-period" || index >= args.Length ||
                !double.TryParse(args[index++], NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) ||
                double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < 0 || seconds > 3600)
            {
                return false;
            }

            gracePeriod = TimeSpan.FromSeconds(seconds);
        }

        if (index >= args.Length || args[index] != "--" || index + 1 >= args.Length)
        {
            error = "The command must follow the `--` separator.";
            return false;
        }

        options = new InitOptions(args[(index + 1)..], gracePeriod);
        error = string.Empty;
        return true;
    }

    public static void PrintUsage(TextWriter output)
    {
        output.WriteLine("Usage: saininit [--grace-period SECONDS] -- PROGRAM [ARGS...]");
        output.WriteLine("The default shutdown grace period is 10 seconds.");
    }
}
