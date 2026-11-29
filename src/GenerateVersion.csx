#load "GenerateVersionTools.csx"

using System.Text.RegularExpressions;

public static class GenerateVersion
{
    public static (string versionNumber, string versionPack, string versionRelease) GenerateBuildVersion(string branch, string prerelease)
    {
        CheckBranchVersionComponents(branch);

        var branchPart = branch.Split("/");
        var regex = new Regex("^[0-9]+([.][0-9]+)*$");
        if (branchPart.Length > 0 && regex.IsMatch(branchPart[^1]))
        {
            var versionMajor = branchPart[^1];
            var patchType = string.Concat(branchPart[..^1]);

            var numberPatchVersion = GetLastMinorVersion(versionMajor) + 1;

            string versionPrerelease = GenerateVersionPatch(patchType, prerelease, false, true);

            var versionNumber = $"{versionMajor}.{numberPatchVersion}";
            var versionPack = $"{versionMajor}{versionPrerelease}.{numberPatchVersion}";
            var versionRelease = $"{patchType}/{versionMajor}.{numberPatchVersion}";

            return (versionNumber, versionPack, versionRelease);
        }
        else
        {
            throw new Exception($"Branch name '{branch}' does not contain a valid version number.");
        }
    }

    public static (string versionNumber, string versionPack, string versionRelease) GenerateReleaseVersion(string versionRelease, bool isPrerelease)
    {
        var versionReleasePatch = versionRelease.Split("/");
        if (versionReleasePatch.Length > 1)
        {
            var patchType = versionReleasePatch[0];
            var version = versionReleasePatch[1];
            var versionPatch = version.Split(".");
            var versionMajor = string.Join(".", versionPatch[..^1]);
            var versionMinor = versionPatch[^1];

            string versionPrerelease = GenerateVersionPatch(patchType, "", true, isPrerelease);

            var versionNumber = $"{versionMajor}.{versionMinor}";
            var versionPack = $"{versionMajor}{versionPrerelease}.{versionMinor}";

            return (versionNumber, versionPack, versionRelease);
        }
        else
        {
            throw new ArgumentException($"Version release name '{versionRelease}' does not contain a valid version number.");
        }
    }

    public static int GetLastMinorVersion(string versionMajor)
    {
        var lastVersions = GenerateVersionTools.RunCommand("git", $"ls-remote --tags origin {versionMajor}.*");

        if (string.IsNullOrWhiteSpace(lastVersions))
            return 0;

        var versions = lastVersions
            .Split((char)10, StringSplitOptions.RemoveEmptyEntries);

        var version = versions
            .Select(tagName =>
            {
                var tagNameSplit = tagName.Split('.');
                if (tagNameSplit.Count() > 0)
                {
                    if (int.TryParse(tagNameSplit[^1], out int version))
                        return version;
                }
                return -1;
            })
            .Distinct()
            .Max();

        return version;
    }

    public static string GenerateVersionPatch(string patchType, string prerelease, bool canRelease, bool isPrerelease)
    {
        patchType = patchType.ToLower();
        prerelease = prerelease.ToLower();

        if (prerelease == "alpha")
            return $"-alpha";
        else if (prerelease == "beta")
            return $"-beta";
        else if (prerelease == "rc")
            return $"-rc";

        if (patchType.StartsWith("dev"))
            return $"-alpha";
        else if (patchType.StartsWith("a"))
            return $"-alpha";
        else if (patchType.StartsWith("b"))
            return $"-beta";
        else if (patchType.StartsWith("pre"))
            return "-preview";
        else if (patchType == "rc" || patchType.Contains("can"))
            return $"-rc";

        if (canRelease && !isPrerelease)
            return $"";
        else
            return $"-preview";
    }

    public static void CheckBranchVersionComponents(string branch)
    {
        if (!string.IsNullOrWhiteSpace(branch))
        {
            var version = branch.Split('/')[^1];
            if (Regex.IsMatch(version, "^[0-9]+[.][0-9]+[.][0-9]+$"))
                return;
        }

        throw new ArgumentException($"The branch name {branch} is not valid.");
    }
}
