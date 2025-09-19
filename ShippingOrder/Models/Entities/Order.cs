using ShippingOrder.Models.Enums;

namespace ShippingOrder.Models.Entities
{
    public class Order

    {
        public Guid Id { get; set; }
        public required string SenderName { get; set; }
        public required string ReceiverName { get; set; }
        public int OriginPortId { get; set; }
        public int DestinationPortId { get; set; }

        // Navigation properties
        public Port OriginPort { get; set; }
        public Port DestinationPort { get; set; }
        
        public ShippingStatus Status { get; set; } = ShippingStatus.Pending;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    }
}
