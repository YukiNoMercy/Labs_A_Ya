using System.Drawing;

namespace TestProject1
{
    [TestClass]
    public sealed class Test1
    {
        [DataTestMethod]
        [DataRow(-1,-1)]
        [DataRow(1,-1)]
        [DataRow(1,1)]
        [DataRow(-1,1)]
        public void TestConstructorPoint(int a, int b)
        {
            Point ob = new Point(a,b);
            Assert.AreEqual(ob.get_coordX, a);
            Assert.AreEqual(ob.get_coordY, b);
        }

        [TestMethod]
        public void TestConstructor3() 
        { 
            Point a = new Point(0, 0);
            Point b = new Point(0, 1);
            Point c = new Point(1, 0);

            Figure ob = new Figure("triengle", a, b, c);
            Assert.AreEqual(ob.Name, "triengle");


        }

        [TestMethod]
        public void TestConstructor4()
        {
            Point a = new Point(0, 0);
            Point b = new Point(0, 1);
            Point c = new Point(1, 0);
            Point d = new Point(1, 1);

            Figure ob = new Figure("quadrangleic", a, b, c, d);
            Assert.AreEqual(ob.Name, "quadrangleic");
        }

        [TestMethod]
        public void TestConstructor5()
        {
            Point a = new Point(0, 0);
            Point b = new Point(0, 1);
            Point c = new Point(1, 0);
            Point d = new Point(1, 1);
            Point e = new Point(4, 2);

            Figure ob = new Figure("pentagon", a, b, c, d, e);
            Assert.AreEqual(ob.Name, "pentagon");
        }

        [TestMethod]
        public void TestLebgthSide()
        {
            Point a = new Point(0, 0);
            Point b = new Point(0, 3);
            Point c = new Point(2, 3);
            Point e = new Point(5, 1);
            Point d = new Point(5, 0);

            Figure ob = new Figure(a, b, c, d, e);

            Assert.AreEqual(ob.LenghtSide(a, b), 3);
            Assert.AreEqual(ob.LenghtSide(e, d), 1);
            Assert.AreEqual(ob.LenghtSide(b, c), 2);
        }

        [TestMethod]
        public void TestPerimetrCalculator()
        {
            Point a = new Point(0, 0);
            Point b = new Point(0, 3);
            Point c = new Point(3, 3);
            Point d = new Point(3, 0);

            Figure ob1 = new Figure(a, b, c, d);
            Figure ob2 = new Figure(a, b, c);

            Assert.AreEqual(ob1.PerimeterCalculator(), 12);
            Assert.AreEqual(ob2.PerimeterCalculator(), 6 + Math.Sqrt(18));
        }
    }

}
