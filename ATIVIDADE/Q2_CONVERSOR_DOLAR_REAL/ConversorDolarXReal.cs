namespace Q2_CONVERSOR_DOLAR_REAL
{
    public partial class ConversorDolarXReal : Form
    {
        public ConversorDolarXReal()
        {
            InitializeComponent();
        }

        //R = D × cotação (sendo R o valor em reais e D o valor em dólares)
        private void btnConverter_Click(object sender, EventArgs e)
        {
            double Reais, cotDolar, Dolar;

            cotDolar = Convert.ToDouble(txtCotacao.Text);
            Dolar = Convert.ToDouble(txtDolares.Text);
            Reais = cotDolar * Dolar;
            lblResultado.Text = "R$ " + Convert.ToString(Reais);
        }
    }
}
