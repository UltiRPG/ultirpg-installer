using System.IO;
using UltiRpgInstaller.Services;
using Xunit;

namespace UltiRpgInstaller.Tests;

public sealed class IrisConfigServiceTests : IDisposable
{
    private const string Pack = "ComplementaryUnbound_r5.10.1.zip";

    private readonly string _tempDir = Path.Combine(
        Path.GetTempPath(),
        "ultirpg-iris-test-" + Guid.NewGuid().ToString("N"));

    private string ConfigPath => Path.Combine(_tempDir, "config", "iris.properties");

    [Theory]
    [InlineData(null, "shaderPack=" + Pack + "\n")]
    [InlineData("enableShaders=false\nshaderPack=\n", "enableShaders=false\nshaderPack=" + Pack + "\n")]
    [InlineData("enableShaders=true\nshaderPack=Other.zip\n", "enableShaders=true\nshaderPack=Other.zip\n")]
    public async Task ApplyDefaultShaderPackAsync_OnlyFillsMissingSelection(string? existing, string expected)
    {
        if (existing is not null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
            File.WriteAllText(ConfigPath, existing);
        }

        await new IrisConfigService().ApplyDefaultShaderPackAsync(_tempDir, Pack);

        Assert.Equal(expected, File.ReadAllText(ConfigPath));
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }
}
