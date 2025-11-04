// See https://aka.ms/new-console-template for more information

using DBModel.Models;

using stDbSetup;

public class Cart
{
    private List<CartItem> _items = new List<CartItem>();
    public IReadOnlyList<CartItem> Items => _items;

    public void AddItem(ItemHeader item, int quantity)
    {
        if (item == null) return;
        if(quantity >= item.Item.UnitStock)
        {
            Helpers.ExceptionMessage("Selected Quanity to high!");
            return;
        }
        var exists = _items.FirstOrDefault(x => x.Item == item);
        if (exists != null)
        {
            exists.Quantity += quantity;
        }
        else
        {
            _items.Add(new CartItem(item, quantity));
        }
    }
    public void Remove(int i)
    {
        if (i < Items.Count || i < 0)
            return;
        _items.RemoveAt(i);
    }
    public void Clear()
    {
        Console.Clear();
        Console.WriteLine("Cart has been cleared. \n\t\t\twow... such empty");
        _items.Clear();
    }
}

