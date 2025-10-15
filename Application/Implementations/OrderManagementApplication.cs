using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Implementations
{
    public class OrderManagementApplication : ApplicationServiceContract.IOrderManagement
    {
        private readonly Catalogue.DomainServiceContract.Services.IOrderManagement catalogueAccessor;
        public OrderManagementApplication(Catalogue.DomainServiceContract.Services.IOrderManagement catalogueAccessor)
        {
            this.catalogueAccessor = catalogueAccessor;
        }
        public Task<bool> IsProductQuantityAvailable(int productId, int Quantity)
        {
            return catalogueAccessor.IsProductQuantityAvailable(productId, Quantity);
        }
    }
}
