using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.YuschenkovDP.Sprint3.Task7.V14.Lib
{
    public class DataService : ISprint3Task7V14
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];

            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = Math.Sin(x) + 1;
                double y;

                if (Math.Abs(denom) < 1e-12)
                {
                    y = 0;
                }
                else
                {
                    y = 2 * x - 4 + (2.0 * x - 1) / denom;
                    y = Math.Round(y, 2);
                }

                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}
