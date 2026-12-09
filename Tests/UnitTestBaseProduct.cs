using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using HojaevaSZ_01_03;

namespace Tests
{
    [TestClass]
    public class UnitTestBaseProduct
    {
        // Тесты методов класса базового продукта
        [TestMethod]
        public void TestMethod_BaseProduct_1_GetQ()
        {
            var product = new BaseProduct("product 1", 10.0, 10.0);
            double result = 130.0;
            Assert.AreEqual(result, product.GetQ(), 0.01);
        }

        [TestMethod]
        public void TestMethod_BaseProduct_2_GetQ()
        {
            var product = new BaseProduct("product 1", 0.0, 10.0);
            double result = 80.0;
            Assert.AreEqual(result, product.GetQ(), 0.01);
        }

        [TestMethod]
        public void TestMethod_BaseProduct_3_GetQ()
        {
            var product = new BaseProduct("product 1", 40.05, 5.5);
            double result = 244.25;
            Assert.AreEqual(result, product.GetQ(), 0.01);
        }

        [TestMethod]
        public void TestMethod_BaseProduct_1_GetInfo()
        {
            var product = new BaseProduct("product 1", 10.0, 14.0);
            string result = "Продукт: product 1 | Белки: 10 | Углеводы: 14";
            Assert.AreEqual(result, product.GetInfo());
        }
    }
}
