// See https://aka.ms/new-console-template for more information

using stDbSetup;

public interface IExpandView
{
    public static int ExpandView<T>(ItemsDisplayContext<T> displayContext)
    {
        var select = CreationHelpers.InputForFieldNClr("Insert Item Index to Expand Item");
        int selected = -1;
        if(!int.TryParse(select, out selected) || selected < 0 || selected > displayContext.DisplayItemsCount)
        {
            CreationHelpers.LockingReturn("No item Selected.. continuing");
        }
        T selectedItem = displayContext.GetItem(selected);
        var expanded = new ItemsDisplayContext<T>();
        expanded.AddItem(SingleTons.DisplayItemFactorySingleton(selectedItem));
        Console.Clear();
        expanded.DisplayCurrentPage(true);
        CreationHelpers.InputForFieldNClr("[Enter] To leave");
        return selected;
    }
}
