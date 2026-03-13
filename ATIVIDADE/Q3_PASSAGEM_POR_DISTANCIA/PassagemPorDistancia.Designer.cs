namespace Q3_PASSAGEM_POR_DISTANCIA
{
    partial class PassagemPorDistancia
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
            txtDistancia = new TextBox();
            lblResultado = new Label();
            btnCalcular = new Button();
            labelObs = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 51);
            label1.Name = "label1";
            label1.Size = new Size(86, 15);
            label1.TabIndex = 0;
            label1.Text = "Distância (km):";
            // 
            // txtDistancia
            // 
            txtDistancia.Location = new Point(160, 48);
            txtDistancia.Name = "txtDistancia";
            txtDistancia.Size = new Size(100, 23);
            txtDistancia.TabIndex = 1;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(144, 139);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(22, 25);
            lblResultado.TabIndex = 2;
            lblResultado.Text = "  ";
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(68, 97);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(192, 23);
            btnCalcular.TabIndex = 3;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // labelObs
            // 
            labelObs.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelObs.AutoSize = true;
            labelObs.ForeColor = Color.Gray;
            labelObs.ImageAlign = ContentAlignment.TopRight;
            labelObs.Location = new Point(24, 9);
            labelObs.Name = "labelObs";
            labelObs.Size = new Size(295, 15);
            labelObs.TabIndex = 4;
            labelObs.Text = "* até 200km, R$0,50/Km * acima de 200km, R$0,45/Km &";
            labelObs.TextAlign = ContentAlignment.TopRight;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(346, 184);
            Controls.Add(labelObs);
            Controls.Add(btnCalcular);
            Controls.Add(lblResultado);
            Controls.Add(txtDistancia);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Preço da Passagem por Distância";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtDistancia;
        private Label lblResultado;
        private Button btnCalcular;
        private Label labelObs;
    }
}
