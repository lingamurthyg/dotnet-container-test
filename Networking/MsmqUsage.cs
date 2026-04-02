// RULE: cz-dotnet-0013 | MSMQ Usage - FIXED
// BLOCKER: blocker-10 - Replaced MSMQ with abstracted message queue interface
using System;
using System.Threading.Tasks;

namespace SyntheticLegacyCZDotNetApp.Networking
{
    // FIXED: Abstract message queue interface for cross-platform messaging
    public interface IMessageQueue
    {
        Task SendAsync(string message);
        Task<string> ReceiveAsync(TimeSpan timeout);
    }

    // FIXED: In-memory implementation for development/testing
    // For production: Use RabbitMQ, Azure Service Bus, or Amazon SQS via MassTransit
    public class InMemoryMessageQueue : IMessageQueue
    {
        private readonly System.Collections.Concurrent.ConcurrentQueue<string> _queue = new();

        public Task SendAsync(string message)
        {
            _queue.Enqueue(message);
            Console.WriteLine($"Message enqueued: {message}");
            return Task.CompletedTask;
        }

        public Task<string> ReceiveAsync(TimeSpan timeout)
        {
            if (_queue.TryDequeue(out var message))
            {
                return Task.FromResult(message);
            }
            return Task.FromResult<string>(null);
        }
    }

    public class MsmqUsage
    {
        private readonly IMessageQueue _messageQueue;

        // FIXED: Inject IMessageQueue instead of using MSMQ directly
        public MsmqUsage(IMessageQueue messageQueue)
        {
            _messageQueue = messageQueue ?? throw new ArgumentNullException(nameof(messageQueue));
        }

        // FIXED: No queue creation needed - handled by message broker infrastructure
        public void EnsureQueue()
        {
            Console.WriteLine("Message queue managed by container infrastructure (RabbitMQ/Azure Service Bus/Amazon SQS)");
        }

        // FIXED: Use abstracted message queue
        public async Task EnqueueAsync(string json)
        {
            await _messageQueue.SendAsync(json);
        }

        // FIXED: Use abstracted message queue
        public async Task<string> DequeueAsync()
        {
            return await _messageQueue.ReceiveAsync(TimeSpan.FromSeconds(5));
        }

        // Synchronous wrappers for backward compatibility
        public void Enqueue(string json)
        {
            EnqueueAsync(json).GetAwaiter().GetResult();
        }

        public string Dequeue()
        {
            return DequeueAsync().GetAwaiter().GetResult();
        }
    }
}
