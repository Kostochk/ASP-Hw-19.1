using ASPHw191._0.Application.Products.Queries;
using ASPHw191._0.Domain;
using ASPHw191._0.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;

namespace ASPHw191._0.Application.Products.Handlers
{
    public class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery, List<Product>>
    {
        private readonly AppDbContext _context;

        public GetAllProductsHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Products.ToListAsync(cancellationToken);
        }
    }
}
