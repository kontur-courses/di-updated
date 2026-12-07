using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.ConsoleClient;
using TagsCloudContainer.Core.Installers;
using Zenject;
using Client = TagsCloudContainer.ConsoleClient.ConsoleClient;

namespace TagsCloudContainer.Tests.ConsoleClient;

[TestFixture]
public class ConsoleClientTests
{
    private Client client = null!;
    private StringWriter output = null!;
    private StringWriter error = null!;
    private string directory = null!;
    private string inputPath = null!;
    private string outputPath = null!;

    [SetUp]
    public void SetUp()
    {
        var container = new DiContainer();
        TagCloudInstaller.Install(container);
        ConsoleClientInstaller.Install(container);
        client = container.Resolve<Client>();

        output = new StringWriter();
        error = new StringWriter();
        directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(directory);
        inputPath = Path.Combine(directory, "words.txt");
        outputPath = Path.Combine(directory, "cloud.png");
        File.WriteAllLines(inputPath, ["облако", "облако", "тег", "слово"]);
    }

    [TearDown]
    public void TearDown()
    {
        output.Dispose();
        error.Dispose();
        Directory.Delete(directory, recursive: true);
    }

    [Test]
    public void Run_ShouldSaveCloudAndReportPath_WhenArgumentsAreValid_Test()
    {
        var exitCode = client.Run(["-i", inputPath, "-o", outputPath, "--width", "300", "--height", "200"], output, error);

        exitCode
            .Should()
            .Be(Client.SuccessExitCode);
        output
            .ToString()
            .Should()
            .Contain(outputPath);
        using var image = new Bitmap(outputPath);
        image.Size
            .Should()
            .Be(new Size(300, 200));
    }

    [Test]
    public void Run_ShouldFail_WhenRequiredArgumentIsMissing_Test()
    {
        var exitCode = client.Run(["-o", outputPath], output, error);

        exitCode
            .Should()
            .Be(Client.FailureExitCode);
        error
            .ToString()
            .Should()
            .Contain("input");
    }

    [Test]
    public void Run_ShouldFailWithMessage_WhenColorIsUnknown_Test()
    {
        var exitCode = client.Run(["-i", inputPath, "-o", outputPath, "--colors", "Redd"], output, error);

        exitCode
            .Should()
            .Be(Client.FailureExitCode);
        error
            .ToString()
            .Should()
            .Contain("Unknown color 'Redd'");
        File.Exists(outputPath)
            .Should()
            .BeFalse();
    }
}
