using Tyuiu.YuschenkovDP.Sprint3.Task3.V18.Lib;

namespace Tyuiu.YuschenkovDP.Sprint3.Task3.V18.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidReplaceNumOnChar()
        {
            DataService ds = new DataService();

            string str = "4n5nvf 56 bgy";
            char chr = 'n';

            string res = ds.ReplaceNumOnChar(str, chr);
            string wait = "nnnnvf nn bgy";

            Assert.AreEqual(wait, res);
        }
    }
}
