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

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Click(object sender, EventArgs e)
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
                case "X":
                    resultado = primerNumero * segundoNumero;
                    break;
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
                case "^":
                    resultado = Math.Pow(primerNumero, segundoNumero);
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

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (reiniciarPantalla || txtPantalla.Text == "Error") return;

            if (txtPantalla.Text.Length > 1)
            {
                txtPantalla.Text = txtPantalla.Text.Substring(0, txtPantalla.Text.Length - 1);
                if (txtPantalla.Text == "-")
                {
                    txtPantalla.Text = "0";
                }
            }
            else
            {
                txtPantalla.Text = "0";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = "0";
            primerNumero = 0;
            operadorActual = "";
            reiniciarPantalla = false;
        }
    }
}
