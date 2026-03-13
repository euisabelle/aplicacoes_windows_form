namespace Q5_CADASTRO_SIMPLES
{
    public partial class SistemaDeCadastroSimples : Form
    {
        public SistemaDeCadastroSimples()
        {
            InitializeComponent();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtIdade.Text))
            {
                MessageBox.Show("Por favor, preencha os campos.");
                return;
            }


            Pessoa novaPessoa = new Pessoa();
            novaPessoa.Nome = txtNome.Text;
            novaPessoa.Idade = txtIdade.Text;

            Repositorio.usuarioCadastrado.Add(novaPessoa);

            lstPessoas.Items.Add(novaPessoa);

            txtNome.Clear();
            txtIdade.Clear();
        }
    }
}
