using BankApp.Events;
using Confluent.Kafka;
using System.Text.Json;

namespace BankApp.Services
{
    public sealed class KafkaEventBus : IDisposable
    {
        private readonly IProducer<string, string> _producer;
        private readonly ConsumerConfig _consumerConfig;
        private readonly CancellationTokenSource _cancellation = new();
        private readonly List<Task> _consumerTasks = new();

        public KafkaEventBus(string bootstrapServers)
        {
            _producer = new ProducerBuilder<string, string>(
                new ProducerConfig
                {
                    BootstrapServers = bootstrapServers
                }).Build();

            _consumerConfig = new ConsumerConfig
            {
                BootstrapServers = bootstrapServers,
                GroupId = "bankapp-analytics",
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = true
            };
        }

        public void Subscribe<T>(Action<T> handler) where T : IEvent
        {
            var topic = GetTopic<T>();

            _consumerTasks.Add(Task.Run(() =>
            {
                using var consumer = new ConsumerBuilder<string, string>(_consumerConfig).Build();
                consumer.Subscribe(topic);

                while (!_cancellation.IsCancellationRequested)
                {
                    try
                    {
                        var result = consumer.Consume(_cancellation.Token);
                        var @event = JsonSerializer.Deserialize<T>(result.Message.Value);

                        if (@event is not null)
                        {
                            handler(@event);
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch (ConsumeException ex)
                    {
                        Console.WriteLine($"{DateTime.Now}[KafkaEventBus] Consume error: {ex.Error.Reason}");
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"{DateTime.Now}[KafkaEventBus] Invalid event payload: {ex.Message}");
                    }
                }

                consumer.Close();
            }, _cancellation.Token));
        }

        public void Publish<T>(T @event) where T : IEvent
        {
            var topic = GetTopic<T>();
            var payload = JsonSerializer.Serialize(@event);

            _producer
                .ProduceAsync(topic, new Message<string, string>
                {
                    Key = Guid.NewGuid().ToString(),
                    Value = payload
                })
                .GetAwaiter()
                .GetResult();
        }

        public void Dispose()
        {
            _producer.Flush(TimeSpan.FromSeconds(10));
            _producer.Dispose();

            _cancellation.Cancel();

            try
            {
                Task.WaitAll(_consumerTasks.ToArray(), TimeSpan.FromSeconds(5));
            }
            catch (AggregateException)
            {
            }

            _cancellation.Dispose();
        }

        private static string GetTopic<T>() where T : IEvent
        {
            return $"bankapp.{typeof(T).Name}";
        }
    }
}
