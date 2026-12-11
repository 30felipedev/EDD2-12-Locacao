using System;
using System.Collections.Generic;
using System.Linq;

namespace projLocacao
{
    internal class Contrato
    {
        public int Numero { get; }
        public string Cliente { get; }
        public DateTime Saida { get; }
        public DateTime Retorno { get; }
        public List<Pedido> Pedidos { get; }
        public Stack<Equipamento> Itens { get; } = new Stack<Equipamento>();
        public bool Liberado { get; private set; }
        public int Dias => Math.Max(1, (Retorno - Saida).Days);
        public decimal Total => Dias * Pedidos.Sum(p => p.Quantidade * p.Tipo.Diaria);

        public Contrato(int numero, string cliente, DateTime saida, DateTime retorno, List<Pedido> pedidos)
        {
            Numero = numero;
            Cliente = cliente;
            Saida = saida.Date;
            Retorno = retorno.Date;
            Pedidos = new List<Pedido>(pedidos);
        }

        public void liberar()
        {
            if (Liberado) throw new ArgumentException("Contrato já liberado.");
            foreach (Pedido pedido in Pedidos)
                if (pedido.Tipo.Disponiveis < pedido.Quantidade)
                    throw new ArgumentException("Estoque insuficiente para " + pedido.Tipo.Nome);

            Stack<Equipamento> saida = new Stack<Equipamento>();
            foreach (Pedido pedido in Pedidos)
            {
                for (int i = 0; i < pedido.Quantidade; i++)
                    saida.Push(pedido.Tipo.retirar());
            }
            while (saida.Count > 0)
                Itens.Push(saida.Pop());
            Liberado = true;
        }

        public override string ToString()
        {
            return $"Contrato {Numero} | {Cliente} | {Saida:dd/MM/yyyy} a {Retorno:dd/MM/yyyy} | {(Liberado ? "Liberado" : "Agendado")}";
        }
    }

}
