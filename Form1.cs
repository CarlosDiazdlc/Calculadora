namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private double primerNumero = 0;
        private string operadorActual = "";
        private bool reiniciarPantalla = false;

        public Form1()
        {
            InitializeComponent();
        }
        //a paritir de aquí se puede notar que tuve unos problemas para seleccionar el evento click de los botones 
        private void Form1_Load(object sender, EventArgs e)
        {

        }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Click(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {

        }

        private void btn0_Click(object sender, EventArgs e)
        {

        }

        private void BotonNumero_Click(object sender, EventArgs e)
        {
            Button botonPresionado = (Button)sender;

            if (txtPantalla.Text == "0" || txtPantalla.Text == "Error" || reiniciarPantalla)
            {
                txtPantalla.Text = botonPresionado.Text;
                reiniciarPantalla = false;
            }
            else
            {
                txtPantalla.Text += botonPresionado.Text;
            }
        }

        private void btnPunto_Click(object sender, EventArgs e)
        {
            if (reiniciarPantalla || txtPantalla.Text == "Error")
            {
                txtPantalla.Text = "0.";
                reiniciarPantalla = false;
                return;
            }

            if (!txtPantalla.Text.Contains("."))
            {
                txtPantalla.Text += ".";
            }
        }

        private void btnOperadores_Click(object sender, EventArgs e)
        {
            Button botonOperador = (Button)sender;

            if (!string.IsNullOrEmpty(operadorActual) && !reiniciarPantalla)
            {
                btnIgual.PerformClick();
            }

            if (double.TryParse(txtPantalla.Text, out double numeroValido))
            {
                primerNumero = numeroValido;
                operadorActual = botonOperador.Text;
                reiniciarPantalla = true;
            }
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(operadorActual)) return;

            if (!double.TryParse(txtPantalla.Text, out double segundoNumero)) return;

            double resultado = 0;

            switch (operadorActual)
            {
                case "+":
                    resultado = primerNumero + segundoNumero;
                    break;
                case "-":
                    resultado = primerNumero - segundoNumero;
                    break;
                case "*":
                case "×":
                    resultado = primerNumero * segundoNumero;
                    break;
                case "/":
                case "÷":
                    if (segundoNumero == 0)
                    {
                        txtPantalla.Text = "Error";
                        operadorActual = "";
                        reiniciarPantalla = true;
                        return;
                    }
                    resultado = primerNumero / segundoNumero;
                    break;
            }

            txtPantalla.Text = resultado.ToString();
            operadorActual = "";
            reiniciarPantalla = true;
        }

        private void btnRaiz_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtPantalla.Text, out double numeroValido)) return;

            if (numeroValido < 0)
            {
                txtPantalla.Text = "Error";
                operadorActual = "";
                reiniciarPantalla = true;
                return;
            }

            txtPantalla.Text = Math.Sqrt(numeroValido).ToString();
            reiniciarPantalla = true;
        }
    }
}
