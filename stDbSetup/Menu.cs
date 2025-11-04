// See https://aka.ms/new-console-template for more information

using DBModel.Models;

using stDbSetup;

public abstract class Menu<T>
{
    protected virtual ItemHeader _selectedItem { get; set; }
    protected virtual bool _isDetailedMode { get; set; }
    protected virtual ItemsDisplayContext<T> _itemsDisplayContext { get; set; }
    private Client Client { get; set; }
    private List<T> _currentlyDisplayed { get; set; }
    public abstract Task RunMainMenuAsync(IEnumerable<ItemHeader> items);
    public abstract Task<Menu<T>> InitAsync(Client client);
    protected virtual void ShowDetailPage(int index)
    {
        Console.Clear();
        _isDetailedMode = true;
        var singleContext = new ItemsDisplayContext<T>();
        var selected = _itemsDisplayContext.GetItem(index);
        if (selected is not null)
        {
            singleContext.AddItem(ItemFactory([selected]));
        }
        singleContext.DisplayCurrentPage(true);
    }
    protected abstract DisplayItem<T> ItemFactory(params object[] args);
}
