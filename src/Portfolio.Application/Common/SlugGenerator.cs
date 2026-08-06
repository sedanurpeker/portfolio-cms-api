using System.Text.RegularExpressions;

namespace Portfolio.Application.Common;

/// <summary>
/// Derives a URL-safe slug from arbitrary title text. Output is guaranteed to match
/// Project's slug format invariant (lowercase letters, digits, hyphens; no
/// leading/trailing or consecutive hyphens) — any run of non-alphanumeric characters
/// collapses to a single hyphen, which is trimmed from both ends.
/// </summary>
public static class SlugGenerator
{
    private static readonly Regex InvalidChars = new(@"[^a-z0-9]+", RegexOptions.Compiled);

    public static string GenerateFrom(string value)
    {
        var lowered = value.Trim().ToLowerInvariant();
        return InvalidChars.Replace(lowered, "-").Trim('-');
    }
}
