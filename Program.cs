interface IRequest { }

interface IResponse { }

public readonly struct F<T>(Func<T, T> func)
{
    public Func<T, T> Value { get; } = func;

    public static implicit operator F<T>(Func<T, T> func) => new(func);

    public static implicit operator Func<T, T>(F<T> f) => f.Value;

    public static F<T> operator |(F<T> left, F<T> right)
    {
        return new F<T>(x => right.Value(left.Value(x)));
    }
}

public readonly struct G<T, V>(Func<T, V> func)
{
    public Func<T, V> Value { get; } = func;

    public static implicit operator G<T, V>(Func<T, V> func) => new(func);

    public static implicit operator Func<T, V>(G<T, V> g) => g.Value;

    public static G<T, V> operator |(F<T> left, G<T, V> right)
    {
        return new G<T, V>(x => right.Value(left.Value(x)));
    }
}

class Program
{
    public static void Main(string[] args)
    {
        IEnumerable<F<int>> funcs = [new(x => x * 2), new(x => x + 3), new(x => x * x)];

        G<int, string> toString = new(x => x.ToString());

        var composed = funcs.Aggregate((a, b) => a | b) | toString;

        Console.WriteLine(((Func<int, string>)composed)(5)); // 169
    }
}
