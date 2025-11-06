using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExemploClasseStatic
{
    public class Filiais
    {
        //Propriedades
        public int NumeroFilial;
        public int EstoqueFilial;
        public static int EstoqueGeral;
        
        //Metodos
        public Filiais (int E)
        {
            EstoqueFilial = E;
            EstoqueGeral += EstoqueFilial;
        }
        public void MostrarEstoque()
        {
            //EstoqueGeral += EstoqueFilial;
            Console.WriteLine($"Numero da filial: {NumeroFilial}");
            Console.WriteLine($"Estoque da filial: {EstoqueFilial}");
            Console.WriteLine($"Estoque geral: {EstoqueGeral}");
        }
    }
}