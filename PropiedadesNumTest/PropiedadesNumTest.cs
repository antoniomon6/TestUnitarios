using _1PropiedadesNum;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PropiedadesNumTest
{
    [TestClass]
    public sealed class PropiedadesNumTest
    {
        private int numValido;
        private int primoValido;
        private List<string> divisoresEsperados12;

        [TestInitialize]
        public void Setup()
        {
            // Inicialización común para los tests
            numValido = 12;
            primoValido = 7;
            divisoresEsperados12 = new List<string> { "1", "2", "3", "4", "6", "12" };
        }

        //factorial: casos correctos
        [DataTestMethod]
        [DataRow(5, 120)]
        [DataRow(0, 1)]
        public void Factorial_ValoresCorrectos_DevolverValorEsperado(int input, int esperado)
        {
            int result = Program.factorial(input);
            Assert.AreEqual(esperado, result);
        }

        //factorial: caso incorrecto
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Factorial_ValorNegativo_LanzaArgumentOutOfRange()
        {
            Program.factorial(-1);
        }

        //esPrimo: varios casos
        [DataTestMethod]
        [DataRow(7, true)]
        [DataRow(2, true)]
        [DataRow(1, false)]
        [DataRow(9, false)]
        public void EsPrimo_VariosCasos_ComportamientoEsperado(int input, bool esperado)
        {
            bool result = Program.esPrimo(input);
            if (esperado)
                Assert.IsTrue(result);
            else
                Assert.IsFalse(result);
        }

        //divisores: comprobar lista con CollectionAssert
        [TestMethod]
        public void Divisores_NumeroPar_DevolverListaEsperada()
        {
            string raw = Program.divisores(numValido);
            // Normalizar: quitar newline, dividir por comas y quitar espacios
            var parts = raw.TrimEnd('\n').Split(',').Select(s => s.Trim()).ToList();
            CollectionAssert.AreEqual(divisoresEsperados12, parts);
        }

        //divisores: caso incorrecto 
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Divisores_ValorNegativo_LanzaArgumentOutOfRange()
        {
            Program.divisores(-6);
        }
    }
}
