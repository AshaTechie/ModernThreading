using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO.Pipelines;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernThreading
{
    public static class PipeDemo
    {
        public static async Task RunPipeAsync()
        {
            Pipe pipe = new Pipe();
            var writerTask = WriteToPipeAsync(pipe.Writer);
            var readerTask = ReadFromPipeAsync(pipe.Reader);

            await Task.WhenAll(writerTask, readerTask);

            Console.WriteLine("Pipe communication completed.");
        }

        static async Task WriteToPipeAsync(PipeWriter writer)
        {
            for (int i = 1; i <= 5; i++)
            {
                string message = $"Message {i} at {DateTime.Now:T}\n";
                byte[] bytes = Encoding.UTF8.GetBytes(message);

                // Get memory from pipe
                Memory<byte> memory = writer.GetMemory(bytes.Length);
                bytes.CopyTo(memory);

                // Tell the pipe how many bytes were written
                writer.Advance(bytes.Length);

                // Flush the data so the reader can see it
                FlushResult result = await writer.FlushAsync();

                Console.WriteLine($"[Producer] Sent: {message.Trim()}");

                await Task.Delay(500); // Simulate delay
            }

            // Complete the writer
            await writer.CompleteAsync();
        }

        static async Task ReadFromPipeAsync(PipeReader reader)
        {
            while (true)
            {
                ReadResult result = await reader.ReadAsync();
                ReadOnlySequence<byte> buffer = result.Buffer;

                // Process all messages in the buffer
                while (TryReadLine(ref buffer, out ReadOnlySequence<byte> line))
                {
                    string message = Encoding.UTF8.GetString(line.ToArray());
                    Console.WriteLine($"[Consumer] Received: {message.Trim()}");
                }

                // Tell the PipeReader how much we have consumed
                reader.AdvanceTo(buffer.Start, buffer.End);

                if (result.IsCompleted)
                {
                    break;
                }
            }

            await reader.CompleteAsync();
        }
        static bool TryReadLine(ref ReadOnlySequence<byte> buffer, out ReadOnlySequence<byte> line)
        {
            SequencePosition? position = buffer.PositionOf((byte)'\n');

            if (position == null)
            {
                line = default;
                return false;
            }

            line = buffer.Slice(0, position.Value);
            buffer = buffer.Slice(buffer.GetPosition(1, position.Value));
            return true;
        }
    }
}
