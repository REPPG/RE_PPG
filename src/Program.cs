using System.Text.Json;
using RePpg.Audit;

var sourcePath = "SampleMod.cs";
var ppgVersion = "1.27+";

for (var i = 0; i < args.Length; i++)
{
    if (args[i] == "--source" && i + 1 < args.Length) sourcePath = args[++i];
    else if (args[i] == "--ppg" && i + 1 < args.Length) ppgVersion = args[++i];
}

var content = File.Exists(sourcePath) ? File.ReadAllText(sourcePath) : "namespace DemoMod; public class Main {}";
var findings = SafetyFilter.InspectSource(content);

var report = new
{
    loader = "RE_PPG",
    version = "v0.2.68",
    bepInEx = "5.4.23.5",
    compiler = "Microsoft.CodeAnalysis.CSharp (Roslyn)",
    updaterSignature = "RSA-3072",
    targetPpg = ppgVersion,
    sourceFile = sourcePath,
    status = findings.Count == 0 ? "AST_CLEAN" : "TRUST_PROMPT_REQUIRED",
    findings
};

Console.WriteLine(JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
