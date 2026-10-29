using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Entities.Basket
{
    public class CustomerBasket
    {
        public string Id { get; set; } =default!; // created by frontend
        public ICollection<BasketItem> Items { get; set; } = [];
    }
}
