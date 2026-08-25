using DataLayerPerfume;
using DataLayerPerfume.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayerPerfume
{
    public class CartItemDto
    {
        public int CartItemId {  get; set; }

        public int Quantity {  get; set; }

        public ProductVariantDto Variant { get; set; }


        public CartItemDto(int cartItemId,int quantity,ProductVariantDto variants) { 
        
            CartItemId= cartItemId;
            Quantity=quantity;
            Variant=variants;

        }    
    }

    public class CartDto{
        public int CartId { get; set; }
        public UserDto User {  get; set; }

        public List<CartItemDto> CartItems{ get; set; } = [];
        public CartDto(int  id, UserDto user , List<CartItemDto> cartItems)
        {
            CartId = id;
            User=user;
            CartItems=cartItems;
        }

    }
    public class CartService
    {

        private readonly AppDbContext _context;

        public CartService(AppDbContext context)
        {
            _context = context;
        }


        public async Task<List<CartDto>> GetAll()
        {
            var carts = await _context.Carts.
                 Include(c=>c.User)
                .Include(c=>c.Items)
                .ThenInclude(i=>i.ProductVariant)
                .OrderBy(c => c.CartId)
                .ToListAsync();

            var cartsDto = carts.Select(c => GetCartDto(c)).ToList();

            return  cartsDto;
        }
        
        public async Task<CartDto?> GetById(int id)
        {
            var cart = await _context.Carts
                .Include(c=>c.User)
                .Include(c=>c.Items)
                .ThenInclude (i=>i.ProductVariant)
                .FirstOrDefaultAsync(c=>id==c.CartId);

            if (cart==null)
                return null;

            return GetCartDto(cart);
        }

        public async Task<CartDto?> GetByUserId(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.User)
                .Include(c => c.Items)
                .ThenInclude(i => i.ProductVariant)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                return null;

            return GetCartDto(cart);
        }

        public async Task<CartDto?> Add(int userId)
        {
            if(userId < 1)
                return null;

            var cart = new Cart()
            {
                UserId=userId
            };

             _context.Carts.Add(cart);
            await _context.SaveChangesAsync();

            return await GetById(cart.CartId);
        }


        private CartDto GetCartDto(Cart cart)
        {
            return new CartDto(cart.CartId, new UserDto(cart.User.UserId, cart.User.FullName, cart.User.Email, cart.User.PhoneNumber, cart.User.Role),
                    cart.Items.Select(I => new CartItemDto(
                    I.CartItemId,
                    I.Quantity,
                    new ProductVariantDto(I.ProductVariant.ProductVariantId, I.ProductVariant.AttributesJson, I.ProductVariant.Price, I.ProductVariant.StockQuantity, I.ProductVariant.IsActive)
                    )).ToList()
                );
        }

        // Cart Item Service
        // No test

        public async Task<CartItemDto?> AddItem(int cartId, int variantId, int quantity)
        {
            if (quantity < 1 || cartId < 1 || variantId < 1)
                return null;

            var variant = await _context.ProductVariants.FindAsync(variantId);
            if (variant == null || !variant.IsActive)
                return null;

            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.ProductVariantId == variantId);

            CartItem item;

            if (existingItem == null)
            {
                item = new CartItem
                {
                    CartId = cartId,
                    ProductVariantId = variantId,
                    Quantity = quantity
                };
                _context.CartItems.Add(item);
            }
            else
            {
                existingItem.Quantity += quantity;
                item = existingItem;
            }

            await _context.SaveChangesAsync();

            return new CartItemDto(
                item.CartItemId,
                item.Quantity,
                new ProductVariantDto(variant.ProductVariantId, variant.AttributesJson, variant.Price, variant.StockQuantity, variant.IsActive)
            );
        }


        public async Task<CartItemDto?> UpdateItem(int cartItemId,int quantity)
        {
            var item = await _context.CartItems.Include(ci => ci.ProductVariant).FirstOrDefaultAsync(c => c.CartItemId == cartItemId);
            if(item == null) return null;

            item.Quantity = quantity;

            
            await _context.SaveChangesAsync( );

            return new CartItemDto(
         item.CartItemId,
         item.Quantity,
         new ProductVariantDto(item.ProductVariant.ProductVariantId, item.ProductVariant.AttributesJson, item.ProductVariant.Price, item.ProductVariant.StockQuantity, item.ProductVariant.IsActive)
     );
        }


        public async Task<bool> DeleteItem(int CartItemId)
        {
            var item = await _context.CartItems.FindAsync(CartItemId);
            if(item== null ) return false;

            _context.CartItems.Remove(item);    
            await _context.SaveChangesAsync( );

            return true;
        }


    }
}
