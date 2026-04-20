# Generative AI with .NET — Makale Örnek Kodları

Bu repository, [medium.com/@mertomgen](https://medium.com/@mertomgen) adresinde yayınlanan makalelerin örnek kaynak kodlarını içermektedir.

## 📚 İçerik

### 1. `Makale-ornekler` — Microsoft.Extensions.AI ile AI Middleware Pipeline

`Microsoft.Extensions.AI` kütüphanesini kullanarak production-ready bir AI istemci pipeline'ının nasıl oluşturulacağını gösterir.

**Ele alınan konular:**
- ✅ `IChatClient` ile temel chat istemcisi kurulumu
- ✅ `IDistributedCache` ile yanıt önbellekleme (Caching)
- ✅ OpenTelemetry ile dağıtık izleme (Distributed Tracing)
- ✅ `RateLimitingChatClient` ile özel rate limiting middleware
- ✅ Logging, Function Invocation ve tüm middleware'lerin birleştirildiği tam pipeline

**Kullanılan teknolojiler:** `.NET 8`, `Microsoft.Extensions.AI`, `OpenAI`, `OpenTelemetry`, `Microsoft.Extensions.Hosting`

---

### 2. `Embedding-semantic-search` — Embedding & Semantik Arama

Ollama ile embedding üretimi ve Qdrant vektör veritabanı kullanarak semantik arama uygulamasını gösterir.

**Ele alınan konular:**
- ✅ `IEmbeddingGenerator` ile metin embedding'i üretme
- ✅ Cosine Similarity ile benzerlik hesaplama
- ✅ Qdrant vektör veritabanına veri ekleme ve sorgulama
- ✅ Gerçek dünya semantik arama senaryosu (ürün arama)

**Kullanılan teknolojiler:** `.NET 8`, `Microsoft.Extensions.AI`, `OllamaSharp`, `Qdrant.Client`

---

## 🚀 Başlarken

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- `Makale-ornekler` projesi için: GLM API anahtarı (veya OpenAI uyumlu herhangi bir API)
- `Embedding-semantic-search` projesi için: [Ollama](https://ollama.com/) ve [Qdrant](https://qdrant.tech/)

### Kurulum

1. Repository'yi klonlayın:
   ```bash
   git clone https://github.com/MertOmgen/generative-ai-dotnet-examples.git
   cd generative-ai-dotnet-examples
   ```

2. **`Makale-ornekler`** için `appsettings.json` dosyasını oluşturun:
   ```bash
   cp Makale-ornekler/appsettings.example.json Makale-ornekler/appsettings.json
   ```
   Ardından `appsettings.json` dosyasını kendi API bilgilerinizle doldurun:
   ```json
   {
     "AI": {
       "ApiKey": "YOUR_API_KEY_HERE",
       "BaseUrl": "https://your-api-endpoint/",
       "Model": "your-model-name"
     }
   }
   ```

3. **`Embedding-semantic-search`** için Ollama ve Qdrant'ın çalışır durumda olduğundan emin olun:
   ```bash
   ollama pull nomic-embed-text-v2-moe
   docker run -p 6333:6333 -p 6334:6334 qdrant/qdrant
   ```

4. Projeyi çalıştırın:
   ```bash
   dotnet run --project Makale-ornekler
   dotnet run --project Embedding-semantic-search
   ```

---

## ✍️ Yazar

**Mert Omgen**  
📝 Medium: [medium.com/@mertomgen](https://medium.com/@mertomgen)

---

## 📄 Lisans

Bu proje MIT lisansı ile lisanslanmıştır.
