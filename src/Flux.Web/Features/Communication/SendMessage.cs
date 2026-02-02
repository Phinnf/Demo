using Flux.Web.Common.Results;
using Flux.Web.Domain.Entities;
using Flux.Web.Hubs;
using Flux.Web.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace Flux.Web.Features.Communication;

public record SendMessageCommand(Guid ChannelId, Guid SenderId, string Content) : IRequest<Result<Guid>>;

public class SendMessageHandler : IRequestHandler<SendMessageCommand, Result<Guid>>
{
    private readonly AppDbContext _context;
    private readonly IHubContext<ChatHub> _hubContext;

    public SendMessageHandler(AppDbContext context, IHubContext<ChatHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    public async Task<Result<Guid>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        var message = new Message
        {
            ChannelId = request.ChannelId,
            SenderId = request.SenderId,
            Content = request.Content
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync(cancellationToken);

        // Fetch sender name for the UI update
        var sender = await _context.Users.FindAsync(new object[] { request.SenderId }, cancellationToken);
        var senderName = sender?.UserName ?? "Unknown";

        // Broadcast to SignalR group
        await _hubContext.Clients.Group(request.ChannelId.ToString())
            .SendAsync("ReceiveMessage", new MessageDto(message.Id, message.Content, senderName, message.CreatedAt, message.SenderId), cancellationToken);

        return Result<Guid>.Success(message.Id);
    }
}
