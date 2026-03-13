namespace Q3_PASSAGEM_POR_DISTANCIA
{
    public partial class PassagemPorDistancia : Form
    {
        public PassagemPorDistancia()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double KM, preco;
            //entrada
            KM = Convert.ToDouble(txtDistancia.Text);

            //processamento
            if (KM <= 200)
            {
                preco = KM * 0.50;
            }
            else
            {
                preco = KM * 0.45;
            }
            //Saída
            lblResultado.Text = "R$ " + preco.ToString();
        }
    }
}
