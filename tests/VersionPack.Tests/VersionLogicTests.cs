global using System.Text.RegularExpressions;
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
        Assert.Equal(expected, GenerateVersion.GenerateVersionPatch(branch, "", false, false));
    }

    [Theory]
    [InlineData("alpha", "-alpha")]
    [InlineData("BETA", "-beta")]
    [InlineData("rc", "-rc")]
    public void ExplicitPrereleaseOverridesBranch(string prerelease, string expected)
    {
        Assert.Equal(expected, GenerateVersion.GenerateVersionPatch("release", prerelease, false, false));
    }

    [Theory]
    [InlineData("release/1.2.3", "", "1.2.3.6", "1.2.3-preview.6", "release/1.2.3.6")]
    [InlineData("beta/1.2.3", "", "1.2.3.6", "1.2.3-beta.6", "beta/1.2.3.6")]
    [InlineData("dev/2.4.0", "", "2.4.0.6", "2.4.0-alpha.6", "dev/2.4.0.6")]
    [InlineData("release/1.2.3", "rc", "1.2.3.6", "1.2.3-rc.6", "release/1.2.3.6")]
    [InlineData("release/1.2.3", "release", "1.2.3.6", "1.2.3-preview.6", "release/1.2.3.6")]
    public void GenerateBuildVersionTest(string branch, string prerelease, string number, string pack, string release)
    {
        var (versionNumber, versionPack, versionRelease) = GenerateVersion.GenerateBuildVersion(branch, prerelease);

        Assert.Equal(number, versionNumber);
        Assert.Equal(pack, versionPack);
        Assert.Equal(release, versionRelease);
    }

    [Theory]
    [InlineData("release/1.2.3", "1.2.3", "1.2-preview.3", true)]
    [InlineData("release/1.2.3", "1.2.3", "1.2.3", false)]
    [InlineData("beta/1.2.3", "1.2.3", "1.2-beta.3", true)]
    [InlineData("beta/1.2.3", "1.2.3", "1.2-beta.3", false)]
    [InlineData("rc/1.2.3", "1.2.3", "1.2-rc.3", true)]
    [InlineData("rc/1.2.3", "1.2.3", "1.2-rc.3", false)]
    [InlineData("candidate/2.4.0", "2.4.0", "2.4-rc.0", true)]
    [InlineData("candidate/2.4.0", "2.4.0", "2.4-rc.0", false)]
    [InlineData("release/2.5.1.0", "2.5.1.0", "2.5.1-preview.0", true)]
    [InlineData("release/2.5.1.0", "2.5.1.0", "2.5.1.0", false)]
    public void GenerateReleaseVersionTest(string input, string number, string pack, bool isPrerelease)
    {
        var (versionNumber, versionPack, versionRelease) = GenerateVersion.GenerateReleaseVersion(input, isPrerelease);

        Assert.Equal(number, versionNumber);
        Assert.Equal(pack, versionPack);
        Assert.Equal(input, versionRelease);
    }

    [Theory]
    [InlineData("1.3")]
    [InlineData("1.3.3")]
    [InlineData("1")]
    [InlineData("cadidate1.3")]
    [InlineData("release1.3")]
    [InlineData("1.3.2.3.6.5")]
    public void CheckGenerateReleaseVersionTest(string branch)
    {
        Assert.Throws<ArgumentException>(() => GenerateVersion.GenerateReleaseVersion(branch, false));
    }

    [Theory]
    [InlineData("main")]
    [InlineData("release/invalid")]
    public void CheckGenerateBuildVersionTest(string branch)
    {
        Assert.Throws<ArgumentException>(() => GenerateVersion.GenerateBuildVersion(branch, ""));
    }
}
