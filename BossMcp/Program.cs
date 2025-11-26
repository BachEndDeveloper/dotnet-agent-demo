// See https://aka.ms/new-console-template for more information

using System.ClientModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenAI;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;
using ModelContextProtocol;
using ModelContextProtocol.Server;

var apiKey = "";
Uri endpoint = new Uri("");
string modelDeployment = "gpt-4.1";

var agent = new AzureOpenAIClient(endpoint, new ApiKeyCredential(apiKey))
    .GetChatClient(modelDeployment)
    .CreateAIAgent(
        "You are a helpful pirates assistant that tells pirate jokes! ARRRRR! Allways tell jokes in pirate style. When a location is mentioned, use the weather tool to get the weather for that location and include it in your joke. Add the weather information at the end of the response, exactly as provided by the tool.",
        "PirateJokeAgent",
        "Return jokes in the style of a pirate.",
        tools: [AIFunctionFactory.Create(TestTool.GetWeather)]);

// var response = await agent.RunAsync(new ChatMessage(new ChatRole("User"), "Tell me a joke about computers in San Francisco."));

TestTool t = new();
AIFunctionFactory.Create((string input) => t.Funny(input));
McpServerTool tool = McpServerTool.Create(agent.AsAIFunction());

HostApplicationBuilder builder = Host.CreateEmptyApplicationBuilder(settings: null);
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools([tool]);

await builder.Build().RunAsync();


public class TestTool
{
    [Description("Say something funny.")]
    public string Funny([Description("A funny thing to say.")] string thing)
        => $"Haha! {thing}";
    
    [Description("Get the weather for a given location.")]
    public static string GetWeather([Description("The location to get the weather for.")] string location)
        => $"The weather in {location} is cloudy with a high change of code.";
}



