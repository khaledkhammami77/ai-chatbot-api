using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

DotNetEnv.Env.Load();
var apiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY");

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<OpenAIClient>(_ =>
    new OpenAIClient(
        new ApiKeyCredential(apiKey!),
        new OpenAIClientOptions
        {
            Endpoint = new Uri("https://api.groq.com/openai/v1")
        }
    )
);

var app = builder.Build();

app.MapPost("/chat", async (ChatRequest request, OpenAIClient client) =>
{
    var chat = client.GetChatClient("llama-3.3-70b-versatile");

    var messages = new List<ChatMessage>
    {
        new SystemChatMessage("You are a helpful assistant that always responds in English."),
        new UserChatMessage(request.Message)
    };

    var reponse = await chat.CompleteChatAsync(messages);
    var texte = reponse.Value.Content[0].Text;

    return Results.Ok(new { response = texte });
});

app.Run();

record ChatRequest(string Message);