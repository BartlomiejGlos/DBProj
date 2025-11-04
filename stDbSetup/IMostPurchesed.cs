// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;

public interface IMostPurchesed
{
    public Client _client { get; set; }
    const long hexWeek = 0x58028E44000;
    public Task<List<ItemHeader>> GetMostPurchasedItemHeadersAsync(int limit);
    public Task<List<ItemHeader>>? RunQueryByWithinWindow(int limit, long StartTicks, long EndTicks);
}

