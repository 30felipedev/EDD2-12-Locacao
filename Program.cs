using System;
using System.Collections.Generic;
using System.Linq;
using static projLocacao.Entrada;
using System.Globalization;

namespace projLocacao
{
    internal class Program
    {
        static Locadora loja = new Locadora();

        static bool confirmar(string pergunta)
        {
            while (true)
            {
                string opcao = ler(pergunta + " (S/N)").ToUpper();
                if (opcao == "S") return true;
                if (opcao == "N") return false;
                Console.WriteLine("Responda S ou N.");
            }
        }

        static DateTime data(string campo)
        {
            DateTime valor;
            if (!DateTime.TryParseExact(ler(campo + " (dd/mm/aaaa)"), "dd/MM/yyyy", CultureInfo.CurrentCulture, DateTimeStyles.None, out valor))
                throw new ArgumentException("Data inválida.");
            return valor;
        }

        static TipoEquipamento escolherTipo()
        {
            if (loja.Tipos.Count == 0) throw new ArgumentException("Cadastre um tipo primeiro.");
            foreach (TipoEquipamento tipo in loja.Tipos) Console.WriteLine(tipo);
            int id = numero("Código do tipo");
            return loja.Tipos.Find(t => t.Id == id) ?? throw new ArgumentException("Tipo inexistente.");
        }

        static Contrato escolherContrato()
        {
            int n = numero("Número do contrato");
            return loja.Contratos.Find(c => c.Numero == n) ?? throw new ArgumentException("Contrato inexistente.");
        }

        static void registrar()
        {
            string nome = ler("Cliente");
            DateTime inicio = data("Saída");
            DateTime fim = data("Retorno");
            if (fim < inicio) throw new ArgumentException("Retorno anterior à saída.");
            List<Pedido> pedidos = new List<Pedido>();
            do
            {
                TipoEquipamento tipo = escolherTipo();
                int quantidade = numero("Quantidade");
                Pedido anterior = pedidos.Find(p => p.Tipo == tipo);
                if (anterior != null)
                {
                    quantidade = checked(quantidade + anterior.Quantidade);
                    pedidos.Remove(anterior);
                }
                pedidos.Add(new Pedido(tipo, quantidade));
            } while (confirmar("Incluir outro tipo?"));
            Console.WriteLine(loja.registrar(nome, inicio, fim, pedidos));
        }

        static void listar(bool somenteLiberados)
        {
            int quantidade = 0;
            foreach (Contrato c in loja.Contratos)
            {
                if (somenteLiberados && !c.Liberado) continue;
                Console.WriteLine(c);
                foreach (Pedido p in c.Pedidos) Console.WriteLine("  " + p);
                foreach (Equipamento item in c.Itens) Console.WriteLine("  " + item);
                quantidade++;
            }
            if (quantidade == 0) Console.WriteLine("Nenhum contrato encontrado.");
        }

        static void devolver()
        {
            Contrato c = escolherContrato();
            if (!c.Liberado) throw new ArgumentException("Contrato ainda não liberado.");
            while (c.Itens.Count > 0)
            {
                Console.WriteLine(c.Itens.Peek());
                decimal? total = loja.devolver(c, confirmar("Apresenta avaria?"));
                if (total.HasValue)
                    Console.WriteLine($"Contrato {c.Numero} encerrado | Diárias: {c.Dias} | Total devido: {total.Value:C}");
            }
        }

        static void Main()
        {
            CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
            while (true)
            {
                Console.WriteLine("\nLOCAÇÃO DE EQUIPAMENTOS");
                Console.WriteLine("1 Cadastrar tipo de equipamento");
                Console.WriteLine("2 Consultar tipo e patrimônios");
                Console.WriteLine("3 Cadastrar equipamento");
                Console.WriteLine("4 Registrar contrato");
                Console.WriteLine("5 Consultar contratos");
                Console.WriteLine("6 Liberar contrato");
                Console.WriteLine("7 Consultar contratos liberados");
                Console.WriteLine("8 Devolver equipamentos");
                Console.WriteLine("0 Sair");
                try
                {
                    switch (ler("Opção"))
                    {
                        case "0": return;
                        case "1":
                            string nome = ler("Tipo");
                            decimal diaria;
                            if (!decimal.TryParse(ler("Diária em reais").Replace('.', ','), NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out diaria) || decimal.Round(diaria, 2) != diaria)
                                throw new ArgumentException("Diária inválida.");
                            loja.cadastrarTipo(nome, diaria);
                            Console.WriteLine(loja.Tipos.Last());
                            break;
                        case "2":
                            TipoEquipamento tipo = escolherTipo();
                            Console.WriteLine(tipo);
                            foreach (Equipamento item in tipo.Itens) Console.WriteLine(item);
                            break;
                        case "3":
                            loja.cadastrarItem(escolherTipo(), ler("Patrimônio"), confirmar("Avariado?"));
                            Console.WriteLine("Equipamento cadastrado.");
                            break;
                        case "4": registrar(); break;
                        case "5": listar(false); break;
                        case "6":
                            Contrato contrato = escolherContrato();
                            contrato.liberar();
                            Console.WriteLine(contrato);
                            foreach (Equipamento item in contrato.Itens) Console.WriteLine(item);
                            break;
                        case "7": listar(true); break;
                        case "8": devolver(); break;
                        default: Console.WriteLine("Opção inválida."); break;
                    }
                }
                catch (System.IO.EndOfStreamException) { return; }
                catch (ArgumentException e) { Console.WriteLine(e.Message); }
                catch (OverflowException) { Console.WriteLine("Valor fora do limite."); }
            }
        }
    }
}
