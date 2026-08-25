using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayerPerfume.Entities
{
    public class ProductVariant
    {
        public int ProductVariantId {  get; set; }
        public string AttributesJson { get; set; } = string.Empty;
        public decimal Price {  get; set; }
        public int StockQuantity {  get; set;  }
        public bool IsActive { get; set; } = true;

        //many-to-one
        public int ProductId {  get; set; }
        public Product Product { get; set; } = null!;

        //ont-to-many
        //public List<CartItem> CartItems { get; set; } = new();
        //public List<OrderItem> OrderItems { get; set; } = new();
        
    }
}
