// RULE: cz-dotnet-0013 | MSMQ Usage
using System; using System.Messaging;
namespace SyntheticLegacyCZDotNetApp.Networking
{
    public class MsmqUsage
    {
        private const string QueuePath = @".\private$\orders"; // VIOLATION cz-dotnet-0013: MSMQ queue path constant — MSMQ Windows service unavailable in Linux containers
        public void EnsureQueue() { if (!MessageQueue.Exists(QueuePath)) MessageQueue.Create(QueuePath, true); } // VIOLATION cz-dotnet-0013: MessageQueue.Exists and MessageQueue.Create — MSMQ service not available in Linux containers, throws InvalidOperationException
        public void Enqueue(string json)
        {
            using var q = new MessageQueue(QueuePath); // VIOLATION cz-dotnet-0013: new MessageQueue(path) — MSMQ requires Windows MSMQ service, throws on Linux containers
            var txn = new MessageQueueTransaction();
            txn.Begin();
            q.Send(new Message { Body = json, Recoverable = true }, txn); // VIOLATION cz-dotnet-0013: MessageQueue.Send with transaction — MSMQ transactional messaging unavailable in container environments
            txn.Commit();
        }
        public string Dequeue()
        {
            using var q = new MessageQueue(QueuePath); // VIOLATION cz-dotnet-0013: MessageQueue constructor — throws on Linux where MSMQ service cannot be installed
            q.Formatter = new XmlMessageFormatter(new[] { typeof(string) });
            return q.Receive(TimeSpan.FromSeconds(5)).Body?.ToString(); // VIOLATION cz-dotnet-0013: MessageQueue.Receive — MSMQ receive operation fails in Linux containers
        }
    }
}
