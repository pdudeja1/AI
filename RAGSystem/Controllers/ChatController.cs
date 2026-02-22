using Microsoft.AspNetCore.Mvc;
using RAGSystem.Application.DTOs;
using RAGSystem.Application.Interfaces;

namespace RAGSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IRagChatService _chatService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(IRagChatService chatService, ILogger<ChatController> logger)
    {
        _chatService = chatService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> Chat(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest(new { error = "Question is required" });
        }

        if (string.IsNullOrWhiteSpace(request.SessionId))
        {
            return BadRequest(new { error = "SessionId is required" });
        }

        try
        {
            var response = await _chatService.ProcessChatAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat request");
            return StatusCode(500, new { error = "An error occurred processing your request" });
        }
    }

    [HttpDelete("sessions/{sessionId}")]
    public async Task<ActionResult> ClearHistory(string sessionId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
        {
            return BadRequest(new { error = "SessionId is required" });
        }

        var result = await _chatService.ClearSessionHistoryAsync(sessionId, cancellationToken);
        
        if (!result)
        {
            return NotFound(new { error = "Session not found" });
        }

        return NoContent();
    }
}
