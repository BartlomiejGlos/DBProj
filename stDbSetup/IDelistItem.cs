// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

public interface IDelistItem
{
    public ItemsDbContext Ctx { get; }
    public Task DelistAsync(Seller seller);
}
