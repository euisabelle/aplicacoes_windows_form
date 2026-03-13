namespace Q2_CONVERSOR_DOLAR_REAL
{
    partial class ConversorDolarXReal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtCotacao = new TextBox();
            label2 = new Label();
            txtDolares = new TextBox();
            btnConverter = new Button();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 39);
            label1.Name = "label1";
            label1.Size = new Size(128, 15);
            label1.TabIndex = 0;
            label1.Text = "Cotação do dólar (R$): ";
            // 
            // txtCotacao
            // 
            txtCotacao.Location = new Point(197, 36);
            txtCotacao.Name = "txtCotacao";
            txtCotacao.Size = new Size(100, 23);
            txtCotacao.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 82);
            label2.Name = "label2";
            label2.Size = new Size(164, 15);
            label2.TabIndex = 2;
            label2.Text = "Quantidade em dólares (US$):";
            // 
            // txtDolares
            // 
            txtDolares.Location = new Point(197, 74);
            txtDolares.Name = "txtDolares";
            txtDolares.Size = new Size(100, 23);
            txtDolares.TabIndex = 3;
            // 
            // btnConverter
            // 
            btnConverter.Location = new Point(25, 125);
            btnConverter.Name = "btnConverter";
            btnConverter.Size = new Size(272, 23);
            btnConverter.TabIndex = 4;
            btnConverter.Text = "Converter";
            btnConverter.UseVisualStyleBackColor = true;
            btnConverter.Click += btnConverter_Click;
            // 
            // lblResultado
            // 
            lblResultado.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(25, 171);
            lblResultado.Name = "lblResultado";
            lblResultado.RightToLeft = RightToLeft.Yes;
            lblResultado.Size = new Size(22, 25);
            lblResultado.TabIndex = 5;
            lblResultado.Text = "  ";
            lblResultado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ConversorDolarXReal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(327, 219);
            Controls.Add(lblResultado);
            Controls.Add(btnConverter);
            Controls.Add(txtDolares);
            Controls.Add(label2);
            Controls.Add(txtCotacao);
            Controls.Add(label1);
            Name = "ConversorDolarXReal";
            Text = "Conversor Dólar → Real";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCotacao;
        private Label label2;
        private TextBox txtDolares;
        private Button btnConverter;
        private Label lblResultado;
    }
}
