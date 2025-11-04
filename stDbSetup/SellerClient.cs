// See https://aka.ms/new-console-template for more information

using DBModel.Models;

public class SellerClient : UserClient
{
    public SellerClient(IEnumerable<ShippingCarriers> carriers, bool signedin, User user, Country country) : base(carriers, user)
    {
        this.CurrentCountry = country;
        this.IsSignedIn = signedin;
    }
    public override async Task<Menu<ItemHeader>> StartMenuAsync()
    {
        return await base.StartMenuAsync();
    }
}
