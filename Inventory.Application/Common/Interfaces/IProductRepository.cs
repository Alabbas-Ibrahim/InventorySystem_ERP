using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventory.Domain.Entities;

namespace Inventory.Application.Common.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetBySkuAsync(string sku);
        Task<Product?> GetByIdReadOnlyAsync(int id);
        IQueryable<Product?> QueryAllReadOnly();
    }
}
