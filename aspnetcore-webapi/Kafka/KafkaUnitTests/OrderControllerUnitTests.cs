using System.Text.Json;
using Confluent.Kafka;
using Kafka.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Shared;

namespace KafkaUnitTests;

[TestClass]
public class OrderControllerUnitTests
{
    [TestMethod]
    public async Task GivenValidOrderDetails_WhenPlacingOrder_ThenPublishAndReturnOk()
    {
        Message<string, string>? sent = null;
        var mockProducer = new Mock<IProducer<string, string>>();
        mockProducer.Setup(p => p.ProduceAsync("order-events", It.IsAny<Message<string, string>>(), It.IsAny<CancellationToken>()))
            .Callback<string, Message<string, string>, CancellationToken>((_, message, _) => sent = message)
            .ReturnsAsync(new DeliveryResult<string, string>());
        var orderController = new OrderController(mockProducer.Object);

        var result = await orderController.PlaceOrder(new OrderDetails { OrderId = 1, ProductName = "mobile" }) as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual("Order placed successfully", result.Value);
        Assert.IsNotNull(sent);
        Assert.AreEqual(1, JsonSerializer.Deserialize<OrderDetails>(sent.Value)!.OrderId);
    }

    [TestMethod]
    public async Task GivenUnavailableBroker_WhenPlacingOrder_ThenReturnServiceUnavailable()
    {
        var mockProducer = new Mock<IProducer<string, string>>();
        mockProducer.Setup(p => p.ProduceAsync(It.IsAny<string>(), It.IsAny<Message<string, string>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ProduceException<string, string>(
                new Error(ErrorCode.Local_MsgTimedOut, "Message timed out"), new DeliveryResult<string, string>()));
        var orderController = new OrderController(mockProducer.Object);

        var result = await orderController.PlaceOrder(new OrderDetails()) as ObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(StatusCodes.Status503ServiceUnavailable, result.StatusCode);
        Assert.AreEqual("Error publishing message: Message timed out", result.Value);
    }
}
