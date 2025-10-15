using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalogue.DomainServiceContract.Services
{
    public interface IOrderManagement
    {
        Task<bool> IsProductQuantityAvailable(int productId, int Quantity);
        Task<List<Domain.Basket.BasketListItem>> GetBasketList(List<Domain.Basket.ProductQuantityListItem> BasketProductList);
    }
}
