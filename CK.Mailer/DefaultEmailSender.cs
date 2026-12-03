using CK.AppIdentity;
using CK.Core;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using System.Threading.Tasks;

namespace CK.Mailer;

/// <summary>
/// The <see cref="IDefaultEmailSender"/>: the default sender of the root party (see <see cref="MailSenders.Default"/>),
/// resolved when a mail is sent.
/// </summary>
/// <remarks>
/// Without generated code, call <see cref="AddDefaultEmailSender"/>.
/// </remarks>
public sealed class DefaultEmailSender : IDefaultEmailSender
{
    readonly ApplicationIdentityService _root;

    /// <summary>
    /// Initializes the default sender of the root party.
    /// </summary>
    /// <param name="root">The application identity service.</param>
    public DefaultEmailSender( ApplicationIdentityService root ) => _root = root;

    /// <inheritdoc />
    public Task<SendResponse> SendAsync( IActivityMonitor monitor, SimpleEmail email, CancellationToken token = default )
    {
        return _root.GetMailSender( null ).SendAsync( monitor, email, token );
    }

    /// <summary>
    /// Registers the default email sender service (when no generated code registers it).
    /// </summary>
    /// <param name="services">The service collection to which the default email sender will be added.</param>
    public static void AddDefaultEmailSender( IServiceCollection services ) =>
        services.AddSingleton<IDefaultEmailSender>( s => new DefaultEmailSender( s.GetRequiredService<ApplicationIdentityService>() ) );
}
