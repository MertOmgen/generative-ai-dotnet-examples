using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenTelemetry.Trace;
using System.ClientModel;
using System.Threading.RateLimiting;

namespace Makale_ornekler
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            #region Client Configuration
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            var glmApiKey = configuration["AI:ApiKey"]!;
            var glmUri = configuration["AI:BaseUrl"]!;
            var glmModel = configuration["AI:Model"]!;

            var baseClient = new OpenAI.Chat.ChatClient(
                model: glmModel,
                credential: new ApiKeyCredential(glmApiKey),
                options: new OpenAIClientOptions
                {
                    Endpoint = new Uri(glmUri)
                }).AsIChatClient();
            #endregion

            #region Caching
            /*
            // Önbelleği oluştur
            var cache = new MemoryDistributedCache(
                Options.Create(new MemoryDistributedCacheOptions()));

            // Önbellekleme ile istemciyi oluştur
            var clientWithCache = baseClient.AsBuilder()
                 .UseDistributedCache(cache)
                 .Build();

            // Önbelleklemeyi test edelim
            string[] prompts = ["What is AI?", "What is .NET?", "What is AI?"];

            foreach (var prompt in prompts)
            {
                Console.WriteLine($"Prompt: {prompt}");
                var responseForCache = await clientWithCache.GetResponseAsync(prompt);
                Console.WriteLine($"Response: {responseForCache.Text}\n");
            }
            */
            #endregion


            #region OpenTelemetry
            /*
            // OpenTelemetry'yi yapılandır
            string sourceName = "MyChatApp";
            var tracerProvider = OpenTelemetry.Sdk.CreateTracerProviderBuilder()
                .AddSource(sourceName)
                .AddConsoleExporter()  // Production ortam için AddOtlpExporter kullanın
                .Build();

            var clientWithTracerProvider = baseClient.AsBuilder()
                .UseOpenTelemetry(
                    sourceName: sourceName,
                    configure: c => c.EnableSensitiveData = true)  // İzlerde prompt/yanıtı dahil et
                .Build();

            // Artık tüm istekler otomatik olarak izleniyor
            var response = await clientWithTracerProvider.GetResponseAsync("What is machine learning?");
            */
            #endregion

            #region RateLimiting Ornegi
            /*
            var rateLimiter = new ConcurrencyLimiter(new ConcurrencyLimiterOptions
            {
                PermitLimit= 5,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 2
            });

            var rateLimitedClient = new RateLimitingChatClient(baseClient, rateLimiter);
            var response = await rateLimitedClient.GetResponseAsync("What is the capital of Turkey?");
            Console.WriteLine(response);
            */
            #endregion

            #region AllMiddlewaresWithPipeline

            var builder = Host.CreateApplicationBuilder();

            // Servisleri yapılandır
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddLogging(b => b.AddConsole());

            // OpenTelemetry'yi yapılandır
            builder.Services.AddOpenTelemetry()
                .WithTracing(tracing => tracing
                    .AddSource("MyChatApp")
                    .AddConsoleExporter());

            // Tam middleware pipeline'ı ile yapay zeka istemcisini kaydet
            builder.Services.AddChatClient(services =>
            {
                var cache = services.GetRequiredService<IDistributedCache>();
                var loggerFactory = services.GetRequiredService<ILoggerFactory>();

                return baseClient
                    .AsBuilder()
                    .ConfigureOptions(opt => opt.Temperature = 0.7f)
                    .UseDistributedCache(cache)
                    .UseFunctionInvocation()
                    .UseLogging(loggerFactory)
                    .UseOpenTelemetry(sourceName: "MyChatApp")
                    .Build(services);
            });

            var host = builder.Build();
            var chatClient = host.Services.GetRequiredService<IChatClient>();

            // Üretime hazır istemciyi kullan
            Console.WriteLine("Production AI Client Ready!");
            var response = await chatClient.GetResponseAsync("What is .NET?");
            Console.WriteLine(response.Text);

            #endregion


            Console.ReadKey();
        }
    }
}
