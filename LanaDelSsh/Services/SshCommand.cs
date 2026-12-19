namespace LanaDelSsh.Services;

/// <summary>Builds the ssh command line, both for launching a connection and for copying it.</summary>
public static class SshCommand
{
    private const int DefaultPort = 22;

    /// <summary>Returns e.g. "-p 222", or an empty string for the default port.</summary>
    public static string GetPortArgument(int port) => port == DefaultPort ? string.Empty : $"-p {port}";

    /// <summary>Options go before the host because some clients treat everything after it as a remote command.</summary>
    public static string Build(string host, int port, bool ignoreHostKey = false)
    {
        var command = "ssh";
        if (port != DefaultPort) command += $" {GetPortArgument(port)}";
        if (ignoreHostKey) command += " -o StrictHostKeyChecking=no";
        return $"{command} {host}";
    }
}
