using System.IO;
using System.Text;

namespace UltiRpgInstaller.Services;

public sealed class IrisConfigService
{
    private const string ShaderPackKey = "shaderPack";

    /// <summary>
    /// Selects the shader pack in Iris only when the player has not chosen one yet.
    /// Every other Iris setting, including enableShaders, is left untouched.
    /// </summary>
    public async Task ApplyDefaultShaderPackAsync(
        string gameDirectory,
        string shaderPackFilename,
        IProgress<string>? log = null,
        CancellationToken ct = default)
    {
        string configDir = Path.Combine(gameDirectory, "config");
        Directory.CreateDirectory(configDir);
        string configPath = Path.Combine(configDir, "iris.properties");

        var lines = new List<string>();
        if (File.Exists(configPath))
        {
            string content = await FileCompat.ReadAllTextAsync(configPath, ct).ConfigureAwait(false);
            lines.AddRange(content.TrimEnd('\r', '\n').Split(["\r\n", "\n"], StringSplitOptions.None));
        }

        string newLine = $"{ShaderPackKey}={shaderPackFilename}";
        int index = lines.FindIndex(l => l.StartsWith(ShaderPackKey + "=", StringComparison.Ordinal));
        if (index >= 0)
        {
            string current = lines[index].Substring(ShaderPackKey.Length + 1).Trim();
            if (current.Length > 0)
            {
                log?.Report($"[유지] 선택된 셰이더팩: {current}");
                return;
            }

            lines[index] = newLine;
        }
        else
        {
            lines.Add(newLine);
        }

        string tempPath = configPath + ".tmp";
        await FileCompat.WriteAllTextAsync(
            tempPath,
            string.Join("\n", lines) + "\n",
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            ct).ConfigureAwait(false);
        FileCompat.MoveOverwrite(tempPath, configPath);

        log?.Report($"기본 셰이더팩 적용 완료 ({shaderPackFilename})");
    }
}
