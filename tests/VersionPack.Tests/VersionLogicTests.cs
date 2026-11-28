using Xunit;

public class VersionPackTests
{
    [Theory]
    [InlineData("dev", "-alpha")]
    [InlineData("alpha", "-alpha")]
    [InlineData("beta", "-beta")]
    [InlineData("preview", "-preview")]
    [InlineData("rc", "-rc")]
    [InlineData("candidate", "-rc")]
    [InlineData("release", "-preview")]
    public void BranchPrefixSelectsDocumentedPrerelease(string branch, string expected)
    {
        Assert.Equal(expected, GenerateVersion.GenerateVersionPatch(branch, "", false));
    }

    [Theory]
    [InlineData("alpha", "-alpha")]
    [InlineData("BETA", "-beta")]
    [InlineData("rc", "-rc")]
    public void ExplicitPrereleaseOverridesBranch(string prerelease, string expected)
    {
        Assert.Equal(expected, GenerateVersion.GenerateVersionPatch("release", prerelease, false));
    }

    [Theory]
    [InlineData("release/1.2.3", "1.2.3", "1.2.3")]
    [InlineData("beta/1.2.3", "1.2.3", "1.2-beta.3")]
    [InlineData("rc/1.2.3", "1.2.3", "1.2-rc.3")]
    [InlineData("candidate/2.4.0", "2.4.0", "2.4-rc.0")]
    public void GenerateReleaseVersionProducesExpectedOutputs(string input, string number, string pack)
    {
        var result = GenerateVersion.GenerateReleaseVersion(input);

        Assert.Equal(number, result.numberVersion);
        Assert.Equal(pack, result.versionPack);
        Assert.Equal(input, result.versionRelease);
    }

    [Theory]
    [InlineData("1.2.3")]
    [InlineData("release/1")]
    public void GenerateReleaseVersionRejectsInvalidRelease(string input)
    {
        Assert.Throws<ArgumentException>(() => GenerateVersion.GenerateReleaseVersion(input));
    }

    [Theory]
    [InlineData("release/1.2", "", 3, "1.2.4", "1.2-preview.4", "release/1.2.4")]
    [InlineData("beta/1.2", "", 3, "1.2.4", "1.2-beta.4", "beta/1.2.4")]
    [InlineData("dev/2.4", "", 0, "2.4.1", "2.4-alpha.1", "dev/2.4.1")]
    [InlineData("release/1.2", "rc", 7, "1.2.8", "1.2-rc.8", "release/1.2.8")]
    public void GenerateBuildVersionProducesExpectedOutputs(string branch, string prerelease, int lastMinor, string number, string pack, string release)
    {
        var result = GenerateVersion.GenerateBuildVersion(branch, prerelease, lastMinor);

        Assert.Equal(number, result.numberVersion);
        Assert.Equal(pack, result.versionPack);
        Assert.Equal(release, result.versionRelease);
    }

    [Theory]
    [InlineData("main")]
    [InlineData("release/invalid")]
    public void GenerateBuildVersionRejectsBranchWithoutNumericVersion(string branch)
    {
        Assert.Throws<ArgumentException>(() => GenerateVersion.GetBuildVersionMajor(branch));
    }
}
