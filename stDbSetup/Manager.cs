/// <summary>
/// At Home CRTP.. bring me back c++ please
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class Manager<T> : IRunAsync, IInit<T> where T : class, new()
{
    public static T Init()
    {
        return new T();
    }

    public abstract Task RunAsync();
}
