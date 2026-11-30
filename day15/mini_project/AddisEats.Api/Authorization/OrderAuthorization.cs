using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using AddisEats.Api.Models;

namespace AddisEats.Api.Authorization;

public static class OrderOperations
{
    public static readonly OperationAuthorizationRequirement Read = new() { Name = nameof(Read) };
    public static readonly OperationAuthorizationRequirement UpdateStatus = new() { Name = nameof(UpdateStatus) };
    public static readonly OperationAuthorizationRequirement Cancel = new() { Name = nameof(Cancel) };
}

public class OrderCustomerHandler : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Order resource)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (context.User.IsInRole("Customer") && resource.CustomerId.ToString() == userId)
        {
            if (requirement == OrderOperations.Read || requirement == OrderOperations.Cancel)
            {
                context.Succeed(requirement);
            }
        }
        return Task.CompletedTask;
    }
}

public class OrderRestaurantHandler : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Order resource)
    {
        var restIdClaim = context.User.FindFirst("restaurantId")?.Value;
        if (context.User.IsInRole("Restaurant") && restIdClaim == resource.RestaurantId.ToString())
        {
            context.Succeed(requirement);
        }
        return Task.CompletedTask;
    }
}

public class OrderCourierHandler : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Order resource)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (context.User.IsInRole("Courier") && resource.CourierId?.ToString() == userId)
        {
            if (requirement == OrderOperations.Read || requirement == OrderOperations.UpdateStatus)
            {
                context.Succeed(requirement);
            }
        }
        return Task.CompletedTask;
    }
}
