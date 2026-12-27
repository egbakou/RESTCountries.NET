using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace RESTCountries.NET.DataGenerator;

internal static class GitHistory
{
    private const char ByteOrderMark = '﻿';

    public static async Task<string> ReadFirstFileAsync(string repositoryRoot, string gitRef, IReadOnlyList<string> candidatePaths, CancellationToken cancellationToken)
    {
        List<string> errors = [];
        foreach (var path in candidatePaths)
        {
            var result = await ShowFileAsync(repositoryRoot, $"{gitRef}:{path}", cancellationToken);
            if (result.ExitStatus.ExitCode is 0)
            {
                return result.StandardOutput.TrimStart(ByteOrderMark);
            }

            errors.Add(result.StandardError.Trim());
        }

        throw new InvalidDataException($"Cannot read {string.Join(" or ", candidatePaths)} at '{gitRef}': {string.Join(" ", errors)}");
    }

    private static async Task<ProcessTextOutput> ShowFileAsync(string repositoryRoot, string objectName, CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo("git", ["show", objectName])
        {
            WorkingDirectory = repositoryRoot,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
        };

        try
        {
            return await Process.RunAndCaptureTextAsync(startInfo, cancellationToken);
        }
        catch (Win32Exception exception)
        {
            throw new InvalidDataException($"--since needs git on the PATH: {exception.Message}");
        }
    }
}
