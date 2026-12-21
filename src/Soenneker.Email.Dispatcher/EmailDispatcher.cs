using Microsoft.Extensions.Configuration;
using Soenneker.Email.Dispatcher.Abstract;
using Soenneker.Email.Senders.Abstract;
using Soenneker.Email.Util.Abstract;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Extensions.Configuration;
using Soenneker.Messages.Email;
using Soenneker.Extensions.Task;
using System;

namespace Soenneker.Email.Dispatcher;

/// <inheritdoc cref="IEmailDispatcher" />
public sealed class EmailDispatcher : IEmailDispatcher
{
    private readonly IEmailUtil _emailUtil;
    private readonly IEmailSender _sender;

    private readonly bool _useQueue;

    public EmailDispatcher(IEmailUtil emailUtil, IConfiguration configuration, IEmailSender sender)
    {
        _emailUtil = emailUtil;
        _sender = sender;

        _useQueue = bool.Parse(configuration.GetStringStrict("Email:UseQueue"));
    }

    public ValueTask Dispatch(EmailMessage emailMessage, CancellationToken cancellationToken = default)
    {
        if (!_useQueue)
            return SendDirect(emailMessage, cancellationToken);

        try
        {
            return _emailUtil.PlaceOnQueue(emailMessage, EmailJsonContext.Default, cancellationToken);
        }
        catch (Exception ex)
        {
            // Match async method semantics, including cancellation with the original exception.
            var builder = System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder.Create();
            builder.SetException(ex);
            return builder.Task;
        }
    }

    private async ValueTask SendDirect(EmailMessage emailMessage, CancellationToken cancellationToken)
    {
        if (!await _sender.Send(emailMessage, cancellationToken).NoSync())
            throw new InvalidOperationException("The configured email sender reported that the message was not sent.");
    }
}
