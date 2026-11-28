using System;
using System.Text.RegularExpressions;

public static class VersionLogic
{
    public static string GenerateVersionPatch(string patchType, string prerelease, bool canRelease)
    {
        patchType = (patchType ?? string.Empty).ToLowerInvariant();
        prerelease = (prerelease ?? string.Empty).ToLowerInvariant();

        if (prerelease == "alpha") return "-alpha";
        if (prerelease == "beta") return "-beta";
        if (prerelease == "rc") return "-rc";

        if (patchType.StartsWith("dev", StringComparison.Ordinal)) return "-alpha";
        if (patchType.StartsWith("a", StringComparison.Ordinal)) return "-alpha";
        if (patchType.StartsWith("b", StringComparison.Ordinal)) return "-beta";
        if (patchType.StartsWith("pre", StringComparison.Ordinal)) return "-preview";
        if (patchType == "rc" || patchType.Contains("can", StringComparison.Ordinal)) return "-rc";

        return canRelease ? string.Empty : "-preview";
    }

    public static (string numberVersion, string versionPack, string versionRelease) GenerateVersion(string versionRelease)
    {
        var parts = versionRelease.Split('/');
        if (parts.Length < 2)
            throw new ArgumentException($"Version release name '{versionRelease}' does not contain a valid version number.", nameof(versionRelease));

        var versionParts = parts[1].Split('.');
        if (versionParts.Length < 2)
            throw new ArgumentException($"Version release name '{versionRelease}' does not contain a valid version number.", nameof(versionRelease));

        var versionMajor = string.Join(".", versionParts[..^1]);
        var versionMinor = versionParts[^1];
        var versionPrerelease = GenerateVersionPatch(parts[0], string.Empty, true);
        var numberVersion = $"{versionMajor}.{versionMinor}";
        var versionPack = $"{versionMajor}{versionPrerelease}.{versionMinor}";
        return (numberVersion, versionPack, versionRelease);
    }

    public static (string numberVersion, string versionPack, string versionRelease) GenerateReleaseVersion(string versionRelease) =>
        GenerateVersion(versionRelease);

    public static string GetBuildVersionMajor(string branch)
    {
        var branchParts = branch.Split('/');
        if (branchParts.Length == 0 || !System.Text.RegularExpressions.Regex.IsMatch(branchParts[^1], @"^\d+(\.\d+)*$"))
            throw new ArgumentException($"Branch name '{branch}' does not contain a valid version number.", nameof(branch));

        return branchParts[^1];
    }

    public static (string numberVersion, string versionPack, string versionRelease) GenerateBuildVersion(string branch, string prerelease, int lastMinorVersion)
    {
        var versionMajor = GetBuildVersionMajor(branch);
        var patchType = string.Concat(branch.Split('/')[..^1]);
        var nextMinorVersion = lastMinorVersion + 1;
        var versionPrerelease = GenerateVersionPatch(patchType, prerelease, false);
        var numberVersion = $"{versionMajor}.{nextMinorVersion}";
        var versionPack = $"{versionMajor}{versionPrerelease}.{nextMinorVersion}";
        var versionRelease = $"{patchType}/{versionMajor}.{nextMinorVersion}";
        return (numberVersion, versionPack, versionRelease);
    }

    public static (string versionNumber, string versionPack, string versionRelease) GenerateBuildVersion(string branch, string prerelease)
    {
        var branchPart = branch.Split("/");

        var regex = new Regex(@"^\d+(\.\d+)*$");
        if (branchPart.Count() > 0 && regex.IsMatch(branchPart[^1]))
        {
            var versionMajor = branchPart[^1];
            var patchType = string.Concat(branchPart[..^1]);

            var numberPatchVersion = GetLastMinorVersion(versionMajor) + 1;

            string versionPrerelease = GenerateVersionPatch(patchType, prerelease, false);

            var versionNumber = $"{versionMajor}.{numberPatchVersion}";
            var versionPack = $"{versionMajor}{versionPrerelease}.{numberPatchVersion}";
            var versionRelease = $"{patchType}/{versionMajor}.{numberPatchVersion}";

            GenerateTag(versionRelease);

            return (versionNumber, versionPack, versionRelease);
        }
        else
        {
            throw new Exception($"Branch name '{branch}' does not contain a valid version number.");
        }
    }
}
