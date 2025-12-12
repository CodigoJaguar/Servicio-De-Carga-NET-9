using ServicioDeCarga;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TestProject
{
    [TestFixture]
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            Assert.Pass();
        }

        [Test]
        public void CheckArraySizes_ReturnsTrue_WhenArraysAreSameLength()
        {
            string[] array1 = { "a", "b", "c" };
            string[] array2 = { "1", "2", "3" };

            bool result = Functions.checkArraySizes(array1, array2);
            Assert.That(result, Is.True);
        }

        [Test]
        public void CheckArraySizes_ReturnsFalse_WhenArraysAreDifferentLength()
        {
            string[] array1 = { "a", "b" };
            string[] array2 = { "1", "2", "3" };

            bool result = Functions.checkArraySizes(array1, array2);

            Assert.That(result, Is.False);
        }




    }
}
