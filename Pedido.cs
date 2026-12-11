using System;
using System.Collections.Generic;
using System.Linq;

namespace projLocacao
{
    internal class Pedido
    {
        public TipoEquipamento Tipo { get; }
        public int Quantidade { get; }

        public Pedido(TipoEquipamento tipo, int quantidade)
        {
            Tipo = tipo;
            Quantidade = quantidade;
        }

        public override string ToString()
        {
            return $"{Quantidade} x {Tipo.Nome} | {Tipo.Diaria:C} por unidade/dia";
        }
    }

}
