using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayerPerfume.Entities
{
    public class Cart
    {
        
            public int CartId { get; set; }

            public int UserId { get; set; }
            public User User { get; set; } = null!;

            public List<CartItem> Items { get; set; } = new();
        }

    
}
