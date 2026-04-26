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

### 3. `RAG` — Retrieval-Augmented Generation with Qdrant

Qdrant vektör veritabanı, Ollama embedding modeli ve OpenAI uyumlu chat istemcisi kullanarak basit bir RAG (Retrieval-Augmented Generation) akışını gösterir.

**Ele alınan konular:**
- ✅ `IEmbeddingGenerator` ile belge ve sorgu embedding'i üretme
- ✅ Qdrant koleksiyonu oluşturma, veri ekleme ve benzerlik araması
- ✅ Retrieval + Prompt Augmentation + Generation adımlarından oluşan temel RAG akışı
- ✅ Deterministic MD5 tabanlı UUID üretimi ile Qdrant point ID uyumluluğu
- ✅ Orijinal string ID değerini payload içinde saklama

**Kullanılan teknolojiler:** `.NET 8`, `Microsoft.Extensions.AI`, `Microsoft.Extensions.VectorData`, `OllamaSharp`, `OpenAI`, `Qdrant.Client`

---

## 🚀 Başlarken

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- `Makale-ornekler` projesi için: GLM API anahtarı (veya OpenAI uyumlu herhangi bir API)
- `Embedding-semantic-search` projesi için: [Ollama](https://ollama.com/) ve [Qdrant](https://qdrant.tech/)
- `RAG` projesi için: [Ollama](https://ollama.com/), [Qdrant](https://qdrant.tech/) ve OpenAI uyumlu bir chat API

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

3. **`Embedding-semantic-search`** ve **`RAG`** için Ollama ve Qdrant'ın çalışır durumda olduğundan emin olun:
   ```bash
   ollama pull nomic-embed-text-v2-moe
   docker run -p 6333:6333 -p 6334:6334 qdrant/qdrant
   ```

4. **`RAG`** için `appsettings.json` dosyasını oluşturun:
   ```bash
   cp RAG/appsettings.example.json RAG/appsettings.json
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

5. Projeleri çalıştırın:
   ```bash
   dotnet run --project Makale-ornekler
   dotnet run --project Embedding-semantic-search
   dotnet run --project RAG
   ```

---

## ✍️ Yazar

**Mert Omgen**  
📝 Medium: [medium.com/@mertomgen](https://medium.com/@mertomgen)

---

## 📄 Lisans

Bu proje MIT lisansı ile lisanslanmıştır.
