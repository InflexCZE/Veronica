using System.Reflection;
using Keen.VRage.Library.Diagnostics;
using Veronica.Agent;

namespace Veronica;

// Where this Veronica.dll finds its files: an install folder around it (Docs/Tech/Distribution.md),
// or the paths a development build writes into it.
internal static class Install
{
    public const string RuntimeFolder = "Runtime";

    private static readonly string AssemblyDir = Path.GetDirectoryName(typeof(Install).Assembly.Location)!;

    public static bool IsInstalled { get; } =
        string.Equals(Path.GetFileName(AssemblyDir), RuntimeFolder, StringComparison.OrdinalIgnoreCase)
        && File.Exists(Path.Combine(AssemblyDir, "WebQwen.exe"));

    public static string? Root => IsInstalled ? Path.GetDirectoryName(AssemblyDir) : null;

    public static string WebQwenExe => IsInstalled ? Path.Combine(AssemblyDir, "WebQwen.exe") : Metadata("WebQwenExe")!;

    public static string? SkillsDir => IsInstalled ? Path.Combine(Root!, "Skills") : Metadata("SkillsDir");

    public static string? WikiDir => IsInstalled ? Path.Combine(Root!, "Wiki") : Metadata("WikiDir");

    public static string? ModelsDir => IsInstalled ? Path.Combine(Root!, "Models") : null;

    public static string? SetupExe => IsInstalled ? Path.Combine(Root!, Release.ExeAsset) : null;

    // Read once, when the panel is created; a change takes effect at the next Editor start.
    public static SettingsStore Settings => _settings ??= SettingsStore.Load(
        IsInstalled ? Path.Combine(Root!, Agent.Settings.FileName) : null,
        warning => Log.Default.WriteLine($"[Veronica] {LocalModel.AsciiOnly(warning)}"));

    private static SettingsStore? _settings;

    public static SemVer? Version =>
        SemVer.TryParse(typeof(Install).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion, out var v) ? v : null;

    private static string? Metadata(string key) =>
        typeof(Install).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().SingleOrDefault(a => a.Key == key)?.Value;
}
