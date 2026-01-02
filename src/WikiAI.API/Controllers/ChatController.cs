using Microsoft.AspNetCore.Mvc;
using WikiAI.API.Models;
using WikiAI.API.Services;

namespace WikiAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatSessionService _chatSessionService;

    public ChatController(IChatSessionService chatSessionService)
    {
        _chatSessionService = chatSessionService;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> Chat(
        [FromBody] ChatRequest request,
        [FromHeader(Name = "X-Session-Id")] string? sessionId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest("Message cannot be empty");

        var (newSessionId, response) = await _chatSessionService.SendMessageAsync(
            sessionId,
            request.Message,
            cancellationToken);

        return Ok(new ChatResponse(newSessionId, response));
    }

    [HttpDelete("{sessionId}")]
    public async Task<IActionResult> ClearSession(
        string sessionId,
        CancellationToken cancellationToken)
    {
        await _chatSessionService.ClearSessionAsync(sessionId, cancellationToken);
        return NoContent();
    }
}
