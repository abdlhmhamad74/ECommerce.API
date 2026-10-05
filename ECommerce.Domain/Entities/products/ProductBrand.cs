using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.Common; 

namespace ECommerce.Domain.Entities.products
{
    public class ProductBrands : BaseEntity<int>
    {  

        public string Name { get; set; } = default!;
    }
}
