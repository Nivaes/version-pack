#load "GenerateVersionPatch.csx"
#load "GetLastMinorVersion.csx"

(string versionNumber, string versionPack, string versionRelease) GenerateReleaseVersion(string versionRelease)
{
    return VersionLogic.GenerateReleaseVersion(versionRelease);
}
