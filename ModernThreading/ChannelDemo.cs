using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace ModernThreading
{
    /// <summary>
    /// Channel Demo
    /// </summary>
    public static class ChannelDemo
    {
        // Define the Ticket
        record TatkalTicket(string type, int count);

        /// <summary>
        /// Produce Ticket
        /// </summary>
        /// <param name="writer"></param>
        /// <returns></returns>
        async static Task ProducerAsync(ChannelWriter<TatkalTicket> writer)
        {
            var tickets = new[]
            {
        new TatkalTicket("Sleeper", 10),
        new TatkalTicket("3AC", 5),
        new TatkalTicket("2AC", 2)
    };

            foreach (var item in tickets)
            {
                Console.WriteLine($"Tickets Released: {item.type} ({item.count})");
                await writer.WriteAsync(item);
            }

            writer.Complete();//Write complete signal
        }

        async static Task ConsumerAsync(ChannelReader<TatkalTicket> reader)
        {
            await foreach (var item in reader.ReadAllAsync())
            {
                int counter = item.count;
                while (counter != 0)
                {
                    Console.WriteLine($"Tickets booked:   {item.type} (1)");
                    counter--;
                }
            }
        }

        public async static Task RunChannelAsync()
        {
            var channel = Channel.CreateBounded<TatkalTicket>(1);

            var producer = ProducerAsync(channel.Writer);
            var consumer = ConsumerAsync(channel.Reader);

            await Task.WhenAll(producer, consumer);
            Console.WriteLine("Tickets sold out");
        }
    }
}
