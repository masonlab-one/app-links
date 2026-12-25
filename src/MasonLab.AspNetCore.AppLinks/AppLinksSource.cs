namespace MasonLab.AspNetCore.AppLinks;

/// <summary>
/// Where the options came from, so validation messages name keys the app has: the bound section's path (empty for the
/// configuration root), or null when they were set in code.
/// </summary>
internal sealed record AppLinksSource(string? SectionPath);
