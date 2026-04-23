using Microsoft.EntityFrameworkCore;
using PostService.Data;
using PostService.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PostDbContext>(opt =>
    opt.UseSqlite("Data Source=post.db"));

var app = builder.Build();

var factory = new ConnectionFactory() { HostName = "localhost" };
var connection = factory.CreateConnection();
var channel = connection.CreateModel();

channel.ExchangeDeclare("user", ExchangeType.Fanout);

var queueName = channel.QueueDeclare().QueueName;
channel.QueueBind(queueName, "user", "");

var consumer = new EventingBasicConsumer(channel);

consumer.Received += (model, ea) =>
{
    var body = ea.Body.ToArray();
    var json = Encoding.UTF8.GetString(body);

    var user = JsonSerializer.Deserialize<User>(json);

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PostDbContext>();

    db.Users.Add(user!);
    db.SaveChanges();
};

channel.BasicConsume(queueName, true, consumer);

app.Run();