using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayerPerfume.Entities
{

    public enum enUserRole
    {
        Admin,      // = 0
        Customer    // = 1 
    }
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber {  get; set; }

        public string PasswordHash {  get; set; } = string.Empty;
        
        public enUserRole Role {  get; set; }

        //one - to - many
        //public List<Cart> Carts { get; set; } = new();
        //public List<Order> Orders {  get; set; } = new();
    }
}
