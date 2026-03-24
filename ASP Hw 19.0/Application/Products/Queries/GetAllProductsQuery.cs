using ASPHw191._0.Domain;
using MediatR;

namespace ASPHw191._0.Application.Products.Queries
{
    public record GetAllProductsQuery() : IRequest<List<Product>>;
}
