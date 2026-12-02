using ProjetoVenda.controle;
using ProjetoVenda.controller;
using ProjetoVenda.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoVenda.formulario
{
    public partial class frmRelatorio : Form
    {
        private VendaControle vendaControle;
        private Relatorio relatorio;

        public frmRelatorio()
        {
            InitializeComponent();
            vendaControle = new VendaControle();
            relatorio = new Relatorio();
        }

        private void btnGerarRelatorio_Click(object sender, EventArgs e)
        {
            int mes = Convert.ToInt32(this.lblMes.Text);
            int ano = Convert.ToInt32(this.lblAno.Text);
            try
            {
                List<Venda> lista = vendaControle.listarVendaMes(mes, ano);
                var documento = relatorio.gerarRelatorioMensal(lista);
                relatorio.salvarPdf(documento);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data invalida");
            }
        }

        private void frmRelatorio_Load(object sender, EventArgs e)
        {
            DateTime hoje = DateTime.Now;
            this.lblAno.Text = $"{hoje.Year}";
            this.lblMes.Text = $"{hoje.Month}";
        }
    }
}
