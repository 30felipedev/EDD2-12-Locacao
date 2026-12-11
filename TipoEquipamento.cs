using System;
using System.Collections.Generic;
using System.Linq;

namespace projLocacao
{
    internal class TipoEquipamento
    {
        public int Id { get; }
        public string Nome { get; }
        public decimal Diaria { get; }
        public List<Equipamento> Itens { get; } = new List<Equipamento>();
        private Queue<Equipamento> disponiveis = new Queue<Equipamento>();
        public int Disponiveis => disponiveis.Count;

        public TipoEquipamento(int id, string nome, decimal diaria)
        {
            Id = id;
            Nome = nome;
            Diaria = diaria;
        }

        public void adicionar(string patrimonio, bool avariado)
        {
            Equipamento item = new Equipamento(patrimonio, this, avariado);
            Itens.Add(item);
            if (!avariado) disponiveis.Enqueue(item);
        }

        public Equipamento retirar()
        {
            Equipamento item = disponiveis.Dequeue();
            item.Locado = true;
            return item;
        }

        public void receber(Equipamento item, bool avariado)
        {
            if (item.Tipo != this || !item.Locado) throw new ArgumentException("Devolução inválida.");
            item.Locado = false;
            item.Avariado = avariado;
            if (!avariado) disponiveis.Enqueue(item);
        }

        public override string ToString()
        {
            return $"{Id} - {Nome} | Diária {Diaria:C} | Disponíveis {Disponiveis}/{Itens.Count}";
        }
    }

}
