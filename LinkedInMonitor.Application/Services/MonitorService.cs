using Microsoft.EntityFrameworkCore;
using LinkedInMonitor.Domain.Entities;
using LinkedInMonitor.Infrastructure.Persistence;
using LinkedInMonitor.Infrastructure.Services;

namespace LinkedInMonitor.Application.Services;

public class MonitorService
{
    private readonly GoogleSearchService _searchService;
    private readonly TelegramNotificationService _notificationService;
    private readonly AppDbContext _context;

    // Lista de palavras que indicam que o post é de alguém PROCURANDO vaga, e não oferecendo.
    private readonly string[] _ignoredKeywords = { "procuro", "busco", "em busca", "procurando", "estou à procura" };

    public MonitorService(
        GoogleSearchService searchService,
        TelegramNotificationService notificationService,
        AppDbContext context)
    {
        _searchService = searchService;
        _notificationService = notificationService;
        _context = context;
    }

    public async Task ExecuteSearchAsync(string query)
    {
        // 1. Busca no Google/LinkedIn (Lembre-se de colocar o &tbs=qdr:d na URL do SearchService para vir apenas posts de 24h)
        var foundPosts = await _searchService.SearchPostsAsync(query);

        foreach (var post in foundPosts)
        {
            // --- FILTRO DE RELEVÂNCIA ---
            // Convertemos para minúsculo para comparar sem erro
            string content = (post.Title + " " + post.Snippet).ToLower();

            // Se o post contiver alguma palavra da nossa lista de ignorados, pulamos ele
            if (_ignoredKeywords.Any(word => content.Contains(word)))
            {
                Console.WriteLine($"[IGNORADO] Post parece ser de candidato: {post.Title}");
                continue; // Pula para o próximo post da lista
            }
            // ----------------------------

            // 2. Verifica se o post já existe no banco (pelo Link/Id)
            bool alreadyExists = await _context.JobPosts.AnyAsync(x => x.Id == post.Id);

            if (!alreadyExists)
            {
                // 3. Se é novo: Salva no Banco e Notifica no Telegram
                _context.JobPosts.Add(post);
                await _context.SaveChangesAsync();

                await _notificationService.SendNotificationAsync(post);

                Console.WriteLine($"[NOVO] Post enviado: {post.Title}");
            }
        }
    }
}