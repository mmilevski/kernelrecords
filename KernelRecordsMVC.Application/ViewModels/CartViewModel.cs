namespace KernelRecordsMVC.Application.ViewModels;

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; }
        = new();

    public decimal Total =>
        Items.Sum(x => x.Total);
}