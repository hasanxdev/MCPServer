using System.ComponentModel;
using MCPServer.Seerver;
using ModelContextProtocol.Server;

namespace MCPServer.Server;

[McpServerToolType]
public static class TelegramTools
{
    [McpServerTool, Description("Get last chats with Chat Ids from my bot")]
    public static async Task<TelegramUpdateResponse?> GetAllChatsWithChatIds(IHttpClientFactory factory)
    {
        var client = factory.CreateClient(nameof(TelegramTools));
        return await client.GetFromJsonAsync<TelegramUpdateResponse>("getUpdates");
    }
    
    [McpServerTool, Description("Get chatid with username")]
    public static async Task<long> GetChatIdWithUsername(IHttpClientFactory factory, string username)
    {
        var result = await GetAllChatsWithChatIds(factory);
        return result?.Result.First(p => p.Message.Chat.Username == username)?.Message.Chat.Id ?? -1;
    }

    [McpServerTool, Description("Send a message to a user via Telegram bot.")]
    public static async Task<string> SendMessage(
        IHttpClientFactory factory,
        [Description("The message that want to send in chat")] string message,
        [Description("username user")] string username)
    {
        var client = factory.CreateClient(nameof(TelegramTools));

        var payload = new
        {
            chat_id = await GetChatIdWithUsername(factory, username),
            text = message,
            parse_mode = "HTML" 
        };
        
        var resp = await client.PostAsJsonAsync("sendMessage", payload);
        
        return await resp.Content.ReadAsStringAsync();
    }
}