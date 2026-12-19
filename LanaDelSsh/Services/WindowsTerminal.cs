using System;
using System.Diagnostics;

namespace LanaDelSsh.Services;

/// <summary>Builds the start info for commands that run in a Windows console window.</summary>
public static class WindowsTerminal
{
    /// <summary>
    /// Starts in the user profile instead of inheriting the app's working directory. The inherited one is
    /// the install folder, which Windows keeps locked while the window is open, so setup cannot replace it.
    /// </summary>
    public static ProcessStartInfo CreateStartInfo(string arguments) => new()
    {
        FileName = "cmd.exe",
        Arguments = arguments,
        WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        UseShellExecute = true
    };
}
