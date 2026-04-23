using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using практика_модуля_1;

namespace UnitTestProject
{
    [TestClass]
    public class UnitTest1
    {
        // очищаем список перед каждым тестом, чтобы не было ошибок
        [TestMethod]
        public void Clear()
        {
            RoadSurface.ClearList();
        }

        //-------------------Тесты для базового класса-------------------
        [TestMethod]
        public void RoadSurface_GetQuality_Test()
        {
            RoadSurface r1 = new RoadSurface("Тип покрытия", 100, 2.5);
            double q = r1.GetQuality();
            Assert.AreEqual(250.0, q, 0.01);
        }

        [TestMethod]
        public void RoadSurface_IsValid_TestTrue()
        {
            RoadSurface r1 = new RoadSurface("Тип покрытия", 100, 2.5);
            Assert.IsTrue(r1.isValid());
        }

        [TestMethod]
        public void RoadSurface_IsValid_EmptType_TestFalse()
        {
            RoadSurface r1 = new RoadSurface("", 100, 2.5);
            Assert.IsFalse(r1.isValid());
        }

        [TestMethod]
        public void RoadSurface_IsValid_NullType_TestFalse()
        {
            RoadSurface r1 = new RoadSurface(null, 100, 2.5);
            Assert.IsFalse(r1.isValid());
        }

        [TestMethod]
        public void RoadSurface_IsValid_Square1_TestFalse()
        {
            RoadSurface r1 = new RoadSurface("Покрытие", 0, 2.5);
            Assert.IsFalse(r1.isValid());
        }

        [TestMethod]
        public void RoadSurface_IsValid_Square2_TestFalse()
        {
            RoadSurface r1 = new RoadSurface("Покрытие", -100, 2.5);
            Assert.IsFalse(r1.isValid());
        }

        [TestMethod]
        public void RoadSurface_IsValid_Сoeficient1_TestFalse()
        {
            RoadSurface r1 = new RoadSurface("Покрытие", 100, 0);
            Assert.IsFalse(r1.isValid());
        }

        [TestMethod]
        public void RoadSurface_IsValid_Сoeficient2_TestFalse()
        {
            RoadSurface r1 = new RoadSurface("Покрытие", 100, -2.5);
            Assert.IsFalse(r1.isValid());
        }
    }
}
