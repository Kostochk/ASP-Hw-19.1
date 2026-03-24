using ASPHw191._0.Application.Products.Queries;
using ASPHw191._0.Domain;
using ASPHw191._0.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ASPHw191._0.Application.Products.Handlers
{
    public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, Product?>
    {
        private readonly AppDbContext _context;

        public GetProductByIdHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
        }
    }
}
