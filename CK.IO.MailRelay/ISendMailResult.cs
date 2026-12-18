using CK.Core;
using System.Collections.Generic;

namespace CK.IO.MailRelay;

/// <summary>
/// The result of a <see cref="ISendMailCommand"/>: the mail has been sent when there is no error message.
/// </summary>
public partial interface ISendMailResult : IPoco
{
    /// <summary>
    /// Gets or sets the message identifier given by the relay's sender.
    /// </summary>
    string? MessageId { get; set; }

    /// <summary>
    /// Gets the error messages. Empty on success.
    /// </summary>
    IList<string> ErrorMessages { get; }
}
