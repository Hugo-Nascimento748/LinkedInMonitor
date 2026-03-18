# 🚀 LinkedIn Job Monitor Bot

Um monitor inteligente de publicações do LinkedIn desenvolvido em **.NET 8**. O sistema busca oportunidades com base em palavras-chave, filtra duplicatas e envia notificações em tempo real via **Telegram**.

## 🎯 O Problema
Encontrar vagas de estágio e nível júnior no LinkedIn pode ser exaustivo devido ao volume de postagens e à rapidez com que as oportunidades fecham. Este bot automatiza o monitoramento, garantindo que você seja um dos primeiros a saber de uma nova publicação relevante.

## 🛠️ Tecnologias e Conceitos
- **Linguagem:** C# (.NET 8)
- **Arquitetura:** Clean Architecture (Simplificada)
- **Banco de Dados:** SQLite com Entity Framework Core
- **Integrações:** SerpApi (Google Search Engine) e Telegram Bot API
- **Conceitos Aplicados:** Dependency Injection, Worker Services, Idempotência (filtro de duplicatas) e Clean Code.

## 🏗️ Arquitetura do Sistema
O projeto foi estruturado seguindo princípios de separação de responsabilidades:
- **Domain:** Entidades e modelos de dados.
- **Application:** Lógica de negócio e filtros de relevância.
- **Infrastructure:** Implementação de serviços externos (Busca, Notificação e Persistência).
- **Worker:** Orquestrador que executa a busca em segundo plano (Background Service).

## 🚀 Como Rodar o Projeto

### Pré-requisitos
- .NET 8 SDK
- Chave de API da [SerpApi](https://serpapi.com/)
- Um Bot no Telegram (via @BotFather)

### Configuração
1. Clone o repositório:
   ```bash
   git clone https://github.com/Hugo-Nascimento748/LinkedInMonitor.git
   ```
2. Configure as chaves de acesso (User Secrets) dentro da pasta LinkedInMonitor.Worker:
  ```bash
  dotnet user-secrets set "Google:ApiKey" "SUA_CHAVE_SERPAPI"
  dotnet user-secrets set "Telegram:Token" "TOKEN_DO_BOT"
  dotnet user-secrets set "Telegram:ChatId" "SEU_CHAT_ID"
  ```
3. Execute a aplicação:
  ```bash
  dotnet run --project LinkedInMonitor.Worker
  ```
