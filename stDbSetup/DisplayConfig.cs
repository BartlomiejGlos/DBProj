// See https://aka.ms/new-console-template for more information

namespace stDbSetup;

public abstract class DisplayConfig<T>
{
    public virtual string[] SimplifiedProperties { get; }

    public virtual string[] DetailedProperties { get; }
  
}
    

