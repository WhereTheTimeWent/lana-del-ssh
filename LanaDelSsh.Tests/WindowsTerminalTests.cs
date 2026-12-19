using LanaDelSsh.Services;
using System;
using Xunit;

namespace LanaDelSsh.Tests;

public class WindowsTerminalTests
{
    [Fact]
    public void CreateStartInfo_StartsInUserProfile()
    {
        var info = WindowsTerminal.CreateStartInfo("/c ssh user@host");

        Assert.Equal(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), info.WorkingDirectory);
        Assert.NotEqual(string.Empty, info.WorkingDirectory);
    }

    [Fact]
    public void CreateStartInfo_RunsArgumentsInCmd()
    {
        var info = WindowsTerminal.CreateStartInfo("/c ssh user@host");

        Assert.Equal("cmd.exe", info.FileName);
        Assert.Equal("/c ssh user@host", info.Arguments);
        Assert.True(info.UseShellExecute);
    }
}
