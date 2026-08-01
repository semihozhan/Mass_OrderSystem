namespace OrderService.Domain.Orders.Enums;

public enum OrderStatus
{
    Pending = 1,
    Submitted = 2,
    Processing = 3,
    Completed = 4,
    Rejected = 5,
    Cancelled = 6
}