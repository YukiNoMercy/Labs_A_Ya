using System.Drawing;

namespace TestProject1
{
    [TestClass]
    public sealed class TestForTask2
    {
        [DataTestMethod]
        [DataRow(5, 7)]
        [DataRow(4.8, 2.5)]
        [DataRow(19, 3)]
        public void Test_Area(double a, double b)
        {
            Rectangle ob = new Rectangle(a, b);

            double area = a * b;

            Assert.AreEqual(area, ob.Area);
        }

        [DataTestMethod]
        [DataRow(5, 7)]
        [DataRow(4.8, 2.5)]
        [DataRow(19, 3)]
        public void Test_Perimeter(double a, double b)
        {
            Rectangle ob = new Rectangle(a, b);

            double perim = (a + b) * 2;

            Assert.AreEqual(perim, ob.Perimeter);
        }
    }


}