using System.Text.Json;
using SensorCorrelation.Services;

if (args.Length != 3)
{
    Console.Error.WriteLine(
        "Usage: SensorCorrelation <sensor1> <sensor2> <output>"
    );

    return 1;
}

try
{
    string firstPath = args[0];
    string secondPath = args[1];
    string outputPath = args[2];

    var pathComparison = OperatingSystem.IsWindows()
        ? StringComparison.OrdinalIgnoreCase
        : StringComparison.Ordinal;

    // Avoid accidentally overwriting either input file.
    if (string.Equals(
            Path.GetFullPath(outputPath),
            Path.GetFullPath(firstPath),
            pathComparison) ||
        string.Equals(
            Path.GetFullPath(outputPath),
            Path.GetFullPath(secondPath),
            pathComparison))
    {
        Console.Error.WriteLine(
            "Output file must be different from the input files."
        );

        return 1;
    }

    var firstReadings = SensorDataReader.Read(firstPath);
    var secondReadings = SensorDataReader.Read(secondPath);

    Console.WriteLine($"Processing {firstPath}");

    var firstValid = SensorDataReader.FilterInvalidReadings(
        firstReadings,
        Console.Error
    );

    Console.WriteLine($"Processing {secondPath}");

    var secondValid = SensorDataReader.FilterInvalidReadings(
        secondReadings,
        Console.Error
    );

    var matches = SensorMatcher.Match(firstValid, secondValid);

    string json = JsonSerializer.Serialize(
        matches,
        new JsonSerializerOptions { WriteIndented = true }
    );

    File.WriteAllText(outputPath, json);

    Console.WriteLine($"Found {matches.Count} matching pairs.");
    Console.WriteLine($"Results written to {outputPath}.");

    return 0;
}
catch (Exception exception) when (
    exception is IOException ||
    exception is UnauthorizedAccessException ||
    exception is FormatException ||
    exception is JsonException ||
    exception is ArgumentException)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}