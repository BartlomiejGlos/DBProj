// See https://aka.ms/new-console-template for more information

using DBModel.Models;

public class CartItem
{
    public ItemHeader Item { get; }
    public int Quantity { get; set; }

    public CartItem(ItemHeader item, int quantity)
    {
        Item = item;
        Quantity = quantity;
    }
}
// We will store the items from the ItemsDisplayContext as we need to re-initialize
// in ShowMainPage after clearing.

