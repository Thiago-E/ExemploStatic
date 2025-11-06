using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExemploClasseStatic
{
    public static class Calculadora
    {
        public static void Somar(double a, double b)
        {
            double resultado = a + b;
        }
        public static void Subtrair(double a, double b)
        {
            double resultado = a - b;
        }
        public static void Multiplicar(double a, double b)
        {
            double resultado = a * b;
        }
    }
}