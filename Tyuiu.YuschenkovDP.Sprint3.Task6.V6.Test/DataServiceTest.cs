using Tyuiu.YuschenkovDP.Sprint3.Task6.V6.Lib;

namespace Tyuiu.YuschenkovDP.Sprint3.Task6.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumTheDivisors()
        {
            DataService ds = new DataService();

            int startValue = 16;
            int stopValue = 24;

            int res = ds.GetSumTheDivisors(startValue, stopValue);
            int wait = 10;

            Assert.AreEqual(wait, res);
        }
    }
}