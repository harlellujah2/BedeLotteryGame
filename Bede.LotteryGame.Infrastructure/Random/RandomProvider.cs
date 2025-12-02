using Bede.LotteryGame.Application.Interfaces;

namespace Bede.LotteryGame.Infrastructure.Random;

public class RandomProvider(int seed) : IRandomProvider
{
    private readonly System.Random _random = new(seed);
    private readonly object _sync = new();

    public RandomProvider() : this(Environment.TickCount)
    {
    }

    public int Next(int min, int max)
    {
        lock (_sync)
        {
            return _random.Next(min, max);
        }
    }

    public T ChooseOne<T>(IList<T> items)
    {
        if (items == null) throw new ArgumentNullException(nameof(items));
        if (items.Count == 0) throw new ArgumentException("Cannot choose from an empty collection.", nameof(items));

        int index = Next(0, items.Count);
        return items[index];
    }

    public List<T> ChooseMany<T>(IList<T> items, int count)
    {
        if (items == null) throw new ArgumentNullException(nameof(items));
        if (count <= 0) return new List<T>();

        if (count >= items.Count) return ShuffleCopy(items);

        var copy = ShuffleCopy(items);
        var result = new List<T>(count);
        for (var i = 0; i < count; i++)
            result.Add(copy[i]);
        return result;
    }

    private List<T> ShuffleCopy<T>(IList<T> source)
    {
        List<T> copy = new(source.Count);
        copy.AddRange(source);

        lock (_sync)
        {
            for (var i = copy.Count - 1; i > 0; i--)
            {
                var j = _random.Next(0, i + 1);
                (copy[i], copy[j]) = (copy[j], copy[i]);
            }
        }

        return copy;
    }
}