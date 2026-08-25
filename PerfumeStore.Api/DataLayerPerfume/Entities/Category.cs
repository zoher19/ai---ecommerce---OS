using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayerPerfume.Entities
{
    public class Category
    {
        public int CategoryId { set; get; }
        public string Name { set; get; } = string.Empty;

        public List<Product> Products { get; set; } = new();
    }
}
