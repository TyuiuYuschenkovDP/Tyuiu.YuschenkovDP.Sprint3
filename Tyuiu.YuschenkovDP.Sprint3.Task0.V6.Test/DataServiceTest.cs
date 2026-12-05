using Tyuiu.YuschenkovDP.Sprint3.Task0.V6.Lib;

namespace Tyuiu.YuschenkovDP.Sprint3.Task0.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMultiplySeries()
        {
            DataService ds = new DataService();

            int startValue = 1;
            int stopValue = 15;

            double res = ds.GetMultiplySeries(startValue, stopValue);

            double expectedRaw = 1;
            for (int k = startValue; k <= stopValue; k++)
            {
                expectedRaw *= 1.0 / Math.Pow(Math.Cos(5) + 1, k);
            }
            double wait = Math.Round(expectedRaw, 3);

            Assert.AreEqual(wait, res);
        }
    }
}
