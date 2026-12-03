using CK.Core;

namespace CK.Mailer;

/// <summary>
/// The default sender of the root party (see <see cref="DefaultEmailSender"/>): a singleton service.
/// </summary>
public interface IDefaultEmailSender : IEmailSender, ISingletonAutoService
{
}
