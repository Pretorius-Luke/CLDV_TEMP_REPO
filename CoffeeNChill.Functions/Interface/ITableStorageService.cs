using CoffeeNChill.Functions.DTOs;
using CoffeeNChill.Functions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeNChill.Functions.Interface
{
    public interface ITableStorageService
    {
        Task<MenuItem> CreateMenuItemAsync(CreateMenuItemRequest request);

        Task<List<MenuItem>> GetAllMenuItemsAsync();

        Task<List<MenuItem>> GetMenuItemsByCategoryAsync(string category);

        Task<MenuItem?> UpdateMenuItemAsync(string category, string sku, UpdateMenuItemRequest request);

        Task<bool> DeleteMenuItemAsync(string category, string sku);

        Task<MenuItem?> GetMenuItemAsync(string category, string sku);
    }
}