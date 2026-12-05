using Tyuiu.YuschenkovDP.Sprint3.Task7.V14.Lib;

namespace Tyuiu.YuschenkovDP.Sprint3.Task7.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            int len = stopValue - startValue + 1;
            double[] waitArray = new double[len];

            waitArray[0] = -18.37;
            waitArray[1] = -14.62;
            waitArray[2] = -9.97;
            waitArray[3] = -5.73;
            waitArray[4] = -2.85;
            waitArray[5] = -5.00;
            waitArray[6] = -2.46;
            waitArray[7] = -1.16;
            waitArray[8] = 2.02;
            waitArray[9] = 4.62;
            waitArray[10] = 7.71;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            CollectionAssert.AreEqual(waitArray, res);
        }
    }
}