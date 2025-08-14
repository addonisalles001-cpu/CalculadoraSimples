namespace CalculadoraSimples
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.txbN1 = new System.Windows.Forms.Label();
            this.txbN2 = new System.Windows.Forms.Label();
            this.txb1 = new System.Windows.Forms.TextBox();
            this.txb2 = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.cmbOperacao = new System.Windows.Forms.ComboBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.lblOperacao = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txbN1
            // 
            this.txbN1.AutoSize = true;
            this.txbN1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txbN1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbN1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txbN1.Location = new System.Drawing.Point(239, 51);
            this.txbN1.Name = "txbN1";
            this.txbN1.Size = new System.Drawing.Size(78, 18);
            this.txbN1.TabIndex = 0;
            this.txbN1.Text = "Número 1:";
            // 
            // txbN2
            // 
            this.txbN2.AutoSize = true;
            this.txbN2.BackColor = System.Drawing.SystemColors.Control;
            this.txbN2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbN2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txbN2.Location = new System.Drawing.Point(239, 87);
            this.txbN2.Name = "txbN2";
            this.txbN2.Size = new System.Drawing.Size(78, 18);
            this.txbN2.TabIndex = 1;
            this.txbN2.Text = "Número 2:";
            // 
            // txb1
            // 
            this.txb1.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txb1.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txb1.Location = new System.Drawing.Point(345, 49);
            this.txb1.Name = "txb1";
            this.txb1.Size = new System.Drawing.Size(135, 20);
            this.txb1.TabIndex = 2;
            // 
            // txb2
            // 
            this.txb2.BackColor = System.Drawing.SystemColors.Window;
            this.txb2.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txb2.Location = new System.Drawing.Point(345, 87);
            this.txb2.Name = "txb2";
            this.txb2.Size = new System.Drawing.Size(135, 20);
            this.txb2.TabIndex = 3;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.Location = new System.Drawing.Point(235, 201);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(245, 37);
            this.btnCalcular.TabIndex = 4;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // cmbOperacao
            // 
            this.cmbOperacao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOperacao.FormattingEnabled = true;
            this.cmbOperacao.Items.AddRange(new object[] {
            "Adição",
            "Subtração",
            "Multiplicação",
            "Divisão"});
            this.cmbOperacao.Location = new System.Drawing.Point(345, 142);
            this.cmbOperacao.Name = "cmbOperacao";
            this.cmbOperacao.Size = new System.Drawing.Size(135, 21);
            this.cmbOperacao.TabIndex = 5;
            // 
            // lblOperacao
            // 
            this.lblOperacao.AutoSize = true;
            this.lblOperacao.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblOperacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOperacao.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblOperacao.Location = new System.Drawing.Point(239, 142);
            this.lblOperacao.Name = "lblOperacao";
            this.lblOperacao.Size = new System.Drawing.Size(74, 18);
            this.lblOperacao.TabIndex = 8;
            this.lblOperacao.Text = "Operação";
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.Location = new System.Drawing.Point(235, 282);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(79, 18);
            this.lblResultado.TabIndex = 9;
            this.lblResultado.Text = "Resultado:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1625, 819);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.lblOperacao);
            this.Controls.Add(this.cmbOperacao);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.txb2);
            this.Controls.Add(this.txb1);
            this.Controls.Add(this.txbN2);
            this.Controls.Add(this.txbN1);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calculadora";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txbN1;
        private System.Windows.Forms.Label txbN2;
        private System.Windows.Forms.TextBox txb1;
        private System.Windows.Forms.TextBox txb2;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.ComboBox cmbOperacao;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label lblOperacao;
        private System.Windows.Forms.Label lblResultado;
    }
}

