namespace CalculadoraBasicaLM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool verificar_Contenido()
        {
            errorEncontrado.Clear();

            if (string.IsNullOrWhiteSpace(txtNum1.Text))
            {
                errorEncontrado.SetError(txtNum1, "Ingrese el primer número.");
                return false;
            }
            if (!double.TryParse(txtNum1.Text, out double _))
            {
                errorEncontrado.SetError(txtNum1, "Debe ingresar un valor numérico.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNum2.Text))
            {
                errorEncontrado.SetError(txtNum2, "Ingrese el segundo número.");
                return false;
            }
            if (!double.TryParse(txtNum2.Text, out double _))
            {
                errorEncontrado.SetError(txtNum2, "Debe ingresar un valor numérico.");
                return false;
            }

            return true;
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            if (!verificar_Contenido()) return;

            double num1 = double.Parse(txtNum1.Text);
            double num2 = double.Parse(txtNum2.Text);
            double resultado = num1 + num2;

            MessageBox.Show("Resultado: " + resultado, "RESPUESTA", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRestar_Click(object sender, EventArgs e)
        {
            if (!verificar_Contenido()) return;

            double num1 = double.Parse(txtNum1.Text);
            double num2 = double.Parse(txtNum2.Text);
            double resultado = num1 - num2;

            MessageBox.Show("Resultado: " + resultado, "RESPUESTA", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            if (!verificar_Contenido()) return;

            double num1 = double.Parse(txtNum1.Text);
            double num2 = double.Parse(txtNum2.Text);
            double resultado = num1 * num2;

            MessageBox.Show("Resultado: " + resultado, "RESPUESTA", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {
            if (!verificar_Contenido()) return;

            double num1 = double.Parse(txtNum1.Text);
            double num2 = double.Parse(txtNum2.Text);

            if (num2 == 0)
            {
                MessageBox.Show("No se puede dividir entre cero.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double resultado = num1 / num2;
            MessageBox.Show("Resultado: " + resultado, "RESPUESTA", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
