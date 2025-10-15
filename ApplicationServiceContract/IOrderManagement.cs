using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationServiceContract
{
    public interface IOrderManagement
    {
        Task<bool> IsProductQuantityAvailable(int productId,int Quantity);
    }
}
