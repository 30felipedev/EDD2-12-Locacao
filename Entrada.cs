using System;
using System.Collections.Generic;
using System.Linq;
using static projLocacao.Entrada;

namespace projLocacao
{
    internal class Entrada
    {
        public static string ler(string campo)
        {
            Console.Write(campo + ": ");
            string valor = Console.ReadLine();
            if (valor == null) throw new System.IO.EndOfStreamException();
            if (string.IsNullOrWhiteSpace(valor)) throw new ArgumentException("Campo obrigatório.");
            return valor.Trim();
        }
        public static int numero(string campo)
        {
            int n;
            if (!int.TryParse(ler(campo), out n) || n <= 0) throw new ArgumentException("Informe um número inteiro positivo.");
            return n;
        }
        public static void resultado(bool ok) { Console.WriteLine(ok ? "Operação realizada." : "Operação não permitida."); }
    }
}

