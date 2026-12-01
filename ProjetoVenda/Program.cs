using ProjetoVenda.controle;
using ProjetoVenda.controle;
using ProjetoVenda.controller;
using ProjetoVenda.model;
using ProjetoVenda.view;
using QuestPDF.Infrastructure;

namespace ProjetoVenda
{
    internal static class Program
    {
        
        [STAThread]
        static void Main()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.EnableDetailedLayoutErrors = true;
            ApplicationConfiguration.Initialize();

            //Application.Run(new frmCadastroFuncionario());
            //Relatorio relatorio = new Relatorio();
            ////List<Item> itens = new List<Item>();
            ////itens.Add(
            ////    new Item
            ////    {
            ////        nomeProduto = "Pera",
            ////        preco = 350,
            ////        quantidade = 4,
            ////    }
            ////);
            ////var documento = relatorio.gerarNota(itens);
            ////relatorio.salvarPdf(documento);
            //VendaControle vendaControle = new VendaControle();
            //List<Venda> lista = vendaControle.listarVendas(10, 2026);
            //var documento = relatorio.gerarRelatorioMensal(lista);
            //relatorio.salvarPdf(documento);

            while (true)
            {
                using (frmLogin login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                }
                using (frmPrincipal principal = new frmPrincipal())
                {
                    Application.Run(principal);
                    if (principal.DialogResult != DialogResult.Retry)
                    {
                        break;
                    }
                }

            }



        }
    }
}