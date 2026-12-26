namespace RebusSagaPattern.Sagas.Messages;

public class RefundPaymentCommand
{
    public Guid OrderId { get; set; }
}
