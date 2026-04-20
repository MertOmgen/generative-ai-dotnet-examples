using Microsoft.Extensions.AI;
using System.Runtime.CompilerServices;
using System.Threading.RateLimiting;

namespace Makale_ornekler
{
    public sealed class RateLimitingChatClient : DelegatingChatClient
    {
        private readonly RateLimiter _rateLimiter;

        public RateLimitingChatClient(IChatClient innerClient, RateLimiter rateLimiter)
            : base(innerClient)
        {
            _rateLimiter = rateLimiter;
        }

        public override async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            using var lease = await _rateLimiter.AcquireAsync(
                permitCount: 1,
                cancellationToken);

            if (!lease.IsAcquired)
                throw new InvalidOperationException("Rate limit aşıldı");

            return await base.GetResponseAsync(messages, options, cancellationToken);
        }

        public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            using var lease = await _rateLimiter.AcquireAsync(
                permitCount: 1,
                cancellationToken);

            if (!lease.IsAcquired)
                throw new InvalidOperationException("Rate limit aşıldı");

            await foreach (var update in base.GetStreamingResponseAsync(
                messages, options, cancellationToken))
            {
                yield return update;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _rateLimiter.Dispose();
            base.Dispose(disposing);
        }
    }
}
