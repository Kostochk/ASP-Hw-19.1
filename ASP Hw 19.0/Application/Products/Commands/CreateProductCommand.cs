using ASPHw191._0.Domain;
using MediatR;

namespace ASPHw191._0.Application.Products.Commands
{
    public record CreateProductCommand(string Name, decimal Price) : IRequest<Product>;
}
