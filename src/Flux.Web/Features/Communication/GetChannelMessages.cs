using Flux.Web.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Flux.Web.Features.Communication;

public record GetChannelMessagesQuery(Guid ChannelId) : IRequest<List<MessageDto>>;

public record MessageDto(Guid Id, string Content, string SenderName, DateTime CreatedAt, Guid SenderId);

public class GetChannelMessagesHandler : IRequestHandler<GetChannelMessagesQuery, List<MessageDto>>
{
    private readonly AppDbContext _context;

    public GetChannelMessagesHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MessageDto>> Handle(GetChannelMessagesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Messages
            .Where(m => m.ChannelId == request.ChannelId)
            .OrderBy(m => m.CreatedAt)
            .Select(m => new MessageDto(m.Id, m.Content, m.Sender.UserName ?? "Unknown", m.CreatedAt, m.SenderId))
            .ToListAsync(cancellationToken);
    }
}
