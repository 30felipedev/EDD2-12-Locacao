using System;
using System.Collections.Generic;
using System.Linq;

namespace projLocacao
{
    internal class Equipamento
    {
        public string Patrimonio { get; }
        public TipoEquipamento Tipo { get; }
        public bool Avariado { get; internal set; }
        public bool Locado { get; internal set; }

        public Equipamento(string patrimonio, TipoEquipamento tipo, bool avariado)
        {
            Patrimonio = patrimonio;
            Tipo = tipo;
            Avariado = avariado;
        }

        public override string ToString()
        {
            string estado = Avariado ? "Avariado" : Locado ? "Locado" : "Disponível";
            return Tipo.Nome + " | Patrimônio " + Patrimonio + " | " + estado;
        }
    }

}
