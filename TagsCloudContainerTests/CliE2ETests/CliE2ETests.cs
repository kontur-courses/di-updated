using FluentAssertions;
using System.Diagnostics;

namespace TagsCloudContainerTests.CliE2ETests;

public class CliE2ETests
{
    private string _testFileDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "TestFiles");

    private int RunCliWithArguments(string[] args)
    {
        var dllPath = Path.Combine(AppContext.BaseDirectory, "TagsCloudConsoleVisualizator.dll");
        var startInfo = new ProcessStartInfo("dotnet")
        {
            UseShellExecute = false,
            RedirectStandardError = true,
            WorkingDirectory = AppContext.BaseDirectory
        };
        startInfo.ArgumentList.Add(dllPath);
        foreach (var arg in args)
            startInfo.ArgumentList.Add(arg);
        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Не удалось запустить CLI-процесс.");
        using var stderrTask = process.StandardError.ReadToEndAsync();
        using var cancellationToken = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        try
        {
            process.WaitForExitAsync(cancellationToken.Token).GetAwaiter().GetResult();
        }
        catch (OperationCanceledException)
        {
            process.Kill(true);
            throw new TimeoutException("CLI не завершился за 30 секунд.");
        }
        var stderr = stderrTask.GetAwaiter().GetResult();
        TestContext.Out.WriteLine($"ExitCode: {process.ExitCode}");
        TestContext.Out.WriteLine($"STDERR: {stderr}");
        return process.ExitCode;
    }

    private void CreateTxtTestFileWithContent(string[] contentWords)
    {
        var testFilePath = Path.Combine(_testFileDir, "input.txt");
        File.WriteAllText(testFilePath, string.Join(Environment.NewLine, contentWords));
    }

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        Directory.CreateDirectory(_testFileDir);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        if (Directory.Exists(_testFileDir))
            Directory.Delete(_testFileDir, true);
    }

    [TearDown]

    public void TearDown()
    {
        if (File.Exists(Path.Combine(_testFileDir, "input.txt")))
            File.Delete(Path.Combine(_testFileDir, "input.txt"));
    }

    [Test]
    public void TestCliWithoutOptions()
    {
        CreateTxtTestFileWithContent(new[] { "cloud", "tags", "контур", "пельмешки" });
        var args = new[] { $"{_testFileDir}/input.txt", _testFileDir};
        RunCliWithArguments(args).Should().Be(0);
    }

    [Test]
    public void TestCliWithFontOption()
    {
        CreateTxtTestFileWithContent(new[] { "cloud", "tags", "контур", "пельмешки" });
        var args = new[] { $"{_testFileDir}/input.txt", _testFileDir,
            "--font", "Arial" };
        RunCliWithArguments(args).Should().Be(0);
    }

    [Test]
    public void TestCliWithFontSizeOptions()
    {
        CreateTxtTestFileWithContent(new[] { "cloud", "tags", "контур", "пельмешки" });
        var args = new[] { $"{_testFileDir}/input.txt", _testFileDir,
            "--minfontsize", "30",
            "--maxfontsize", "50" };
        RunCliWithArguments(args).Should().Be(0);
    }

    [Test]
    public void TestCliWithImageSizeOptions()
    {
        CreateTxtTestFileWithContent(new[] { "cloud", "tags", "контур", "пельмешки" });
        var args = new[] { $"{_testFileDir}/input.txt", _testFileDir,
            "--width", "150",
            "--height", "300" };
        RunCliWithArguments(args).Should().Be(0);
    }

    [Test]
    public void TestCliWithColorOptions()
    {
        CreateTxtTestFileWithContent(new[] { "cloud", "tags", "контур", "пельмешки" });
        var args = new[] { $"{_testFileDir}/input.txt", _testFileDir,
            "--textcolor", "Red",
            "--bgcolor", "Green" };
        RunCliWithArguments(args).Should().Be(0);
    }

    [Test]
    public void TestCliWithCircularCloudLayouterOptions()
    {
        CreateTxtTestFileWithContent(new[] { "cloud", "tags", "контур", "пельмешки" });
        var args = new[] { $"{_testFileDir}/input.txt", _testFileDir,
            "--spiralstep", "1.1",
            "--radiusoffset", "3.5",
            "--indent", "10"};
        RunCliWithArguments(args).Should().Be(0);
    }

    [Test]
    public void TestCliWithOutputFileOptions()
    {
        CreateTxtTestFileWithContent(new[] { "cloud", "tags", "контур", "пельмешки" });
        var args = new[] { $"{_testFileDir}/input.txt", _testFileDir,
            "--outputformat", "jpg",
            "--outputfilename", "out2" };
        RunCliWithArguments(args).Should().Be(0);
    }

    [Test]
    public void TestCliWithAllOptions()
    {
        CreateTxtTestFileWithContent(new[] { "cloud", "tags", "контур", "пельмешки", "соЧёк", "ТунЕЦ", "кот" });
        var args = new[] { $"{_testFileDir}/input.txt", _testFileDir,
            "--font", "Calibri",
            "--minfontsize", "26",
            "--maxfontsize", "38",
            "--width", "1500",
            "--height", "3100",
            "--textcolor", "Black",
            "--bgcolor", "Blue",
            "--spiralstep", "1.9",
            "--radiusoffset", "2.8",
            "--indent", "2",
            "--outputformat", "bmp",
            "--outputfilename", "out3" };
        RunCliWithArguments(args).Should().Be(0);
    }
}
