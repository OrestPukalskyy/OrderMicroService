using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
using OrderMicroService.Data;
using MassTransit;
using OrderMicroService.Contracts;
namespace OrderMicroService;

internal static class OrderModelEndpoints
{
    public static void MapOrderModelEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/OrderModel").WithTags(nameof(OrderModel));

        group.MapGet("/", async (OrderDBContext db) =>
        {
            return await db.OrderModel.ToListAsync();
        })
        .WithName("GetAllOrderModels")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<OrderModel>, NotFound>> (int id, OrderDBContext db) =>
        {
            return await db.OrderModel.AsNoTracking()
                .FirstOrDefaultAsync(model => model.Id == id)
                is OrderModel model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetOrderModelById")
        .WithOpenApi();

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int id, OrderModel orderModel, OrderDBContext db) =>
        {
            var affected = await db.OrderModel
                .Where(model => model.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.Id, orderModel.Id)
                    .SetProperty(m => m.Name, orderModel.Name)
                    .SetProperty(m => m.IsProcessed, orderModel.IsProcessed)
                    .SetProperty(m => m.TotalPrice, orderModel.TotalPrice)
                    );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateOrderModel")
        .WithOpenApi();

        group.MapPost("/", async (OrderModel orderModel, OrderDBContext db, IPublishEndpoint _publishEndpoint) =>
        {
            db.OrderModel.Add(orderModel);
            await db.SaveChangesAsync();

            await _publishEndpoint.Publish<OrderCreatedMessage>(new ()
            {
                Id = orderModel.Id,
            });

            return TypedResults.Created($"/api/OrderModel/{orderModel.Id}", orderModel);
        })
        .WithName("CreateOrderModel")
        .WithOpenApi();

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int id, OrderDBContext db) =>
        {
            var affected = await db.OrderModel
                .Where(model => model.Id == id)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteOrderModel")
        .WithOpenApi();
    }
}
