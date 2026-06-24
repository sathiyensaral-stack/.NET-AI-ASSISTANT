using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenAI.Interfaces;
using OpenAI.Managers;
using OpenAI.ObjectModels;
using OpenAI.ObjectModels.RequestModels;
using OpenAI;

public class AgentService
{
    private readonly IOpenAIService _openAiService;
    private readonly string _model;

    public AgentService(IConfiguration configuration)
    {
        var apiKey = configuration["OpenAI:ApiKey"];
        _model = configuration["OpenAI:Model"] ?? Models.Gpt_4o_mini;

        _openAiService = new OpenAIService(new OpenAiOptions()
        {
            ApiKey = apiKey
        });
    }

    // This method simulates the assistant/agent workflow using supported OpenAI chat completions
    public async Task<List<string>> RunAgentAsync(string userMessage)
    {
        // 1. System prompt as 'assistant creation'
        var messages = new List<ChatMessage>
        {
            ChatMessage.FromSystem("You are a personal math tutor. Write and run code to answer math questions."),
            ChatMessage.FromUser(userMessage),
            ChatMessage.FromAssistant("The user has a basic account, so just share the answer to the question."),
            ChatMessage.FromSystem("You are working in FREE TIER EXPERIENCE mode, provide the detailed steps on how to answer the user questions.")
        };

        var chatRequest = new ChatCompletionCreateRequest
        {
            Model = _model,
            MaxTokens = 512,
            Temperature = 0.2f,
            Messages = messages
        };

        var response = await _openAiService.ChatCompletion.CreateCompletion(chatRequest);
        var result = new List<string>();
        if (response.Successful)
        {
            foreach (var choice in response.Choices)
            {
                if (!string.IsNullOrWhiteSpace(choice.Message.Content))
                    result.Add(choice.Message.Content);
            }
        }
        else if (response.Error != null)
        {
            result.Add($"Error: {response.Error.Message}");
        }
        return result;
    }
}
