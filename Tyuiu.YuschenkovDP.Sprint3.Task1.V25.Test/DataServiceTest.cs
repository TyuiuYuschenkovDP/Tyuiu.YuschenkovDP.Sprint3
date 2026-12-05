using Tyuiu.YuschenkovDP.Sprint3.Task1.V25.Lib;

namespace Tyuiu.YuschenkovDP.Sprint3.Task1.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMultiplySeries()
        {
            DataService ds = new DataService();

            int value = 2;
            int startValue = 1;
            int stopValue = 6;

            double res = ds.GetMultiplySeries(value, startValue, stopValue);

            double expectedRaw = 1;
            int k = startValue;
            while (k <= stopValue)
            {
                expectedRaw *= (Math.Pow(value, k) - 0.25) * Math.Cos(5);
                k++;
            }
            double wait = Math.Round(expectedRaw, 3);

            Assert.AreEqual(wait, res);
        }
    }
}
