using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Products
{
    public class BasketItemDto
    {
        [Required(ErrorMessage = "Id is required!")]
        public int Id { get; set; }
        [Required(ErrorMessage = "ProductName is required!")]
        public string ProductName { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        [Range(1,int.MaxValue, ErrorMessage = "Price must be greater than 0!")]
        public decimal Price { get; set; }
        [Range(1,50, ErrorMessage = "Quantity must be between 1 and 50!")]
        public int Quantity { get; set; }
    }
}
