using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using HojaevaSZ_01_03;

namespace Tests
{
    [TestClass]
    public class UnitTestSubProduct
    {
        // Тесты методов класса дочернего продукта
        [TestMethod]
        public void TestMethod_SubProduct_1_GetQ()
        {
            var product = new SubProduct("subpoduct 1", 10.0, 6.0, 4.0);
            double result = 153.6;
            Assert.AreEqual(result, product.GetQ(), 0.01);
        }

        [TestMethod]
        public void TestMethod_SubProduct_2_GetQ()
        {
            var product = new SubProduct("subpoduct 1", 10.0, 6.0, 30.0);
            double result = 447.0;
            Assert.AreEqual(result, product.GetQ(), 0.01);
        }

        [TestMethod]
        public void TestMethod_SubProduct_3_GetQ()
        {
            var product = new SubProduct("subpoduct 1", 10.0, 0.0, 4.0);
            double result = 96.0;
            Assert.AreEqual(result, product.GetQ(), 0.01);
        }

        [TestMethod]
        public void TestMethod_SubProduct_4_GetQ()
        {
            var product = new SubProduct("subpoduct 1", 10.0, 6.0, 0.0);
            double result = 117.6;
            Assert.AreEqual(result, product.GetQ(), 0.01);
        }

        [TestMethod]
        public void TestMethod_SubProduct_1_GetInfo()
        {
            var product = new SubProduct("subproduct 1", 10.0, 14.0, 0);
            string result = "Продукт: subproduct 1 | Белки: 10 | Углеводы: 14 | Жиры: 0";
            Assert.AreEqual(result, product.GetInfo());
        }
    }
}
