// See https://aka.ms/new-console-template for more information
using DBModel;
using DBModel.Models;

using System.Runtime.InteropServices.ObjectiveC;


namespace stDbSetup;

public static class SingleTons
{
    public static IAlterLocations AlterLocationsSingleTon(IList<Location> trackedLocations, ItemsDbContext context)
    {
        return new AlterLocations(context, trackedLocations);
    }
    public static DisplayItem<T> DisplayItemFactorySingleton<T>(T element)
    {
        if (element is GPCClassificationAttributeJunction junction)
            return (DisplayItem<T>)(object)(new GPCDisplay(junction));
        if (element is User user)
            return (DisplayItem<T>)(object)(new DisplayAlterUserInfo(user));
        if (element is ItemHeader header)
            return (DisplayItem<T>)(object)(new AlterItemheader(header));
        return new DisplayItem<T>(element);
    }
    internal static Manager<T> MangerFactorySingleton<T>() where T: Manager<T>, new()
    {
        return  Manager<T>.Init();
    }
}
    

