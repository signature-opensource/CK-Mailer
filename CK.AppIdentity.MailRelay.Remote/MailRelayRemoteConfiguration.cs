using CK.Core;

namespace CK.AppIdentity.MailRelay;

/// <summary>
/// The configuration model of the Remote side of the "MailRelay" feature: the <c>"MailRelayRemote"</c> section of a remote
/// that is a relay of its local party (see <see cref="RemoteMailRelayFeatureDriver"/>).
/// </summary>
[ConfigurationModel]
public sealed class MailRelayRemoteConfiguration : IConfigurationModel
{
    /// <summary>
    /// Gets the name of the sender of the relay that sends the mails of the local party. Null (or empty): the relay
    /// chooses (its own <c>"MailRelay": { "Sender" }</c>, else its default sender).
    /// </summary>
    public string? Sender { get; init; }
}
