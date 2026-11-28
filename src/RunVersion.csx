#load "GenerateVersion.csx"

public (string numberVersion, string versionPack, string versionRelease) RunVersion(string prerelease, string version)
{
    if(string.IsNullOrWhiteSpace(version))
    {
        var branch = RunCommand("git", "rev-parse --abbrev-ref HEAD");
        return GenerateVersion.GenerateBuildVersion(branch, prerelease);
    }
    if(!string.IsNullOrWhiteSpace(version))
    {
        return GenerateVersion.GenerateReleaseVersion(version);
    }
    else
    {
        throw new Exception($"No valid input provided. Please provide either a prerelease or version.");
    }
}