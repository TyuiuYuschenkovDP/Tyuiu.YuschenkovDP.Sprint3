using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.YuschenkovDP.Sprint3.Task2.V1.Lib
{
    public class DataService : ISprint3Task2V1
    {
        public double GetSumSeries(int startValue, int stopValue)
        {
            double sumSeries = 0;
            int i = startValue;

            // Используем цикл do-while
            do
            {
                // Приводим i к double для корректной работы функции Math.Sin
                // (1.0 / 2.0) гарантирует вещественное деление
                sumSeries += Math.Sin(i) * Math.Pow(1.0 / 2.0, 2);
                i++;
            }
            while (i <= stopValue);

            return Math.Round(sumSeries,3);
        }
    }
}
