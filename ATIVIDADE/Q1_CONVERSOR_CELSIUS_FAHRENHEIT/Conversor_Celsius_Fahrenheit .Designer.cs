namespace Q1_CONVERSOR_CELSIUS_FAHRENHEIT
{
    partial class Form1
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
            txtCelsius = new TextBox();
            btnConverter = new Button();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(88, 31);
            label1.Name = "label1";
            label1.Size = new Size(71, 15);
            label1.TabIndex = 0;
            label1.Text = "Celsius (°C):";
            // 
            // txtCelsius
            // 
            txtCelsius.Location = new Point(165, 28);
            txtCelsius.Name = "txtCelsius";
            txtCelsius.Size = new Size(111, 23);
            txtCelsius.TabIndex = 1;
            // 
            // btnConverter
            // 
            btnConverter.Location = new Point(88, 74);
            btnConverter.Name = "btnConverter";
            btnConverter.Size = new Size(188, 23);
            btnConverter.TabIndex = 2;
            btnConverter.Text = "Converter";
            btnConverter.UseVisualStyleBackColor = true;
            btnConverter.Click += btnConverter_Click;
            // 
            // lblResultado
            // 
            lblResultado.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(173, 123);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(17, 25);
            lblResultado.TabIndex = 3;
            lblResultado.Text = " ";
            lblResultado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(390, 167);
            Controls.Add(lblResultado);
            Controls.Add(btnConverter);
            Controls.Add(txtCelsius);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Conversor de Temperatura - Celsius → Fahrenheit ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCelsius;
        private Button btnConverter;
        private Label lblResultado;
    }
}
