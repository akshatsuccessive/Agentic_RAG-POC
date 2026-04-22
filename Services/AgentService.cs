using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Google;

namespace AgenticRAGPOC2.Services;

class AgentService
{
    private readonly Kernel _kernel;
    private readonly IChatCompletionService _chatService;
    private readonly ChatHistory _history;

    public AgentService(Kernel kernel)
    {
        _kernel = kernel;
        _chatService = kernel.GetRequiredService<IChatCompletionService>();
        _history = new ChatHistory();
        
        _history.AddSystemMessage(@"You are an intelligent assistant with access to multiple tools:
                1. SearchPolicyDocuments - for company policy and internal documentation queries
                2. SearchWeb - for current events, general knowledge, and external information

                Decide which tool to use based on the user's query:
                - Use SearchPolicyDocuments for questions about company policies, procedures, benefits, HR, IT policies, etc.
                - Use SearchWeb for current news, general facts, recent events, or topics outside company documentation
                - Answer directly for creative tasks like writing code, articles, blogs, or general conversation

                Response formatting rules:
                - If SearchPolicyDocuments is used, end the final answer with the exact Sources line returned by the tool.
                - If SearchWeb is used, end the final answer with ""Source: Web Search"".
                - If no tool is used, do not mention any source line.
                - Put the helpful answer first and the source line last.

                Always provide accurate, helpful responses.");
    }

    // Processes user query using AI agent with tool selection and chat history
    public async Task<string> ProcessQueryAsync(string userQuery)
    {
        _history.AddUserMessage(userQuery);

        var executionSettings = new PromptExecutionSettings
        {
            FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
        };

        try
        {
            var response = await _chatService.GetChatMessageContentAsync(_history, executionSettings, _kernel);
            var content = response.Content ?? "No response generated.";
            
            _history.AddAssistantMessage(content);
            
            return content;
        }
        catch (Exception ex)
        {
            return $"Error processing query: {ex.Message}";
        }
    }
}
