using Catalogue.Domain.Basket;
using Catalogue.DomainServiceContract.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Catalogue.EF.Persistence.Repositories
{
    public class OrderManagementRepository : IOrderManagement
    {
        private readonly CatalogueContext db;
        public OrderManagementRepository(CatalogueContext db)
        {
            this.db = db;
        }

        public async Task<List<BasketListItem>> GetBasketList(List<ProductQuantityListItem> BasketProductList)
        {
            var ids = BasketProductList.Select(z=>z.ProductID).ToList();
            var products = await db.Products.Where(prod => ids.Contains(prod.ProductID))
                .Select(x => new BasketListItem {
                    ProductID = x.ProductID,
                    ImageUrl = x.DefaultImage
                    ,ProductName = x.ProductName,
                    Quantity = 0,
                    UnitPrice = x.BasePrice,
                    TotalPrice = 0
                }).ToListAsync();
            foreach (var product in products)
            {
                var uip = BasketProductList.FirstOrDefault(x=>x.ProductID == product.ProductID);
                product.Quantity = uip.Quantity;
                var FeaturePrice = await db.ProductFeatures.SumAsync(t => t.EffectonBasePrice);
                product.UnitPrice = product.UnitPrice + FeaturePrice;
                product.TotalPrice = product.UnitPrice *product.Quantity;
            }
            return products;
           // var result = products.Select(x=>new BasketListItem { }).ToList();

        }

        public async Task<bool> IsProductQuantityAvailable(int productId, int Quantity)
        {
            var p = await db.Products.FirstOrDefaultAsync(x => x.ProductID == productId);
            return p.AvailableQuantity >=Quantity;
        }
    }
}
