using Confluent.Kafka;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OrderConfirmationService;

namespace KafkaUnitTests;

[TestClass]
public class ConsumerServiceUnitTests
{
    [TestMethod]
    public async Task GivenMessageAndConsumeError_WhenServiceRuns_ThenKeepsConsumingAndClosesConsumer()
    {
        var calls = 0;
        var thirdCall = new TaskCompletionSource();
        var mockConsumer = new Mock<IConsumer<string, string>>();
        mockConsumer.Setup(c => c.Consume(It.IsAny<CancellationToken>()))
            .Returns<CancellationToken>(token =>
            {
                switch (++calls)
                {
                    case 1:
                        return new ConsumeResult<string, string>
                        {
                            Message = new Message<string, string> { Value = "{\"OrderId\":123}" }
                        };
                    case 2:
                        throw new ConsumeException(new ConsumeResult<byte[], byte[]>(),
                            new Error(ErrorCode.UnknownTopicOrPart, "Unknown topic"));
                    default:
                        thirdCall.TrySetResult();
                        token.WaitHandle.WaitOne(TimeSpan.FromSeconds(10));
                        throw new OperationCanceledException(token);
                }
            });
        using var consumerService = new ConsumerService(mockConsumer.Object);

        await consumerService.StartAsync(CancellationToken.None);
        await thirdCall.Task.WaitAsync(TimeSpan.FromSeconds(10));
        await consumerService.StopAsync(CancellationToken.None);

        mockConsumer.Verify(c => c.Subscribe("order-events"), Times.Once);
        mockConsumer.Verify(c => c.Consume(It.IsAny<CancellationToken>()), Times.Exactly(3));
        mockConsumer.Verify(c => c.Close(), Times.Once);
    }
}
