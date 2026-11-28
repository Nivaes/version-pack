public static class GenerateVersionTools
{
    public static string GetBranch()
    {
        var branch = RunCommand("git", "rev-parse --abbrev-ref HEAD");
        return branch;
    }

    public static void GenerateTag(string version)
    {
        RunCommand("git", "config --global user.email \"github-action[bot]@github.com\"");
        RunCommand("git", "config --global user.name \"github-action[bot]\"");

        RunCommand("git", $"tag -a {version} -m \"Version {version}\"");

        RunCommand("git", "push origin --tags");
    }

    private static string RunCommand(string cmd, string args)
    {
        using var process = new Process();

        process.StartInfo = new ProcessStartInfo
        {
            FileName = cmd,
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        process.Start();

        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();

        process.WaitForExit();

        Task.WaitAll(outputTask, errorTask);

        var output = outputTask.Result.Trim();
        var error = errorTask.Result.Trim();

        if (!string.IsNullOrWhiteSpace(error))
            Console.Error.WriteLine(error);

        if (process.ExitCode != 0)
            throw new Exception($"'{cmd}' end with code {process.ExitCode}");

        return output;
    }
}
