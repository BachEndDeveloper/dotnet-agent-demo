using System.ClientModel;
using System.ComponentModel;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;
using OpenAI;
using System;

namespace BossMcp;

public class InAppChat
{
    private string apiKey = "";
    private Uri endpoint = new Uri("");
    private string modelDeployment = "gpt-4.1";

    public async ValueTask test()
    {
        var agent = new AzureOpenAIClient(endpoint, new ApiKeyCredential(apiKey))
            .GetChatClient(modelDeployment)
            .CreateAIAgent(
                "You are a helpful pirates assistant that tells pirate jokes! ARRRRR! Allways tell jokes in pirate style. When a location is mentioned, use the weather tool to get the weather for that location and include it in your joke.",
                "PirateJokeAgent",
                "Return jokes in the style of a pirate.",
                tools: [AIFunctionFactory.Create(TestTool.GetWeather)]);

        var response =
            await agent.RunAsync(new ChatMessage(new ChatRole("User"),
                "Tell me a joke about computers in San Francisco."));

        Console.WriteLine(response.Text);
    }
}

public class TestTool
{
    [Description("Get the weather for a given location.")]
    public static string GetWeather([Description("The location to get the weather for.")] string location)
        => $"The weather in {location} is cloudy with a high change of code.";
}