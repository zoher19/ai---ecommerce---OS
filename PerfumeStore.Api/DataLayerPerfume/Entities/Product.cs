using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayerPerfume.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; }=string.Empty;

        public int CategoryId {  get; set; }
        public bool IsActive { get; set; } = true;


        //many - to - one
        public Category Category { get; set; } = null;

        // one - to - many
        public List<ProductImage> Images { get; set; } = new();
        public List<ProductVariant> Variants { get; set; } = new();
    }
}
