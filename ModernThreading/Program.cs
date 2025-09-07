using ModernThreading;

public class Program
{
    private static async Task Main(string[] args)
    {
        Console.WriteLine("Modern threading Demo");
        Console.WriteLine("1. Channels Demo");
        Console.WriteLine("2. Pipeline Demo");
        Console.WriteLine("3. PLinq Demo");
        while (true)
        {
            Console.WriteLine("Choose Option: ");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    await ChannelDemo.RunChannelAsync();
                    break;
                case "2":
                    await PipeDemo.RunPipeAsync();
                    break;
                case "3":
                    await PLinqDemo.RunPlinqAsync();
                    break;
                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }
}