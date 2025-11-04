// See https://aka.ms/new-console-template for more information
using DBModel.Models;


namespace stDbSetup;

public class OrderDetailsDisplayConfig : DisplayConfig<OrderDetails>
{
    public override string[] SimplifiedProperties => [
        "PurchaseDate",
        "Id",
        "TransactionTotal",
        "OrderShippingDetails.DeliveryLocation.Adress"
        ];
    public override string[] DetailedProperties => [
        "Id",
        "FK_UserId",
        "PurchaseDate",
        "PurchaseTotal",
        "DeliveryTotal",
        "AdditionalFees",
        "TransactionTotal",
        "OrderShippingDetails.TrackingNumber",
        "OrderShippingDetails.ShippingPrice",
        "OrderShippingDetails.ShippingCarrier.Name",
        "OrderShippingDetails.DeliveryLocation.Adress",
        "[ItemsOrderQuantities.ItemHeader.Item.ItemName, ItemsOrderQuantities.Quantity]",
        ];
}









