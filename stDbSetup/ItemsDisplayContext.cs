// See https://aka.ms/new-console-template for more information

using DBModel;

using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;

using stDbSetup;

using System.Runtime.InteropServices;

public class ItemsDisplayContext<T>
{
    private List<DisplayItem<T>> _items = new();

    public int CurrentPage { get; private set; } = 1;
    private static readonly int ItemsPerPage = 12;
    private static readonly int Columns = 3;
    private static readonly int HorizontalSpacing = 4;
    private static readonly string Select = "Select Item: ";
    private DisplayItem<T> _Detailed;
    public int DisplayItemsCount => _items.Count();
    private int VerticalSpacing => GetVertical();
    public int TotalPages => (int)Math.Ceiling(_items.Count / (double)ItemsPerPage);
    public ItemsDisplayContext() { }

    private int GetVertical()
    {
        var res = _items.FirstOrDefault();
        return (res is null) ? 0 : res.ComplexHeight +2;
    }
    public ItemsDisplayContext(IEnumerable<DisplayItem<T>> initialItems)
    {
        _items.AddRange(initialItems);
    }
    public void AddItem(DisplayItem<T> item)
    {
        _items.Add(item);
    }
    public void AddItems(IEnumerable<DisplayItem<T>> items)
    {
        List<DisplayItem<T>> headers = new();
        foreach (var item in items)
        {
            if(!headers.Select(x=> x.GetItem()).Contains(item.GetItem()))
                headers.Add(item);
        }
        _items.AddRange(headers);
    }
    public void ClearItems()
    {
        _items.Clear();
        CurrentPage = 1;
    }
    public void NextPage(bool isDetailed)
    {
        if (CurrentPage < TotalPages)
        {
            CurrentPage++;
        }
        DisplayCurrentPage(isDetailed);
    }
    public void PrevPage(bool isDetailed)
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
        }
        DisplayCurrentPage(isDetailed);
    }
    public void DisplayCurrentPage(bool isDetailed)
    {
        Console.Clear();
        if (_items.Count == 0)
        {
            Console.WriteLine("No items to display.");
            return;
        }
        int startIndex = (CurrentPage - 1) * ItemsPerPage;

        int count = Math.Min(ItemsPerPage, _items.Count - startIndex);
        var pageItems = _items.GetRange(startIndex, count);

        int columnWidth = isDetailed ? 
              pageItems.Max(x=> x.ComplextItemWidth) + HorizontalSpacing 
            : pageItems.Max(x=> x.SimplifiedItemWidth) + HorizontalSpacing;

        for (int i = 0; i < pageItems.Count; i++)
        {
            int row = i / Columns;
            int col = i % Columns;
            int xPos = col * columnWidth;
            xPos += col * HorizontalSpacing;
            int yPos = row * VerticalSpacing;
            var splitItem = pageItems[i].Display(isDetailed).Split("\n");
            var interPol = Select + i.ToString();
            splitItem[0] = splitItem[0].Insert(0, interPol);
            splitItem[0] = splitItem[0].Remove(interPol.Length, interPol.Length);
            foreach(var line in splitItem)
            {
                Console.SetCursorPosition(xPos, yPos++);
                Console.Write(line);
            }
        }

        Console.SetCursorPosition(0, (VerticalSpacing * 4 + 2 > Console.WindowHeight) ? VerticalSpacing +4 : VerticalSpacing * 4 +2);
        Console.WriteLine($"Page {CurrentPage} of {TotalPages}");
        Console.WriteLine("[N] Next Page, [P] Prev Page, [Q] Quit");

    }
    public void RunPaginationLoop(bool isDetailed)
    {
        DisplayCurrentPage(isDetailed);
        while (true)
        {
            var key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.N)
            {
                NextPage(isDetailed);
            }
            else if (key.Key == ConsoleKey.P)
            {
                PrevPage(isDetailed);
            }
            else if (key.Key == ConsoleKey.Q)
            {
                break;
            }
        }
    }
    public T? GetItem(int index)
    {
        if (0 > index || index > _items.Count)
            return default(T);
        return _items[index+((this.CurrentPage-1) * 12)].GetItem();
    }
}
