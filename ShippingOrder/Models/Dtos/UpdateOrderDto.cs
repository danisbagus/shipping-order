namespace ShippingOrder.Models.Dtos
{
    public class UpdateOrderDto
    {
        public required string SenderName { get; set; }
        public required string ReceiverName { get; set; }
        public int OriginPortId { get; set; }
        public int DestinationPortId { get; set; }
    }
}
