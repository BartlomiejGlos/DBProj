// See https://aka.ms/new-console-template for more information
using DBModel;

using System.Collections;
using System.Reflection;


namespace stDbSetup;

//this is likely a dud, no point in wasting time and energy here, the alteration of existing items is far too 
// complicated to do generically, it's not impossible but it would take way too long.
// challenges like getting the item tracked by the context, making sure to display allowed input options for a field
// inserting new values where possible into the db, tying the editing to different levels of user authority...
// not worth the trouble for now.
public class AlterItem<T>(DisplayItem<T> item) where T : class
{
    T Item { get; set; } = item.GetItem();
    DisplayItem<T> _displayRef = item;
    private object? ParseInput(string value, Type prop)
    {
            object? parseResult = null;
            var paramInfo = new ParameterModifier(2);
            paramInfo[1] = true;
            var methodInfo = prop.GetMethod(
                "TryParse",
                BindingFlags.Public | BindingFlags.Static,
                null,
                [typeof(bool)],
                [paramInfo]);
            methodInfo.Invoke(Item,
                [value, parseResult]);
        return parseResult;
    }
    public void AlterField(string fieldName, string value)
    {
        var ctx = new ItemsDbContext();
        if(!fieldName.Contains("."))
        {
            var type = Item.GetType();
            var prop = type.GetRuntimeProperty(fieldName);
            if(IsSimple(prop.PropertyType))
            {
                prop.SetValue(Item, ParseInput(value, prop.PropertyType));
                return;
            }
            if (IsCollection(prop.PropertyType))
            {
                Console.WriteLine("Insert Index of the Item that you want to modify");
                var item = Console.ReadLine();

                int resl = 0;
                if(int.TryParse(item, out resl) 
                    && resl > -1)
                {
                    //
                    //Need to ensure that the property is loaded from the DB...
                    //Also this is a design issue, do we allow for creation of new lists?
                    //Also what if the value is tied to some Foreign key? suppose we just attempt to update 
                    // and if the user didn't insert the correct value the change gets rolled back?
                    //  likely should print out the allowed keyed values...
                    //
                    var enumerated = prop.GetValue(Item) as IList;
                    int index = 0;
                    if(enumerated is not null)
                    {
                        if(resl <= enumerated?.Count)
                        {
                            var toEdit = enumerated[resl];
                            if (IsSimple(toEdit?.GetType()))
                            {
                                ListInsert(toEdit, value, enumerated, resl);
                                Console.WriteLine($"List was updated at Index: {resl}");
                                Console.ReadKey(true);
                                return;
                            }
                        }
                    }
                    
                    Console.WriteLine("Inserted Index Out of Range or List NonExistent");
                    return;
                }
                Console.WriteLine("Could'nt parse index, exiting");
                Console.ReadKey(true);
                return;
            }
        }
        ResolveNestedType(fieldName, value, typeof(T));
    }
    private void ListInsert<T>(T toEdit, string value, IList propList, int index)
    {
        var editType = toEdit.GetType();
        var insert = ParseInput(value, editType);
        propList.RemoveAt(index);
        propList.Insert(index, insert);
    }
    private void ResolveNestedType(string fieldName, string value, Type type)
    {
        if (!fieldName.Contains("."))
        {
            AlterField(fieldName, value);
        }
        if (!IsCollection(type))
        {
            var props = fieldName.Split(".");
            var prop = type.GetRuntimeProperty(props[0]);
            var proplist = props.ToList();
            proplist.RemoveAt(0);
            ResolveNestedType(string.Join(".", proplist), value, prop.PropertyType);
            return;
        }
    }
    private bool IsSimple(Type type)
    {
        return (type.IsPrimitive
               || type.IsEnum
               || type == typeof(string)
               || type == typeof(byte)
               || type == typeof(char)
               || type == typeof(int)
               || type == typeof(long)
               || type == typeof(float)
               || type == typeof(decimal)
               || type == typeof(DateOnly)
               || type == typeof(DateTime));
    }
    private bool IsCollection(Type type)
    {
        if (type == typeof(string)) return false;
        return typeof(IEnumerable).IsAssignableFrom(type) 
            || typeof(IEnumerable<>).IsAssignableFrom(type);
    }
}

    

