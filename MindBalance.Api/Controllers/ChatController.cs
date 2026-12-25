using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindBalance.Api.Application.Services;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Data;

namespace MindBalance.Api.Controllers;

[ApiController]
[Route("api/chat")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly MindBalanceDbContext _db;
    private readonly string _secret;

    public ChatController(MindBalanceDbContext db, IConfiguration config)
    {
        _db = db;
        _secret = config["Jwt:Key"] ?? "MindBalanceChatKey";
    }

    private int UserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    private async Task<bool> IsBlocked(int a, int b) =>
        await _db.UserBlocks.AnyAsync(x => (x.BlockerID == a && x.BlockedID == b) || (x.BlockerID == b && x.BlockedID == a));

    [HttpPost("thread")]
    public async Task<IActionResult> OpenThread([FromBody] ChatThread request)
    {
        var me = UserId();
        var user = await _db.Users.FindAsync(me);
        int clientId, therapistId;
        if (user?.UserType == "Therapist")
        {
            therapistId = me;
            clientId = request.ClientID;
        }
        else
        {
            clientId = me;
            therapistId = request.TherapistID;
        }

        if (await IsBlocked(clientId, therapistId))
            return BadRequest(new { success = false, error = "Chat is blocked" });

        var therapist = await _db.Users.FindAsync(therapistId);
        if (therapist == null || therapist.UserType != "Therapist" || therapist.ApprovalStatus != "Approved" || !therapist.IsActive || therapist.IsBanned)
            return BadRequest(new { success = false, error = "This therapist is not available for chat" });

        var thread = await _db.ChatThreads.FirstOrDefaultAsync(t => t.ClientID == clientId && t.TherapistID == therapistId);
        if (thread == null)
        {
            thread = new ChatThread { ClientID = clientId, TherapistID = therapistId, CreatedAt = DateTime.UtcNow };
            _db.ChatThreads.Add(thread);
            await _db.SaveChangesAsync();
        }
        return Ok(new { success = true, data = thread });
    }

    [HttpGet("thread/{threadId:int}")]
    public async Task<IActionResult> Messages(int threadId)
    {
        var me = UserId();
        var thread = await _db.ChatThreads.FindAsync(threadId);
        if (thread == null || (thread.ClientID != me && thread.TherapistID != me))
            return NotFound(new { success = false, error = "Thread not found" });

        var rows = await _db.ChatMessages.Where(m => m.ThreadID == threadId).OrderBy(m => m.CreatedAt).ToListAsync();
        var data = rows.Select(m => new
        {
            m.MessageID,
            m.SenderID,
            text = SafeDecrypt(m.CipherText),
            m.CreatedAt
        });
        return Ok(new { success = true, data, thread });
    }

    [HttpPost("thread/{threadId:int}")]
    public async Task<IActionResult> Send(int threadId, [FromBody] Dictionary<string, string> body)
    {
        var me = UserId();
        var thread = await _db.ChatThreads.FindAsync(threadId);
        if (thread == null || (thread.ClientID != me && thread.TherapistID != me))
            return NotFound(new { success = false, error = "Thread not found" });
        if (await IsBlocked(thread.ClientID, thread.TherapistID))
            return BadRequest(new { success = false, error = "Chat is blocked" });

        var text = (body.GetValueOrDefault("text") ?? "").Trim();
        if (text.Length == 0) return BadRequest(new { success = false, error = "Message required" });

        var msg = new ChatMessage
        {
            ThreadID = threadId,
            SenderID = me,
            CipherText = ChatCrypto.Encrypt(text, _secret),
            CreatedAt = DateTime.UtcNow
        };
        _db.ChatMessages.Add(msg);
        await _db.SaveChangesAsync();
        return Ok(new { success = true, data = new { msg.MessageID, msg.SenderID, text, msg.CreatedAt } });
    }

    [HttpGet("rooms")]
    public async Task<IActionResult> Rooms()
    {
        var data = await _db.CommunityRooms.OrderBy(r => r.IsSupportGroup).ThenBy(r => r.Name).ToListAsync();
        return Ok(new { success = true, data });
    }

    [HttpPost("rooms")]
    public async Task<IActionResult> CreateSupportGroup([FromBody] CommunityRoom request)
    {
        var me = UserId();
        var user = await _db.Users.FindAsync(me);
        if (user?.UserType != "Therapist" || user.ApprovalStatus != "Approved")
            return Forbid();

        var room = new CommunityRoom
        {
            Name = request.Name,
            Topic = request.Topic,
            IsSupportGroup = true,
            LeaderTherapistID = me
        };
        _db.CommunityRooms.Add(room);
        await _db.SaveChangesAsync();
        return Ok(new { success = true, data = room });
    }

    [HttpGet("rooms/{roomId:int}")]
    public async Task<IActionResult> RoomMessages(int roomId)
    {
        var me = UserId();
        var blocked = await _db.UserBlocks.Where(b => b.BlockerID == me).Select(b => b.BlockedID).ToListAsync();
        var rows = await _db.CommunityMessages
            .Where(m => m.RoomID == roomId && !m.IsHidden && !blocked.Contains(m.SenderID))
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();

        var senderIds = rows.Select(r => r.SenderID).Distinct().ToList();
        var names = await _db.Users.Where(u => senderIds.Contains(u.UserID))
            .ToDictionaryAsync(u => u.UserID, u => u.IsAnonymous ? (u.DisplayName ?? "Anonymous") : (u.DisplayName ?? u.FullName));

        var data = rows.Select(m => new
        {
            m.MessageID,
            m.SenderID,
            name = names.GetValueOrDefault(m.SenderID, "Member"),
            text = m.Body,
            m.CreatedAt
        });
        return Ok(new { success = true, data });
    }

    [HttpPost("rooms/{roomId:int}")]
    public async Task<IActionResult> SendRoom(int roomId, [FromBody] Dictionary<string, string> body)
    {
        var me = UserId();
        var text = (body.GetValueOrDefault("text") ?? "").Trim();
        if (text.Length == 0) return BadRequest(new { success = false, error = "Message required" });

        _db.CommunityMessages.Add(new CommunityMessage
        {
            RoomID = roomId,
            SenderID = me,
            Body = text,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

    [HttpPost("rooms/hide/{messageId:int}")]
    public async Task<IActionResult> HideMessage(int messageId)
    {
        var me = UserId();
        var user = await _db.Users.FindAsync(me);
        var isModerator = user != null && (
            user.UserType == "Content Helper" ||
            (user.UserType == "Therapist" && user.ApprovalStatus == "Approved"));
        if (!isModerator)
            return Forbid();

        var msg = await _db.CommunityMessages.FindAsync(messageId);
        if (msg == null) return NotFound(new { success = false, error = "Message not found" });
        msg.IsHidden = true;
        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

    [HttpPost("block")]
    public async Task<IActionResult> Block([FromBody] Dictionary<string, int> body)
    {
        var me = UserId();
        var blockedId = body.GetValueOrDefault("userId");
        if (blockedId == 0 || blockedId == me) return BadRequest(new { success = false, error = "Invalid user" });
        if (!await _db.UserBlocks.AnyAsync(b => b.BlockerID == me && b.BlockedID == blockedId))
        {
            _db.UserBlocks.Add(new UserBlock { BlockerID = me, BlockedID = blockedId, CreatedAt = DateTime.UtcNow });
            await _db.SaveChangesAsync();
        }
        return Ok(new { success = true });
    }

    [HttpGet("reports")]
    public async Task<IActionResult> Reports()
    {
        var me = UserId();
        var user = await _db.Users.FindAsync(me);
        if (user?.UserType != "Content Helper")
            return Forbid();

        var data = await _db.ChatReports.OrderByDescending(r => r.CreatedAt).Take(100).ToListAsync();
        return Ok(new { success = true, data });
    }

    [HttpPost("report")]
    public async Task<IActionResult> Report([FromBody] ChatReport request)
    {
        var me = UserId();
        _db.ChatReports.Add(new ChatReport
        {
            ReporterID = me,
            ReportedUserID = request.ReportedUserID,
            ContextType = request.ContextType,
            ContextID = request.ContextID,
            Reason = request.Reason,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        return Ok(new { success = true, message = "Report submitted for moderation" });
    }

    private string SafeDecrypt(string cipher)
    {
        try { return ChatCrypto.Decrypt(cipher, _secret); }
        catch { return "[unable to decrypt]"; }
    }
}
