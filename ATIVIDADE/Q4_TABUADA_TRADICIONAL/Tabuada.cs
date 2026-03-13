using System.Windows.Forms;

namespace Q4_TABUADA_TRADICIONAL
{
    public partial class Tabuada : Form
    {
        public Tabuada()
        {
            InitializeComponent();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            double numTab, tab;

            //if (txtNumero == null)
            //{
            //    txtNumero.Text = "";
            //    MessageBox.Show("Insira um número!");
            //    txtNumero.Focus();
            //}

            if (string.IsNullOrWhiteSpace(txtNumero.Text) || string.IsNullOrWhiteSpace(txtNumero.Text))
            {
                MessageBox.Show("Por favor, insira um número.");
                return;
                
            }

            numTab = Convert.ToDouble(txtNumero.Text);

            for (int i = 1; i <= 10; i++)
            {
                tab = numTab * i;
                string resultado = ($"{i} x {numTab} = {tab}");
                lstTabuada.Items.Add(resultado);
            }
            txtNumero.Clear();
            txtNumero.Focus();

            
            
        }
    }
}
