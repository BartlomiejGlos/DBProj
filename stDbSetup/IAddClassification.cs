// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

public interface IAddClassification
{
    public Task<GPCClassificationAttributeJunction?> AddClassification(ItemsDbContext ctx);
    public Task AddGPCChildren(GPCClassifications junct, ItemsDbContext ctx);
}
