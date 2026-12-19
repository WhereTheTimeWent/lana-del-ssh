using LanaDelSsh.Services;
using Xunit;

namespace LanaDelSsh.Tests;

public class SshCommandTests
{
    [Theory]
    [InlineData(22, false, "ssh user@host")]
    [InlineData(222, false, "ssh -p 222 user@host")]
    [InlineData(22, true, "ssh -o StrictHostKeyChecking=no user@host")]
    [InlineData(222, true, "ssh -p 222 -o StrictHostKeyChecking=no user@host")]
    public void Build_PutsOptionsBeforeHost(int port, bool ignoreHostKey, string expected)
    {
        Assert.Equal(expected, SshCommand.Build("user@host", port, ignoreHostKey));
    }

    [Theory]
    [InlineData(22, "")]
    [InlineData(222, "-p 222")]
    public void GetPortArgument_EmptyForDefaultPort(int port, string expected)
    {
        Assert.Equal(expected, SshCommand.GetPortArgument(port));
    }
}
