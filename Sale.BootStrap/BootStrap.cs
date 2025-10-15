using Application.Implementations;
using ApplicationServiceContract.Services;
using Catalogue.DomainServiceContract.Services;

using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Infrastructue.Sale.EF.Persistance;

namespace Catalogue.BootStrap
{
    public static class BootStrap
    {
        public static void WireUpSale(this IServiceCollection services,string ConnectionString)
        {
            services.AddDbContext<SaleContext>(optionAction => {
                optionAction.UseSqlServer(ConnectionString);
            }
            , ServiceLifetime.Scoped);

           
        }
    }
}
