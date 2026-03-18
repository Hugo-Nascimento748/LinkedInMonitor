using Telegram.Bot;
using LinkedInMonitor.Domain.Entities;
using Telegram.Bot.Types;

namespace LinkedInMonitor.Infrastructure.Services;

public class TelegramNotificationService
{
    private readonly ITelegramBotClient _botClient;
    private readonly string _chatId;

    public TelegramNotificationService(string token, string chatId)
    {
        _botClient = new TelegramBotClient(token);
        _chatId = chatId;
    }

    public async Task SendNotificationAsync(JobPost post)
    {
        // Usamos HTML em vez de Markdown para evitar erros com caracteres especiais
        var message = $"🚀 <b>Nova Oportunidade Encontrada!</b>\n\n" +
                      $"📌 {post.Title}\n" +
                      $"🔗 <a href='{post.Link}'>Ver publicação no LinkedIn</a>\n\n" +
                      $"<i>{post.Snippet}</i>";

        if (long.TryParse(_chatId, out long id))
        {
            await _botClient.SendMessage(
                chatId: id,
                text: message,
                parseMode: Telegram.Bot.Types.Enums.ParseMode.Html // Mudamos para HTML aqui
            );
        }
    }
}