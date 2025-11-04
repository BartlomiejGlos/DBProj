// See https://aka.ms/new-console-template for more information
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Identity.Client;

using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;


namespace stDbSetup;
public class DisplayItem<T>
{
    protected virtual DisplayConfig<T> ItemDisplayConfig { get; }
    private readonly static char RightTurnU = '┏'; 
    private readonly static char LeftTurnU = '┓';  
    private readonly static char RightTurnD = '┗'; 
    private readonly static char LeftTurnD = '┛'; 
    private readonly static char HWall = '━'; 
    private readonly static char VWall = '┃';
    private string SimpleDisplayBox { get; set; }
    private string ComplexDisplayBox { get; set; }
    public int SimplifiedItemWidth { get; set; }
    public virtual int SimplifiedHeight => (2 + this.ItemDisplayConfig.SimplifiedProperties.Length);
    public virtual int ComplexHeight => (2 + ItemDisplayConfig.DetailedProperties.Length);
    public int ComplextItemWidth { get; set; }
    private T Item { get; set; }
    public T GetItem()
    {
        return this.Item;
    }
    public DisplayItem(T Item)
    {
        this.Item = Item;
    }

    public virtual string Display(bool isDetailed)
    {
        if(ComplexDisplayBox is not null && SimpleDisplayBox is not null)
        {
            return isDetailed ? ComplexDisplayBox : SimpleDisplayBox;
        }
        var propsToShow = isDetailed
            ? ItemDisplayConfig.DetailedProperties
            : ItemDisplayConfig.SimplifiedProperties;

        var lines = BuildPropertyLines(Item, propsToShow);
        int maxLineWidth = lines.Any()
            ? lines.Max(line => line.Length)
            : 0;
        SimplifiedItemWidth = maxLineWidth;
        ComplextItemWidth = maxLineWidth;
        if (isDetailed)
        {
            ComplexDisplayBox = BuildBox(lines, maxLineWidth);

            Console.WriteLine(ComplexDisplayBox);
            return ComplexDisplayBox;
        }
        SimpleDisplayBox = BuildBox(lines, maxLineWidth);
        return SimpleDisplayBox;
    }
    private List<string> CollectionResolve(object entity, string propName, Type type)
    {
        List<string>? lines = new();
        if (IsCollectionType(type))
        {
            var collection = entity as IEnumerable;
            if (collection != null)
            {
                string? adjusted = null;
                if (propName.Contains(".")) 
                    adjusted = propName.Remove(0, propName.IndexOf(".")+1);
                lines.Add($"[");
                int count = 0;
                foreach (var item in collection)
                {
                    if (item is null)
                    {
                        lines.Add("No Value");
                        continue;
                    }
                    var enumeratedType = item.GetType();
                    List<string>? listItem = new();
                    if (adjusted.Contains("."))
                        listItem = GetNestedProperties(item, adjusted, enumeratedType);
                    else if (!adjusted.Contains(".") && IsSimpleType(enumeratedType))
                            lines.Add($"{count}: {item.ToString()}");
                        else
                            lines.AddRange(BuildPropertyLines(item, [adjusted]));
                    if (listItem.Count > 0)
                        lines.AddRange(listItem);
                    count++;
                }
            }
            else
            {
                lines.Add($"{propName}: [Collection is null or invalid]");
            }
        }
        if(lines.Count-1 > 0)
        {
            lines.Add("]");
        }
      return lines;
    }
    private List<string?> GetNestedProperties(object entity, string propName, Type type)
    {
        List<string> lines = new();
        var split = propName.Split(".").ToList();
        var nestedInfo = type.GetProperty(split[0], BindingFlags.Public | BindingFlags.Instance);
        if (nestedInfo is null)
            return lines;
        var instance = nestedInfo.GetValue(entity);
        var collectionCheck = CollectionResolve(instance, propName, nestedInfo.PropertyType);
        if (collectionCheck.Count > 0)
            return collectionCheck;
        if (instance is not null)
        {
            if(split.Count > 1)
                split.RemoveAt(0);

            var res = BuildPropertyLines(instance,
                [string.Join(".",
                split)]);
            lines.AddRange(res);
        }
        return lines;
    }
    private List<string> BuildPropertyLines(object entity, string[] propertyNames)
    {
        var lines = new List<string>();
        var notFound = new List<string>();
        var type = entity.GetType();
        foreach(var propName in propertyNames) {

            if (propName.StartsWith('['))
            {
                var listedProps = propName.Remove(0, 1).Remove(propName.Length-2, 1);
                var split = listedProps.Split(", ");
                lines.Add("ListSummary:");
                StringBuilder sb = new();
                List<string> listSum = new();
                int propNumber = split.Length;
                int itemsLen = 0;
                int it = 0;
                foreach(var prop in split)
                {
                    var tCol = entity.GetType();
                    var firstProp = tCol.GetProperty(prop.Substring(0, prop.IndexOf(".")));
                    var objList = firstProp.GetValue(entity);
                    var propCol = CollectionResolve(objList, prop, firstProp.PropertyType);
                    if(propCol.Count > 1)
                    {
                        propCol.RemoveAt(0);
                        propCol.RemoveAt(propCol.Count - 1);
                    }
                    listSum.AddRange(propCol);
                    it++;
                    if (it == 1)
                        itemsLen = listSum.Count;
                }
                for(int j =0; j < itemsLen; j++)
                {
                    int i = 0;
                    for(int k = 0; k < propNumber; k++)
                    {
                        var val = $"\t{listSum[j + i]}\t|";
                        sb.Append(val);
                        if (val.StartsWith('['))
                        {
                            sb.Remove(sb.Length - val.Length - 1, val.Length);
                            while (!val.StartsWith(']'))
                            {
                                sb.Append(listSum[j + i] +", ");
                                j++;
                            }
                        }
                        i += itemsLen;
                    }
                    lines.Add(sb.ToString());
                    sb.Clear();
                }
                lines.Add(sb.ToString());
                continue;
            }
            if (propName.Contains("."))
            {
                var nested =GetNestedProperties(entity, propName, type);
                lines.AddRange(nested ?? [propName + ": Not Found"]);
                continue;
            }
            var propInfo = type.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance);
            if (propInfo == null)
            {
                notFound.Add(propName);
                continue;
            }
            var value = propInfo.GetValue(entity);

            if (value == null)
            {
                lines.Add($"{propName}: not specified");
                continue;
            }
            var propType = propInfo.PropertyType;
            if (IsSimpleType(propType))
            {
                lines.Add($"{propName}: {value}");
                continue;
            }
            var collection = CollectionResolve(value, propName, propType);
            if (collection.Count > 0)
                lines.AddRange(collection);
        }
        return lines;
    }

    private string BuildBox(List<string> lines, int maxWidth)
    {
        var sb = new StringBuilder();

        sb.AppendLine(BuildTopBorder(maxWidth));

        foreach (var line in lines)
        {
            string padded = line.PadRight(maxWidth);
            sb.AppendLine($"{VWall} {padded} {VWall}");
        }

        sb.AppendLine(BuildBottomBorder(maxWidth));

        return sb.ToString();
    }

    private string BuildTopBorder(int innerWidth)
    {
        return $"{RightTurnU}{new string(HWall, innerWidth + 2)}{LeftTurnU}";
    }

    private string BuildBottomBorder(int innerWidth)
    {
        return $"{RightTurnD}{new string(HWall, innerWidth + 2)}{LeftTurnD}";
    }
    
    private bool IsSimpleType(Type type)
    {
        if (type.IsPrimitive
            || type.IsEnum
            || type == typeof(string)
            || type == typeof(decimal)
            || type == typeof(DateTime)
            || type == typeof(DateTimeOffset)
            || type == typeof(TimeSpan)
            || type == typeof(Guid)
            || type == typeof(double)
            || type == typeof(float)
            || (IsNullable(type) &&
                IsSimpleType(Nullable.GetUnderlyingType(type))))
        {
            return true;
        }
        return false;
    }
    private bool IsNullable(Type type)
    {
        if(type.IsGenericType 
            && type.GetGenericTypeDefinition()
            == typeof(Nullable<>))
        {
            return true;
        }
        return false;
    }

    private bool IsCollectionType(Type type)
    {
        if (type == typeof(string)) return false;
        return typeof(IEnumerable).IsAssignableFrom(type) 
            || typeof(IEnumerable<>).IsAssignableFrom(type);
    }
}
