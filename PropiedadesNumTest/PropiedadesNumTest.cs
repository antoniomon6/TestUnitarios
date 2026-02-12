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
            int resultado = Program.factorial(input);
            Assert.AreEqual(esperado, resultado);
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
            bool resultado = Program.esPrimo(input);
            if (esperado)
                Assert.IsTrue(resultado);
            else
                Assert.IsFalse(resultado);
        }

        //divisores: comprobar lista con CollectionAssert
        [TestMethod]
        public void Divisores_NumeroPar_DevolverListaEsperada()
        {
            string resultado = Program.divisores(numValido);
            // Normalizar: dividir por comas y quitar salto de linea
            List<String> partes = resultado.TrimEnd('\n').Split(',').ToList();
            CollectionAssert.AreEqual(divisoresEsperados12, partes);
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
