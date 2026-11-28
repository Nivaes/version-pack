#load "RunCommand.csx"
#load "GenerateVersionPatch.csx"
#load "GetLastMinorVersion.csx"
(string versionNumber, string versionPack, string versionRelease) GenerateBuildVersion(string branch, string prerelease)
{
    var versionMajor = VersionLogic.GetBuildVersionMajor(branch);
    var result = VersionLogic.GenerateBuildVersion(branch, prerelease, GetLastMinorVersion(versionMajor));
    GenerateTag(result.versionRelease);
    return result;
}
