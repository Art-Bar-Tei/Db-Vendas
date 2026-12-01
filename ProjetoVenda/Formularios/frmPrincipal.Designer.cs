namespace ProjetoVenda.view
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            lblUsername = new Label();
            btnCadFuncionario = new Button();
            btnCadProduto = new Button();
            panel2 = new Panel();
            btnRelatorio = new Button();
            btnCadVendas = new Button();
            btnPerfil = new Button();
            btnSair = new Button();
            panel1 = new Panel();
            lblTitulo = new Label();
            painelPrincipal = new Panel();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(0, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(97, 15);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "nome do usuario";
            lblUsername.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCadFuncionario
            // 
            btnCadFuncionario.Image = Properties.Resources.carteira_de_identidade;
            btnCadFuncionario.ImageAlign = ContentAlignment.BottomRight;
            btnCadFuncionario.Location = new Point(12, 80);
            btnCadFuncionario.Name = "btnCadFuncionario";
            btnCadFuncionario.Size = new Size(133, 85);
            btnCadFuncionario.TabIndex = 1;
            btnCadFuncionario.Text = "Cadastrar Funcionario";
            btnCadFuncionario.UseVisualStyleBackColor = true;
            btnCadFuncionario.Click += btnCadFuncionario_Click;
            // 
            // btnCadProduto
            // 
            btnCadProduto.Image = Properties.Resources.produtos_quimicos__1_;
            btnCadProduto.ImageAlign = ContentAlignment.BottomRight;
            btnCadProduto.Location = new Point(12, 184);
            btnCadProduto.Name = "btnCadProduto";
            btnCadProduto.Size = new Size(133, 85);
            btnCadProduto.TabIndex = 2;
            btnCadProduto.Text = "Cadastrar Produto";
            btnCadProduto.UseVisualStyleBackColor = true;
            btnCadProduto.Click += btnCadProduto_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnRelatorio);
            panel2.Controls.Add(btnCadVendas);
            panel2.Controls.Add(btnPerfil);
            panel2.Controls.Add(btnSair);
            panel2.Controls.Add(btnCadProduto);
            panel2.Controls.Add(lblUsername);
            panel2.Controls.Add(btnCadFuncionario);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(192, 783);
            panel2.TabIndex = 4;
            // 
            // btnRelatorio
            // 
            btnRelatorio.Image = (Image)resources.GetObject("btnRelatorio.Image");
            btnRelatorio.ImageAlign = ContentAlignment.BottomRight;
            btnRelatorio.Location = new Point(12, 427);
            btnRelatorio.Name = "btnRelatorio";
            btnRelatorio.Size = new Size(133, 85);
            btnRelatorio.TabIndex = 6;
            btnRelatorio.Text = "Baixar Relatório";
            btnRelatorio.UseVisualStyleBackColor = true;
            btnRelatorio.Click += btnRelatorio_Click;
            // 
            // btnCadVendas
            // 
            btnCadVendas.Image = Properties.Resources.adicionar_ao_carrinho__1_;
            btnCadVendas.ImageAlign = ContentAlignment.BottomRight;
            btnCadVendas.Location = new Point(12, 306);
            btnCadVendas.Name = "btnCadVendas";
            btnCadVendas.Size = new Size(133, 85);
            btnCadVendas.TabIndex = 5;
            btnCadVendas.Text = "Cadastrar Venda";
            btnCadVendas.UseVisualStyleBackColor = true;
            btnCadVendas.Click += btnCadVendas_Click;
            // 
            // btnPerfil
            // 
            btnPerfil.Location = new Point(25, 578);
            btnPerfil.Name = "btnPerfil";
            btnPerfil.Size = new Size(104, 44);
            btnPerfil.TabIndex = 4;
            btnPerfil.Text = "Acessar perfil";
            btnPerfil.UseVisualStyleBackColor = true;
            btnPerfil.Click += btnPerfil_Click;
            // 
            // btnSair
            // 
            btnSair.Cursor = Cursors.No;
            btnSair.Image = Properties.Resources.digitar;
            btnSair.ImageAlign = ContentAlignment.BottomRight;
            btnSair.Location = new Point(25, 655);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(104, 44);
            btnSair.TabIndex = 3;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblTitulo);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(192, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1054, 80);
            panel1.TabIndex = 5;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 25F);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(1054, 80);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "SEJA BEM VINDO(A)";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // painelPrincipal
            // 
            painelPrincipal.Dock = DockStyle.Fill;
            painelPrincipal.Location = new Point(192, 80);
            painelPrincipal.Name = "painelPrincipal";
            painelPrincipal.Size = new Size(1054, 703);
            painelPrincipal.TabIndex = 6;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(1246, 783);
            Controls.Add(painelPrincipal);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tela Inicial";
            Load += frmPrincipal_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblUsername;
        private Button btnCadFuncionario;
        private Button btnCadProduto;
        private Panel panel2;
        private Panel panel1;
        private Panel painelPrincipal;
        private Button btnSair;
        private Button btnPerfil;
        private Button btnCadVendas;
        private Label lblTitulo;
        private Button btnRelatorio;
    }
}