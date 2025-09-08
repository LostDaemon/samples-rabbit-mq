using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace RabbitMQTest;

public class RabbitMqService
{
    public async Task SendAsync(string message)
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync("hello", false, false, false,
            null);

        var body = Encoding.UTF8.GetBytes(message);

        await channel.BasicPublishAsync(string.Empty, "hello", body);
        Console.WriteLine($" [x] Sent {message}");
        Console.WriteLine(" Press [enter] to exit.");
    }

    public async Task ReceiveAsync()
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync("hello", false, false, false,
            null);

        Console.WriteLine(" [*] Waiting for messages.");

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            Console.WriteLine($" [x] Received {message}");
            return Task.CompletedTask;
        };

        await channel.BasicConsumeAsync("hello", true, consumer);

        Console.WriteLine(" Press [enter] to exit.");
        Console.ReadLine();
    }
}