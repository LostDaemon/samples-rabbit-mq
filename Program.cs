using RabbitMQTest;

var service = new RabbitMqService();

for (int i = 0; i < 5; i++)
{
    await service.SendAsync($"Send {i}");
}


await service.ReceiveAsync();