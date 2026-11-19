using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Order? GetById(int id);
    Order PlaceOrder(CreateOrderRequest req);
    bool UpdateStatus(int id, OrderStatus newStatus);
}
