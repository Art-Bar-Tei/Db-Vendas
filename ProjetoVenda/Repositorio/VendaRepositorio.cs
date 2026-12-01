using db_vendas.database;
using MySqlConnector;

using ProjetoVenda.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProjetoVenda.repository
{
    internal class VendaRepositorio
    {
        public bool CadastrarVenda(Venda venda)
        {
            using MySqlConnection conector = BancoDeDados.PegarConexao();
            using MySqlTransaction transisao = conector.BeginTransaction();
            try
            {
                foreach (var item in venda.itens.OrderBy(item => item.id_produto))
                {
                    string sqlBloqueio = "SELECT * FROM produto WHERE id_produto = @id_produto FOR UPDATE";
                    using var cmdBloqueio = new MySqlCommand(sqlBloqueio, conector, transisao);
                    cmdBloqueio.Parameters.AddWithValue("@id_produto", item.id_produto);
                    using var leitor = cmdBloqueio.ExecuteReader();
                    if (!leitor.Read())
                    {
                        throw new Exception("Erro no registro!!!");
                    }
                    int quantidadeDisponivel = leitor.GetInt32("quantidade");
                    if (quantidadeDisponivel < item.quantidade)
                    {
                        throw new Exception($"Quantidade insuficiente para o produto {item.nome}");
                    }
                }

                string sqlVenda = @"INSERT INTO venda (id_funcionario) 
                               VALUES (@id_funcionario)";
                using var cmdVenda = new MySqlCommand(sqlVenda, conector, transisao);
                cmdVenda.Parameters.AddWithValue("@id_funcionario", venda.id_funcionario);
                cmdVenda.ExecuteNonQuery();
                venda.id_venda = (int)cmdVenda.LastInsertedId;


                foreach (Item item in venda.itens)
                {
                    string sqlItem = @"INSERT INTO item (id_venda, id_produto, quantidade, preco)
                                   VALUES (@id_venda, @id_produto, @quantidade, @preco)";
                    using MySqlCommand cmdItem = new MySqlCommand(sqlItem, conector, transisao);
                    cmdItem.Parameters.AddWithValue("@id_venda", venda.id_venda);
                    cmdItem.Parameters.AddWithValue("@id_produto", item.id_produto);
                    cmdItem.Parameters.AddWithValue("@quantidade", item.quantidade);
                    cmdItem.Parameters.AddWithValue("@preco", item.preco);
                    int linhasAlteradas = cmdItem.ExecuteNonQuery();
                    if (linhasAlteradas != 1)
                    {
                        throw new Exception($"Erro ao cadastrar o pro {item.nome}");
                    }
                    string sqlUpdateQuantidade = @"UPDATE produto SET quantidade = quantidade - @quantidade 
                                               WHERE id_produto = @id_produto";
                    using MySqlCommand cmdUpdateQuantidade = new MySqlCommand(sqlUpdateQuantidade, conector, transisao);
                    cmdUpdateQuantidade.Parameters.AddWithValue("@quantidade", item.quantidade);
                    cmdUpdateQuantidade.Parameters.AddWithValue("@id_produto", item.id_produto);
                    int linhasAtualizadas = cmdUpdateQuantidade.ExecuteNonQuery();
                    if (linhasAtualizadas != 1)
                    {
                        throw new Exception($"Erro ao atualizar a quantidade do produto {item.nome}");
                    }
                }
                transisao.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transisao.Rollback();
                throw ex;
                return false;
            }

        }




        public List<Venda> ListarVendasMes(int mes, int ano)
        {
            DateTime dataInicio = new DateTime(ano, mes, 1);
            DateTime dataFim = dataInicio.AddMonths(1);
            string sql = @"SELECT
    v.*,
    f.nome AS nome_funcionario,
    i.*,
    p.nome AS nome_produto, p.marca AS marca_produto
FROM
    venda v
JOIN funcionario f ON
    f.id_funcionario = v.id_funcionario
JOIN item i ON
    i.id_venda = v.id_venda
    JOIN produto p ON p.id_produto = i.id_produto
    WHERE v.data >= @dataInicio AND v.data < @dataFim
    ORDER BY v.data, v.id_venda, p.id_produto;";
            using MySqlConnection conector = BancoDeDados.PegarConexao();
            using MySqlCommand cmd = new MySqlCommand(sql, conector);
            cmd.Parameters.AddWithValue("@dataInicio", dataInicio);
            cmd.Parameters.AddWithValue("@dataFim", dataFim);

            MySqlDataReader cursor = cmd.ExecuteReader();
            List<Venda> ListaDeVendas = new List<Venda>();
            while (cursor.Read())
            {
                int idVenda = cursor.GetInt32("id_venda");
                Venda? venda = ListaDeVendas.Find(v => v.id_venda == idVenda);
                if (venda == null)
                {
                    venda = new Venda
                    {
                        id_venda = cursor.GetInt32("id_venda"),
                        id_funcionario = cursor.GetInt32("id_funcionario"),
                        date = cursor.GetDateTime("data"),
                        nome_funcionario = cursor.GetString("nome_funcionario")
                    };
                    ListaDeVendas.Add(venda);
                }
                if (!cursor.IsDBNull("id_item"))
                {
                    Item item = new Item
                    {
                        id_item = cursor.GetInt32("id_item"),
                        id_venda = idVenda,
                        id_produto = cursor.GetInt32("id_produto"),
                        quantidade = cursor.GetInt32("quantidade"),
                        preco = cursor.GetInt32("preco"),
                        nome = cursor.GetString("nome_produto"),
                        marca = cursor.GetString("marca_produto")
                    };
                    venda.itens.Add(item);
                }
            }
            return ListaDeVendas;
        }
    }
}

