namespace Q4_TABUADA_TRADICIONAL
{
    partial class Tabuada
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
            txtNumero = new TextBox();
            btnGerar = new Button();
            lstTabuada = new ListBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(72, 28);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(135, 23);
            txtNumero.TabIndex = 5;
            // 
            // btnGerar
            // 
            btnGerar.Location = new Point(230, 28);
            btnGerar.Name = "btnGerar";
            btnGerar.Size = new Size(75, 23);
            btnGerar.TabIndex = 4;
            btnGerar.Text = "Gerar";
            btnGerar.UseVisualStyleBackColor = true;
            btnGerar.Click += btnGerar_Click;
            // 
            // lstTabuada
            // 
            lstTabuada.FormattingEnabled = true;
            lstTabuada.ItemHeight = 15;
            lstTabuada.Location = new Point(12, 75);
            lstTabuada.Name = "lstTabuada";
            lstTabuada.Size = new Size(293, 244);
            lstTabuada.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 32);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 6;
            label1.Text = "Número:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(322, 349);
            Controls.Add(label1);
            Controls.Add(txtNumero);
            Controls.Add(btnGerar);
            Controls.Add(lstTabuada);
            Name = "Form1";
            Text = " Tabuada Tradicional";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumero;
        private Button btnGerar;
        private ListBox lstTabuada;
        private Label label1;
    }
}
