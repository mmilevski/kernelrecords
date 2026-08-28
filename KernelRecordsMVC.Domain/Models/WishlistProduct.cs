namespace KernelRecordsMVC.Models;

public class WishlistProduct
{
    public long WishlistId { get; set; }

    public long ProductId { get; set; }

    public DateTime AddedAt { get; set; }

    public Wishlist Wishlist { get; set; } = null!;

    public Product Product { get; set; } = null!;
}