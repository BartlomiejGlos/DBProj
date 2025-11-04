// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

public interface IDeleteUser
{
    public ItemsDbContext Ctx { get; }
    public Task DeleteUserAsync(User user);
}
