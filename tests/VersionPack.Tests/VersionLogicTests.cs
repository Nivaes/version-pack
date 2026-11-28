global using System.Text.RegularExpressions;
using Xunit;

public static class GenerateVersionTools
{
    public static string RunCommand(string command, string arguments)
    {
        var versionPrefix = arguments[(arguments.LastIndexOf(' ') + 1)..].TrimEnd('*');
        return $"test-hash refs/tags/{versionPrefix}3\ntest-hash refs/tags/{versionPrefix}5";
    }
}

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

        Assert.Equal(number, result.versionNumber);
        Assert.Equal(pack, result.versionPack);
        Assert.Equal(input, result.versionRelease);
    }

    [Fact]
    public void GenerateReleaseVersionRejectsValueWithoutBranchSeparator()
    {
        Assert.Throws<Exception>(() => GenerateVersion.GenerateReleaseVersion("1.2.3"));
    }

    [Theory]
    [InlineData("release/1.2", "", "1.2.6", "1.2-preview.6", "release/1.2.6")]
    [InlineData("beta/1.2", "", "1.2.6", "1.2-beta.6", "beta/1.2.6")]
    [InlineData("dev/2.4", "", "2.4.6", "2.4-alpha.6", "dev/2.4.6")]
    [InlineData("release/1.2", "rc", "1.2.6", "1.2-rc.6", "release/1.2.6")]
    public void GenerateBuildVersionProducesExpectedOutputs(string branch, string prerelease, string number, string pack, string release)
    {
        var result = GenerateVersion.GenerateBuildVersion(branch, prerelease);

        Assert.Equal(number, result.versionNumber);
        Assert.Equal(pack, result.versionPack);
        Assert.Equal(release, result.versionRelease);
    }

    [Theory]
    [InlineData("main")]
    [InlineData("release/invalid")]
    public void GenerateBuildVersionRejectsBranchWithoutNumericVersion(string branch)
    {
        Assert.Throws<Exception>(() => GenerateVersion.GenerateBuildVersion(branch, ""));
    }
}
