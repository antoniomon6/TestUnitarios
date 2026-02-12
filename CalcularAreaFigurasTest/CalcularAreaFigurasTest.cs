using _2CalcularAreaFiguras;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;


namespace PropiedadesNumTest
{
    [TestClass]
    public sealed class CalcularAreaFigurasTest
    {
        private List<(double baseRect, double alturaRect)> paresRectangulos;
        private List<double> areasEsperadas;

        [TestInitialize]
        public void Inicializar()
        {
            // Pares enteros para que la comparación con CollectionAssert sea exacta
            paresRectangulos = new List<(double baseRect, double alturaRect)>
            {
                (1, 2), // area 2
                (3, 4), // area 12
                (5, 6)  // area 30
            };
            areasEsperadas = new List<double>
            {
                2,
                12,
                30
            };
        }

        //circulo: casos correctos
        [DataTestMethod]
        [DataRow(1.0, Math.PI)]
        [DataRow(2.0, 4.0 * Math.PI)]
        [DataRow(0.5, 0.25 * Math.PI)]
        public void Circulo_ValoresCorrectos(double radio, double esperado)
        {
            double resultado = Program.circulo(radio);
            Assert.AreEqual(esperado, resultado);
        }

        //circulo: valores no positivos
        [DataTestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        [DataRow(0.0)]
        [DataRow(-1.0)]
        public void Circulo_ValorNoPositivo(double radio)
        {
            Program.circulo(radio);
        }

        //rectangulo: casos correctos
        [DataTestMethod]
        [DataRow(3.0, 4.0, 12.0)]
        [DataRow(2.5, 4.0, 10.0)]
        public void Rectangulo_ValoresCorrectos(double baseRect, double alturaRect, double esperado)
        {
            double resultado = Program.rectangulo(baseRect, alturaRect);
            Assert.AreEqual(esperado, resultado);
        }

        //rectangulo: comprobación de varias áreas
        [TestMethod]
        public void Rectangulo_VariosValores()
        {
            var areasActuales = paresRectangulos
                .Select(p => 
                Program.rectangulo(p.baseRect, p.alturaRect)).ToList();
            CollectionAssert.AreEqual(areasEsperadas, areasActuales);
        }

        //rectangulo: entradas no válidas
        [DataTestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        [DataRow(0.0, 1.0)]
        [DataRow(1.0, 0.0)]
        [DataRow(-1.0, 2.0)]
        public void Rectangulo_ValorNoPositivo(double baseRect, double alturaRect)
        {
            Program.rectangulo(baseRect, alturaRect);
        }

        //triangulo: casos correctos
        [DataTestMethod]
        [DataRow(4.0, 2.0, 4.0)]
        [DataRow(3.0, 5.0, 7.5)]
        public void Triangulo_ValoresCorrectos(double b, double h, double esperado)
        {
            double result = Program.triangulo(b, h);
            Assert.AreEqual(esperado, result);
        }

        //triangulo: entradas no válidas
        [DataTestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        [DataRow(0.0, 1.0)]
        [DataRow(1.0, 0.0)]
        [DataRow(-1.0, 2.0)]
        public void Triangulo_ValorNoPositivo(double b, double h)
        {
            Program.triangulo(b, h);
        }
    }
}