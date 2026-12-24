using CK.Core;

namespace CK.AppIdentity.MailRelay;

/// <summary>
/// The configuration model of the Local side of the "MailRelay" feature: the <c>"MailRelay"</c> section of a local party
/// that is a relay (see <see cref="LocalMailRelayFeatureDriver"/>).
/// </summary>
[ConfigurationModel]
public sealed class MailRelayConfiguration : IConfigurationModel
{
    /// <summary>
    /// Gets the sender of the relay used when the caller names none (a sender of its "MailSender" feature). Null (or
    /// empty): the relay's default sender.
    /// </summary>
    public string? Sender { get; init; }
}
