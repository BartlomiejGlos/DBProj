// See https://aka.ms/new-console-template for more information
using DBModel.Models;

using Microsoft.Identity.Client;


namespace stDbSetup;
public class ItemDisplayConfig: DisplayConfig<ItemHeader>
{
        public override string[] SimplifiedProperties => [
            "PostTitle",
            "UnitPrice",
            "ShipmentAvailable",
            "Item.ItemFamily.ClassAttribute.GPCClassification.GPCName",
            "",
            "",
            ""
        ];

        public override string[] DetailedProperties => [ 
                                                    "Id",
                                                    "Item.ItemName",
                                                    "Item.ItemSpecificDescription",
                                                    "Item.UnitStock",
                                                    "Item.ItemsPerUnit",
                                                    "UnitPrice",
                                                    "ShipmentAvailable",
                                                    "Item.ItemFamily.ClassAttribute.GPCClassification.GPCName",
                                                    "Item.ItemFamily.ClassAttribute.GPCClassification.GPCID",
                                                    "DeListDate",
                                                    "[Locations.Adress, Locations.Country.Name, Locations.Longitude, Locations.Lattitude]",
                                                    "",
                                                    ];
}









