namespace RePpg.Audit;

public sealed record AuditFinding(string Rule, string Symbol, string Severity);

public static class SafetyFilter
{
    private static readonly (string Rule, string Token, string Severity)[] Rules =
    {
        ("ProcessSpawn", "System.Diagnostics.Process", "RequireTrustPrompt"),
        ("RawSocket", "System.Net.Sockets", "RequireTrustPrompt"),
        ("RegistryWrite", "Microsoft.Win32.Registry", "RequireTrustPrompt"),
    };

    public static List<AuditFinding> InspectSource(string sourceText)
    {
        var findings = new List<AuditFinding>();
        foreach (var (rule, token, sev) in Rules)
        {
            if (sourceText.Contains(token, StringComparison.Ordinal))
            {
                findings.Add(new AuditFinding(rule, token, sev));
            }
        }
        return findings;
    }
}
