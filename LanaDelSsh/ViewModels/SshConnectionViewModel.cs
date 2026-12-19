using CommunityToolkit.Mvvm.ComponentModel;
using LanaDelSsh.Models;
using LanaDelSsh.Services;
using System;

namespace LanaDelSsh.ViewModels;

/// <summary>
/// Observable wrapper around SshConnection for use in the saved connections list.
/// </summary>
public partial class SshConnectionViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _name;

    [ObservableProperty]
    private string _host;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PortArgument))]
    private int _port;

    /// <summary>The ssh port option shown in the list; empty for the default port.</summary>
    public string PortArgument => SshCommand.GetPortArgument(Port);

    private readonly Guid _id;
    public Guid Id => _id;

    public SshConnectionViewModel(SshConnection model)
    {
        _id = model.Id;
        _name = model.Name;
        _host = model.Host;
        _port = model.Port;
    }

    public SshConnection ToModel() => new()
    {
        Id = _id,
        Name = Name,
        Host = Host,
        Port = Port
    };
}
