using symacyfr;
namespace TestProject1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(21, Sumy.SumaCyfr(123456));
            Assert.AreEqual(0, Sumy.SumaCyfr(0));
        }
        [TestMethod]
        public void TestMethod2()
        {
            Assert.AreEqual(9, Sumy.SumaCyfrNieparzystych(123456));
            Assert.AreEqual(9, Sumy.SumaCyfrNieparzystych(654321));
            Assert.AreEqual(0, Sumy.SumaCyfrNieparzystych(2468));           
        }
    }
}
