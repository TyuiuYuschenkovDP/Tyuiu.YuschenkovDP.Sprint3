using Tyuiu.YuschenkovDP.Sprint3.Task2.V1.Lib;

namespace Tyuiu.YuschenkovDP.Sprint3.Task2.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumSeries()
        {
            DataService ds = new DataService();

            int startValue = 1;
            int stopValue = 10;

            double res = ds.GetSumSeries(startValue, stopValue);

            double expectedRaw = 0;
            int i = startValue;
            do
            {
                expectedRaw += Math.Sin(i) * Math.Pow(1.0 / 2.0, 2);
                i++;
            } while (i <= stopValue);

            double wait = Math.Round(expectedRaw, 3);

            Assert.AreEqual(wait, res);
        }
    }
}
