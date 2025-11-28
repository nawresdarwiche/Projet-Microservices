using MassTransit;
using OrdersAPI.Data;
using Shared.Messages;

namespace OrdersAPI.Consumers
{
    public class ProductCreatedConsumer : IConsumer<ProductCreated>
    {
        private readonly OrdersAPIContext _context;

        public ProductCreatedConsumer(OrdersAPIContext context)
        {
            _context = context;
        }

        public async Task Consume(ConsumeContext<ProductCreated> context)
        {
            var p = new Product
            {
                Id = context.Message.Id,
                Name = context.Message.Name
            };

            _context.Products.Add(p);
            await _context.SaveChangesAsync();
        }
    }
}