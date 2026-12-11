using System;
using System.Collections.Generic;
using System.Linq;

namespace projLocacao
{
    internal class Locadora
    {
        private int proximo = 1;
        public List<TipoEquipamento> Tipos { get; } = new List<TipoEquipamento>();
        public List<Contrato> Contratos { get; } = new List<Contrato>();

        public void cadastrarTipo(string nome, decimal diaria)
        {
            if (diaria <= 0 || Tipos.Any(t => t.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("Diária inválida ou tipo já cadastrado.");
            Tipos.Add(new TipoEquipamento(Tipos.Count + 1, nome, diaria));
        }

        public void cadastrarItem(TipoEquipamento tipo, string patrimonio, bool avariado)
        {
            foreach (TipoEquipamento t in Tipos)
                if (t.Itens.Any(i => i.Patrimonio.Equals(patrimonio, StringComparison.OrdinalIgnoreCase)))
                    throw new ArgumentException("Patrimônio já cadastrado.");
            tipo.adicionar(patrimonio, avariado);
        }

        public Contrato registrar(string cliente, DateTime saida, DateTime retorno, List<Pedido> pedidos)
        {
            if (retorno.Date < saida.Date || pedidos.Count == 0)
                throw new ArgumentException("Confira as datas e os itens.");
            foreach (Pedido p in pedidos)
            {
                if (p.Quantidade < 1 || !Tipos.Contains(p.Tipo) || pedidos.Count(x => x.Tipo == p.Tipo) > 1)
                    throw new ArgumentException("Quantidade inválida ou tipo repetido.");
            }
            Contrato contrato = new Contrato(proximo, cliente, saida, retorno, pedidos);
            if (contrato.Total <= 0) throw new ArgumentException("Valor inválido.");
            Contratos.Add(contrato);
            proximo++;
            return contrato;
        }

        public decimal? devolver(Contrato contrato, bool avariado)
        {
            if (!Contratos.Contains(contrato) || !contrato.Liberado || contrato.Itens.Count == 0)
                throw new ArgumentException("Contrato sem itens liberados.");
            Equipamento item = contrato.Itens.Pop();
            item.Tipo.receber(item, avariado);
            if (contrato.Itens.Count > 0) return null;
            Contratos.Remove(contrato);
            return contrato.Total;
        }
    }
}
