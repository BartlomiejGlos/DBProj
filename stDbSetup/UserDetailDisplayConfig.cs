// See https://aka.ms/new-console-template for more information
using DBModel.Models;


namespace stDbSetup;

public class UserDetailDisplayConfig : DisplayConfig<User>
{
    public override string[] SimplifiedProperties => [
            "Id",
            "UserEmail",
            "UserPhoneNumber",
            "IsBuisness",
            "password",
            "[Locations.Country.Name, Locations.Adress, Locations.Longitude, Locations.Lattitude]"
        ];
    public override string[] DetailedProperties => SimplifiedProperties;
}
