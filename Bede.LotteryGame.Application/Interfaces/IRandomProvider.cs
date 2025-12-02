namespace Bede.LotteryGame.Application.Interfaces;

public interface IRandomProvider
{
    int Next(int min, int max);
    T ChooseOne<T>(IList<T> items);
    List<T> ChooseMany<T>(IList<T> items, int count);
}
