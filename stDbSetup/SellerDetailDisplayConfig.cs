// See https://aka.ms/new-console-template for more information
using DBModel.Models;


namespace stDbSetup;

public class SellerDetailDisplayConfig : DisplayConfig<User>
{
    public override string[] SimplifiedProperties => [
            "Id",
            "UserEmail",
            "UserPhoneNumber",
            "IsBuisness",
            "password",
            "Seller.SellerScore",
            "[Seller.Locations.Country.Name, Adress, Longitude, Lattitude]",
            "[Seller.ItemHeaders.PostTitle, Seller.ItemHeaders.Item.UnitPrice, Seller.ItemHeaders.ListedDate]"
        ];
    public override string[] DetailedProperties => SimplifiedProperties;
}









