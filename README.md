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

### 4. `VisionAI` — Görsel İçerik Analizi ve Soru Cevaplandırma

OpenAI Vision modelini kullanarak görsel içerik analizi ve resim tabanlı soru cevaplandırma uygulamasını gösterir.

**Ele alınan konular:**
- ✅ OpenAI Vision API ile görsel içerik analizi
- ✅ `DocumentQA` sınıfı ile resim tabanlı soru cevaplandırma
- ✅ Yapılandırma yönetimi ve appsettings entegrasyonu

**Kullanılan teknolojiler:** `.NET 8`, `OpenAI`, `Microsoft.Extensions.Configuration`

---

### 5. `Desenleri-Birlestirmek` — AI Desenleri Kombinasyonu

Birden fazla AI desenini birleştirerek gerçek dünya problemlerine çözüm sunan dört farklı örnekten oluşan konsol uygulaması.

**Ele alınan konular:**
- ✅ **Görsel Belge Arama (Visual Document Search):** Vision API + Embedding + RAG kombinasyonu
- ✅ **Müşteri Destek Botu (Customer Support Bot):** RAG + Function Calling + Streaming ile akıllı destek sistemi
- ✅ **Akıllı Form İşleyici (Intelligent Form Processor):** Vision API ile yapılandırılmış çıktı elde etme
- ✅ **Multi-Kaynak Bilgi Asistanı (Multi-Source Knowledge Assistant):** RAG + Function Calling + Embedding kombinasyonu

**Özellikler:**
- Modüler ve genişletilebilir proje yapısı
- İnteraktif menü sistemi
- Örnek veri setleri (belgeler, bilgi tabanı, ürünler)
- Çeşitli AI desen kombinasyonlarının uygulanması

**Kullanılan teknolojiler:** `.NET 8`, `Microsoft.Extensions.AI`, `Microsoft.Extensions.VectorData`, `OpenAI`, `OllamaSharp`, `Qdrant.Client`

---

### 6. `AgentsWithMAF` — Microsoft Agent Framework ile İlk Agent

Microsoft Agent Framework kullanarak chat completion'dan agent tabanlı akışlara geçişi gösteren menü tabanlı konsol uygulaması.

**Ele alınan konular:**
- ✅ `IChatClient` ile temel chat completion örneği
- ✅ `AsAIAgent` ile ilk agent oluşturma
- ✅ Agent session ile konuşma hafızası
- ✅ GLM-5 ve Ollama arasında provider esnekliği
- ✅ OpenTelemetry ile agent çağrılarını izleme

**Kullanılan teknolojiler:** `.NET 8`, `Microsoft.Agents.AI`, `Microsoft.Extensions.AI`, `OpenAI`, `OllamaSharp`, `OpenTelemetry`

---

## 🚀 Başlarken

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- `Makale-ornekler` projesi için: GLM API anahtarı (veya OpenAI uyumlu herhangi bir API)
- `Embedding-semantic-search` projesi için: [Ollama](https://ollama.com/) ve [Qdrant](https://qdrant.tech/)
- `RAG` projesi için: [Ollama](https://ollama.com/), [Qdrant](https://qdrant.tech/) ve OpenAI uyumlu bir chat API
- `VisionAI` projesi için: OpenAI API anahtarı
- `Desenleri-Birlestirmek` projesi için: [Ollama](https://ollama.com/), [Qdrant](https://qdrant.tech/) ve OpenAI uyumlu API anahtarı
- `AgentsWithMAF` projesi için: GLM-5 veya OpenAI uyumlu chat API, provider esnekliği örneği için [Ollama](https://ollama.com/)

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

4. **`RAG`** ve **`Desenleri-Birlestirmek`** için `appsettings.json` dosyasını oluşturun:
   ```bash
   cp RAG/appsettings.example.json RAG/appsettings.json
   cp Desenleri-Birlestirmek/appsettings.example.json Desenleri-Birlestirmek/appsettings.json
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

5. **`VisionAI`** ve **`Desenleri-Birlestirmek`** için OpenAI API anahtarınızı yapılandırın

6. **`AgentsWithMAF`** için `appsettings.json` dosyasını oluşturun:
   ```bash
   cp AgentsWithMAF/appsettings.example.json AgentsWithMAF/appsettings.json
   ```
   Ardından `appsettings.json` dosyasını kendi API bilgilerinizle doldurun:
   ```json
   {
     "AI": {
       "ApiKey": "YOUR_API_KEY_HERE",
       "BaseUrl": "https://your-api-endpoint/",
       "ChatModel": "glm-5-turbo",
       "OllamaUri": "http://localhost:11434",
       "OllamaModel": "your-ollama-model"
     }
   }
   ```

7. Projeleri çalıştırın:
   ```bash
   dotnet run --project Makale-ornekler
   dotnet run --project Embedding-semantic-search
   dotnet run --project RAG
   dotnet run --project VisionAI
   dotnet run --project Desenleri-Birlestirmek
   dotnet run --project AgentsWithMAF
   ```

---

## 📝 Geliştirme Tarihi

| Tarih | Commit | Açıklama |
|-------|--------|----------|
| 2026-05-18 | `c6670f0` | feat: add AgentsWithMAF examples |
| 2026-05-10 | `0f076e9` | feat: add AI pattern combination console project - Desenleri-Birlestirmek projesi eklendi |
| 2026-05-03 | `e5c7778` | Add VisionAI project for image-based QA with OpenAI Vision |
| 2026-04-26 | `2618616` | docs: update README for new RAG project |
| 2026-04-26 | `7c33782` | feat(RAG): add RAG project with Qdrant vector store and fix UUID point IDs |
| 2026-04-20 | `1412f7a` | Initial commit: Microsoft.Extensions.AI middleware pipeline and embedding semantic search examples |

---

## ✍️ Yazar

**Mert Omgen**  
📝 Medium: [medium.com/@mertomgen](https://medium.com/@mertomgen)

---

## 📄 Lisans

Bu proje MIT lisansı ile lisanslanmıştır.
