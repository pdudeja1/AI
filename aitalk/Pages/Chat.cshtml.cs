using aitalk.Models;
using aitalk.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace aitalk.Pages;

public class ChatModel : PageModel
{
    private readonly RagSystemApiClient _apiClient;
    private readonly ILogger<ChatModel> _logger;

    public ChatModel(RagSystemApiClient apiClient, ILogger<ChatModel> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public List<ChatMessage> ChatHistory { get; set; } = new();
    public List<string> SourceDocuments { get; set; } = new();
    public int TokensUsed { get; set; }
    public string? ErrorMessage { get; set; }
    public bool IsProcessing { get; set; }

    private string SessionId
    {
        get => HttpContext.Session.GetString("ChatSessionId") ?? Guid.NewGuid().ToString();
        set => HttpContext.Session.SetString("ChatSessionId", value);
    }

    public async Task OnGetAsync()
    {
        // Initialize session if needed
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("ChatSessionId")))
        {
            SessionId = Guid.NewGuid().ToString();
        }

        // Load chat history from session
        var historyJson = HttpContext.Session.GetString("ChatHistory");
        if (!string.IsNullOrEmpty(historyJson))
        {
            ChatHistory = System.Text.Json.JsonSerializer.Deserialize<List<ChatMessage>>(historyJson) ?? new();
        }
    }

    public async Task<IActionResult> OnPostAsync(string question)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            ErrorMessage = "Please enter a question";
            return Page();
        }

        IsProcessing = true;

        // Load existing chat history
        var historyJson = HttpContext.Session.GetString("ChatHistory");
        if (!string.IsNullOrEmpty(historyJson))
        {
            ChatHistory = System.Text.Json.JsonSerializer.Deserialize<List<ChatMessage>>(historyJson) ?? new();
        }

        // Add user message
        ChatHistory.Add(new ChatMessage
        {
            Role = "user",
            Content = question,
            Timestamp = DateTime.Now
        });

        try
        {
            // Call RAG API
            var request = new ChatRequest
            {
                SessionId = SessionId,
                Question = question,
                MaxContextChunks = 5,
                IncludeHistory = true
            };

            var response = await _apiClient.SendChatMessageAsync(request);

            if (response != null)
            {
                // Add assistant response
                ChatHistory.Add(new ChatMessage
                {
                    Role = "assistant",
                    Content = response.Answer,
                    Timestamp = DateTime.Now
                });

                SourceDocuments = response.SourceDocuments;
                TokensUsed = response.TokensUsed;

                // Save to session
                var updatedHistoryJson = System.Text.Json.JsonSerializer.Serialize(ChatHistory);
                HttpContext.Session.SetString("ChatHistory", updatedHistoryJson);
            }
            else
            {
                ErrorMessage = "Failed to get response from AI. Please make sure the RAG System API is running.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat message");
            ErrorMessage = $"Error: {ex.Message}";
        }

        IsProcessing = false;
        return Page();
    }

    public async Task<IActionResult> OnPostClearHistoryAsync()
    {
        try
        {
            await _apiClient.ClearChatHistoryAsync(SessionId);
            HttpContext.Session.Remove("ChatHistory");
            HttpContext.Session.Remove("ChatSessionId");
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing chat history");
            return RedirectToPage();
        }
    }
}
