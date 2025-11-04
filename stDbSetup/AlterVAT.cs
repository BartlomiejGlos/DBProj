// See https://aka.ms/new-console-template for more information
using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;

namespace stDbSetup;

public class AlterVAT(ItemsDbContext dbContext, IEnumerable<VAT> trackedVATs)
{
    public IList<VAT> TrackedVATs { get; set; } = trackedVATs.ToList();
    public ItemsDbContext _ctx { get; set; } = dbContext;

    public async Task<VAT?> AlterVATEntity()
    {
        if (TrackedVATs.Count == 0)
        {
            Console.WriteLine("No VAT entries available.");
            Console.ReadKey(true);
            return null;
        }

        bool done = false;
        while (!done)
        {
            Console.Write($"Enter VAT index (0 to {TrackedVATs.Count - 1}): ");
            var indexInput = Console.ReadLine();
            if (!int.TryParse(indexInput, out int index) || index < 0 || index >= TrackedVATs.Count)
            {
                Console.WriteLine("Invalid index. Try again.");
                continue;
            }
            var selectedVAT = TrackedVATs[index];

            Console.WriteLine("[1] Alter VAT Value");
            Console.WriteLine("[2] Alter Juristdiction");
            Console.WriteLine("[3] Alter VAT Type");
            Console.WriteLine("[4] Alter Country");
            var fieldInput = Console.ReadLine();
            if (!int.TryParse(fieldInput, out int fieldChoice) || fieldChoice < 1 || fieldChoice > 4)
            {
                Console.WriteLine("Invalid selection. Try again.");
                continue;
            }

            switch (fieldChoice)
            {
                case 1:
                    AlterVATValue(selectedVAT);
                    break;
                case 2:
                    AlterJuristdiction(selectedVAT);
                    break;
                case 3:
                    AlterVATType(selectedVAT);
                    break;
                case 4:
                    await AlterCountry(selectedVAT);
                    break;
            }

            await UpdateSave();
            Console.WriteLine("VAT entry updated. Press Y to alter another entry or any other key to exit.");
            var key = Console.ReadKey(true);
            if (key.Key != ConsoleKey.Y)
                return selectedVAT;
        }
        return null;
    }

    private void AlterVATValue(VAT vat)
    {
        Console.Write("Enter new VAT Value: ");
        var input = Console.ReadLine();
        if (double.TryParse(input, out double newValue))
            vat.VATValue = newValue;
        else
            Console.WriteLine("Invalid VAT Value.");
    }

    private void AlterJuristdiction(VAT vat)
    {
        Console.Write("Enter new Juristdiction: ");
        var input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input))
            vat.Juristdiction = input;
        else
            Console.WriteLine("Invalid Juristdiction.");
    }

    private void AlterVATType(VAT vat)
    {
        Console.Write("Enter new VAT Type: ");
        var input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input))
            vat.VATType = input;
        else
            Console.WriteLine("Invalid VAT Type.");
    }

    private async Task AlterCountry(VAT vat)
    {
        await _ctx.Entry(vat).Reference(x => x.Country).LoadAsync();
        var countries = await _ctx.Countries.ToListAsync();
        Console.Clear();
        int i = -1;
        foreach(var cntry in countries)
        {
            i++;
            Console.WriteLine($"[{i}]: {cntry.Name}");
        }
        int selection = -1;
        if(int.TryParse(CreationHelpers.InputForFieldNClr("Select index"), out selection) && selection < countries.Count && selection >= 0)
        {
            vat.Country = countries[selection];
            await UpdateSave();
        }
            CreationHelpers.LockingReturn("Incorrect input returning..");
            return;
    }

    private async Task UpdateSave()
    {
        _ctx.UpdateRange(TrackedVATs);
        await _ctx.SaveChangesAsync();
    }
}