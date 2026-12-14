using dotenv.net;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

DotEnv.Load(options: new DotEnvOptions(
    probeForEnv: true,        // اطلع دوّر في الفولدرات اللي فوق
    trimValues: true,         // شيل المسافات من القيمة
    ignoreExceptions: false   // لو فيه مشكلة قولّي
));
//var apiKey = Environment.GetEnvironmentVariable("OpenAI_API_Key");

string Get(string name) =>
    Environment.GetEnvironmentVariable(name)
    ?? throw new InvalidOperationException($"{name} is missing in .env");

//if (string.IsNullOrEmpty(apiKey))
//{
//    Console.WriteLine("OpenAI API key is not set. Please set the 'OpenAI_API_Key' environment variable.");
//    return;
//}
//var client = new ChatClient("gpt-5-nano", apiKey);
var client = new ChatClient(
    model: Get("AI_MODEL"),
    credential: new ApiKeyCredential(Get("AI_API_KEY")),
    options: new OpenAIClientOptions { Endpoint = new Uri(Get("AI_BASE_URL")) });

var messages = new List<ChatMessage>
{
    new AssistantChatMessage("tell me a full meaning of social media ")
};

Console.WriteLine(messages[0].Content[0].Text);

while (true)
{
    Console.ForegroundColor = ConsoleColor.Green;
    var userInput = Console.ReadLine();

    if(userInput == null || userInput.ToLower() == "exit")
       break;

    Console.ResetColor();
    messages.Add(new UserChatMessage(userInput));

    ChatCompletion chatCompletion = await client.CompleteChatAsync(messages);
    var response = chatCompletion.Content[0].Text;

    messages.Add(new AssistantChatMessage(response));

    Console.WriteLine(response);
}




