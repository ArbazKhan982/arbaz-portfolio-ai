
using ArbazPortfolioAI.Api.Models;
using ArbazPortfolioAI.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ArbazPortfolioAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly GeminiService _geminiService;

    public ChatController(GeminiService geminiService)
    {
        _geminiService = geminiService;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> SendMessage(
        [FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new
            {
                error = "Please enter a message."
            });
        }

        try
        {
            var reply = await _geminiService
                .GenerateResponseAsync(request.Message);

            return Ok(new ChatResponse
            {
                Reply = reply
            });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new
            {
                error = "Unable to communicate with Gemini.",
                details = ex.Message
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                error = "An unexpected error occurred."
            });
        }
    }
}
