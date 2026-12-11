using System.Diagnostics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using FluentAssertions;

namespace TagsCloud.App.Tests;

public class CliTests
{
    private DirectoryInfo _directory = null!;
    private string OutputPath => Path.Combine(_directory.FullName, "cloud.png");

    [SetUp]
    public void SetUp() => _directory = Directory.CreateTempSubdirectory();

    [TearDown]
    public void TearDown() => _directory.Delete(recursive: true);

    [Test]
    public void DefaultOptions_DrawWordsOnWhiteBackground()
    {
        var (exitCode, error) = RunCli(["кот", "кот", "собака"]);

        using var image = Image.Load<Rgba32>(OutputPath);
        var pixels = new Rgba32[image.Width * image.Height];
        image.CopyPixelDataTo(pixels);

        exitCode.Should().Be(0, because: error);
        Image.DetectFormat(OutputPath).Name.Should().Be("PNG");
        pixels.Any(pixel => pixel != Color.White.ToPixel<Rgba32>()).Should().BeTrue();
    }

    [Test]
    public void AllWordsFilteredOut_ReportsErrorAndCreatesNoImage()
    {
        var (exitCode, error) = RunCli(["и", "в", "на"], "--allowed-word-classes", "Noun");

        exitCode.Should().Be(1);
        error.Should().Contain("No words left");
        File.Exists(OutputPath).Should().BeFalse();
    }

    private (int ExitCode, string Error) RunCli(string[] words, params string[] options)
    {
        var inputPath = Path.Combine(_directory.FullName, "words.txt");
        File.WriteAllLines(inputPath, words);

        var start = new ProcessStartInfo("dotnet")
        {
            UseShellExecute = false,
            RedirectStandardError = true,
            ArgumentList = { Path.Combine(AppContext.BaseDirectory, "TagsCloud.Cli.dll"), "--input", inputPath, "--output", OutputPath }
        };

        foreach (var option in options)
            start.ArgumentList.Add(option);

        using var process = Process.Start(start)!;
        var errorTask = process.StandardError.ReadToEndAsync();

        var exitedInTime = process.WaitForExit(60_000);

        if (!exitedInTime)
            process.Kill(entireProcessTree: true);

        exitedInTime.Should().BeTrue("the CLI should finish within 60 seconds");

        return (process.ExitCode, errorTask.Result);
    }
}
