namespace ProjetoVenda.formulario
{
    partial class frmRelatorio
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
            btnGerarRelatorio = new Button();
            lblMes = new TextBox();
            lblAno = new TextBox();
            SuspendLayout();
            // 
            // btnGerarRelatorio
            // 
            btnGerarRelatorio.Location = new Point(203, 165);
            btnGerarRelatorio.Name = "btnGerarRelatorio";
            btnGerarRelatorio.Size = new Size(124, 46);
            btnGerarRelatorio.TabIndex = 0;
            btnGerarRelatorio.Text = "Gerar Relatório";
            btnGerarRelatorio.UseVisualStyleBackColor = true;
            btnGerarRelatorio.Click += btnGerarRelatorio_Click;
            // 
            // lblMes
            // 
            lblMes.Location = new Point(119, 84);
            lblMes.Name = "lblMes";
            lblMes.Size = new Size(100, 23);
            lblMes.TabIndex = 1;
            // 
            // lblAno
            // 
            lblAno.Location = new Point(322, 84);
            lblAno.Name = "lblAno";
            lblAno.Size = new Size(100, 23);
            lblAno.TabIndex = 2;
            // 
            // frmRelatorio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(587, 414);
            Controls.Add(lblAno);
            Controls.Add(lblMes);
            Controls.Add(btnGerarRelatorio);
            Name = "frmRelatorio";
            Text = "Relatório Mensal";
            Load += frmRelatorio_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGerarRelatorio;
        private TextBox lblMes;
        private TextBox lblAno;
    }
}