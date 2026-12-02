using ProjetoVenda.model;
using ProjetoVenda.repository;
using System;
using System.Collections.Generic;
using System.Text;


namespace ProjetoVenda.controller
{
    internal class VendaControle
    {

        FuncionarioControle FuncionarioControle;
        VendaRepositorio VendaRepositorio;
        public VendaControle()
        {
            FuncionarioControle = new FuncionarioControle();
            VendaRepositorio = new VendaRepositorio();
        }

        public bool cadastrarVenda(List<Item> itens)
        {
            Funcionario? funcionarioLogado = FuncionarioControle.usuarioAutenticado();
            if (funcionarioLogado == null)
            {
                throw new Exception("Funcionario não autenticado");

            }
            int idFuncionario = funcionarioLogado.id_funcionario;
            Venda venda = new Venda
            {
                id_funcionario = idFuncionario,
                date = DateTime.Now,
                itens = itens,
                nome_funcionario = funcionarioLogado.nome
            };
            VendaRepositorio.CadastrarVenda(venda);
            return true;
        }
        public List<Venda> listarVendas( int mes, int ano)
        {
            if (mes < 1 || mes > 12)
            {
                throw new Exception("Mês inválido. O mês deve estar entre 1 e 12.");
            }
            return VendaRepositorio.ListarVendasMes(mes, ano);
        }
        public List<Venda> listarVendaMes(int mes, int ano)
        {
            if (mes > 12 || mes < 1)
            {
                throw new Exception("Mês invalido!");
            }
            return VendaRepositorio.ListarVendasMes(mes, ano);
        }
    }

}
