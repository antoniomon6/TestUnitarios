
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using UsuariosGymNet7;

namespace UsuariosGymTest
{
    [TestClass]
    public sealed class ServicioUsuarioGymTest
    {
        private ServicioUsuarioGym servicio;
        private UsuarioGym usuario;

        [TestInitialize]
        public void Inicializar()
        {
            servicio = new ServicioUsuarioGym();
            // usuario por defecto válido
            usuario = new UsuarioGym
            {
                NumUsuario = 1,
                Edad = 30,
                Peso = 70.0,
                Estatura = 1.75
            };
        }

        //UsuarioValido: casos válidos
        [DataTestMethod]
        [DataRow(16, 30.0, 1.30)]
        [DataRow(89, 30.0, 2.30)]
        [DataRow(25, 80.0, 1.75)]
        public void UsuarioValido_ValoresValidos(int edad, double peso, double estatura)
        {
            usuario.Edad = edad;
            usuario.Peso = peso;
            usuario.Estatura = estatura;

            bool valido = servicio.UsuarioValido(usuario);

            Assert.IsTrue(valido);
            Assert.IsNotNull(servicio.Errores);
            Assert.AreEqual(0, servicio.Errores.Count);
        }

        //UsuarioValido: casos inválidos Odio los tests :(
        [DataTestMethod]
        [DataRow(15, 50.0, 1.70, "La edad debe estar dentro del rango 16-89")]   // edad < 16
        [DataRow(90, 50.0, 1.70, "La edad debe estar dentro del rango 16-89")]   // edad >= 90
        [DataRow(20, 29.9, 1.70, "El peso debe ser de al menos 30 kilos")]       // peso < 30
        [DataRow(20, 50.0, 1.20, "La estatura debe ser de al menos 130 cms e inferior a 230 cms")] // estatura < 1.30
        [DataRow(20, 50.0, 2.40, "La estatura debe ser de al menos 130 cms e inferior a 230 cms")] // estatura > 2.30
        public void UsuarioValido_ValoresInvalidos(int edad, double peso, double estatura, string mensajeEsperado)
        {
            usuario.Edad = edad;
            usuario.Peso = peso;
            usuario.Estatura = estatura;

            bool valido = servicio.UsuarioValido(usuario);

            Assert.IsFalse(valido);
            Assert.IsNotNull(servicio.Errores);
            
            CollectionAssert.Contains(servicio.Errores, mensajeEsperado);
        }

        //CalcularIMC: valores válidos
        [DataTestMethod]
        [DataRow(70.0, 1.75)]
        [DataRow(80.0, 1.80)]
        public void CalcularIMC_ValoresValidos(double peso, double estatura)
        {
            usuario.Peso = peso;
            usuario.Estatura = estatura;

            double resultado = servicio.CalcularIMC(usuario);
            double esperado = peso / (estatura * estatura);

            Assert.AreEqual(esperado, resultado);
        }

        //CalcularIMC: peso o estatura igual a cero
        [DataTestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        [DataRow(0.0, 1.75)]
        [DataRow(70.0, 0.0)]
        [DataRow(0.0, 0.0)]
        public void CalcularIMC_PesoOEstaturaCero(double peso, double estatura)
        {
            usuario.Peso = peso;
            usuario.Estatura = estatura;

            servicio.CalcularIMC(usuario);
        }

        // CalcularIMC: usuario no válido
        [DataTestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        [DataRow(15, 50.0, 1.70)] // edad inválida
        [DataRow(25, 25.0, 1.70)] // peso inválido (<30)
        [DataRow(25, 50.0, 1.20)] // estatura inválida
        public void CalcularIMC_UsuarioNoValido(int edad, double peso, double estatura)
        {
            usuario.Edad = edad;
            usuario.Peso = peso;
            usuario.Estatura = estatura;

            servicio.CalcularIMC(usuario);
        }
    }
}