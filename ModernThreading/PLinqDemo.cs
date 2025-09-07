using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernThreading
{
    public static class PLinqDemo
    {
        public static async Task RunPlinqAsync()
        {
            var queue = new BlockingCollection<string>(10);

            // Start background producer
            var producer = Task.Run(() => ProduceData(queue));

            // Start background consumer using PLINQ
            var consumer = Task.Run(() => ConsumeWithPLINQ(queue));

            await Task.WhenAll(producer, consumer);
            Console.WriteLine("Processing complete.");
        }
        static void ProduceData(BlockingCollection<string> queue)
        {
            for (int i = 1; i <= 5; i++)
            {
                string item = $"Item {i}";
                queue.Add(item);
                Console.WriteLine($"[Producer] Produced: {item}");
                Thread.Sleep(200); // Simulate real-time arrival
            }

            queue.CompleteAdding(); // Signal completion
        }

        static void ConsumeWithPLINQ(BlockingCollection<string> queue)
        {
            // Read and process in parallel using PLINQ
            var results = queue.GetConsumingEnumerable()
                               .AsParallel()
                               .WithDegreeOfParallelism(Environment.ProcessorCount)
                               .Select(item =>
                               {
                                   // Simulate processing
                                   Thread.Sleep(500);
                                   string result = $"[Consumer] Processed: {item} on Thread {Thread.CurrentThread.ManagedThreadId}";
                                   Console.WriteLine(result);
                                   return result;
                               })
                               .ToList(); // Force evaluation
        }
    }
}
