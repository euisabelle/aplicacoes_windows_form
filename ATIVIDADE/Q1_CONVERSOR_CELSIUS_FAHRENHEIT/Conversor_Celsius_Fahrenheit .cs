namespace Q1_CONVERSOR_CELSIUS_FAHRENHEIT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            double tempCelsius, tempFahrenheit;

            tempCelsius = Convert.ToDouble(txtCelsius.Text);

            tempFahrenheit = (tempCelsius * 9 / 5) + 32;

            lblResultado.Text = tempFahrenheit.ToString() + " ºF";
        } 
    }
}
