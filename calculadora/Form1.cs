using System.Data;
namespace calculadora
{
    public partial class Form1 : Form
    {


        private void calcular()
        {
            String ecuacion = lblTotal.Text.ToString();
            double result = 0;
            if (lblTotal.Text == "")
            {
                ecuacion = "0";
            }
            if (lblTotal.Text.StartsWith("0/"))
            {
                ecuacion = "0";
            }
            try
            {
                result = EvaluateEquation(ecuacion);
                lblEcuacion.Text = ecuacion;
                btnHistorial4.Text = btnHistorial3.Text;
                btnHistorial3.Text = btnHistorial2.Text;
                btnHistorial2.Text = btnHistorial1.Text;
                btnHistorial1.Text = ecuacion;
                lblTotal.Text = result.ToString();
            } catch(Exception ex)
            {
                lblEcuacion.Text = "Error.";
                lblTotal.Text = "";
            }

        }

        private void clear()
        {
            lblTotal.Text = "";
            lblEcuacion.Text = "";
        }

        private void erase()
        {
            String ecuacion = lblTotal.Text.ToString();
            if (ecuacion.Length > 0)
            {
                ecuacion = ecuacion.Remove(ecuacion.Length - 1);
                lblTotal.Text = ecuacion;
            }

        }

        private void negativo()
        {
            if (lblTotal.Text != "" && lblTotal.Text != "0")
            {
                String ecuacion = lblTotal.Text.ToString();
                ecuacion += "*-1";
                double result = EvaluateEquation(ecuacion);
                lblTotal.Text = result.ToString();
            }
        }

        private void sqrt()
        {
            if (lblTotal.Text == "")
            {
                lblTotal.Text += "0";
            }
            try
            {
                String ecuacion = lblTotal.Text.ToString();
                lblEcuacion.Text = "²√" + ecuacion;
                btnHistorial4.Text = btnHistorial3.Text;
                btnHistorial3.Text = btnHistorial2.Text;
                btnHistorial2.Text = btnHistorial1.Text;
                btnHistorial1.Text = ecuacion;
                double result = Math.Pow(double.Parse(ecuacion), 0.5);
                lblTotal.Text = result.ToString();
            } catch (Exception e)
            {
                lblEcuacion.Text = "Error.";
                lblTotal.Text = "";
            }
        }

        private void square()
        {
            if (lblTotal.Text == "")
            {
                lblTotal.Text += "0";
            }

            try { 
            String ecuacion = lblTotal.Text.ToString();
            lblEcuacion.Text = ecuacion + "²";
            btnHistorial4.Text = btnHistorial3.Text;
            btnHistorial3.Text = btnHistorial2.Text;
            btnHistorial2.Text = btnHistorial1.Text;
            btnHistorial1.Text = ecuacion;
            ecuacion += "*" + ecuacion;
            double result = EvaluateEquation(ecuacion);
            lblTotal.Text = result.ToString();
            }
            catch (Exception e)
            {
                lblEcuacion.Text = "Error.";
                lblTotal.Text = "";
            }
        }

        private void historial(String historialText)
        {
            lblTotal.Text = historialText;
            lblEcuacion.Text = "";
        }

        private void replaceOperator(char operador)
        {
            if (lblTotal.Text == "")
            {
                lblTotal.Text += "0";
            }
            int replaceBool = 1;
            char lastCharacter = lblTotal.Text[lblTotal.Text.Length - 1];
            switch (lastCharacter)
            {
                case '+':
                    lastCharacter = operador;
                    break;
                case '-':
                    lastCharacter = operador;
                    break;
                case '*':
                    lastCharacter = operador;
                    break;
                case '/':
                    lastCharacter = operador;
                    break;
                default:
                    replaceBool = 0;
                    break;
            }
            if (replaceBool == 1)
            {
                lblTotal.Text = lblTotal.Text.Remove(lblTotal.Text.Length - 1, 1);
                lblTotal.Text = lblTotal.Text + lastCharacter;
            }
            else if (lblTotal.Text.Contains('+') || lblTotal.Text.Contains('-') || lblTotal.Text.Contains('/') || lblTotal.Text.Contains('*'))
            {
                calcular();
                lblTotal.Text += operador;
            }
            else
            {
                lblTotal.Text += operador;
            }
        }

        private void replaceZero(int num)
        {

            if (lblTotal.Text == "0") { lblTotal.Text = ""; }
            lblTotal.Text = lblTotal.Text + num;
        }
        public Form1()
        {
            InitializeComponent();
        }
        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e) { }
        private void splitContainer2_Panel1_Paint(object sender, PaintEventArgs e) { }

        private void splitContainer5_Panel1_Paint(object sender, PaintEventArgs e) { }

        private void splitContainer4_Panel1_Paint(object sender, PaintEventArgs e) { }

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e) { }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void splitContainer4_Panel2_Paint(object sender, PaintEventArgs e) { }

        private void btn1_Click(object sender, EventArgs e)
        {

            replaceZero(1);
        }
        private void btn2_Click(object sender, EventArgs e)
        {
            replaceZero(2);
        }
        private void btn3_Click(object sender, EventArgs e)
        {
            replaceZero(3);
        }
        private void btn4_Click(object sender, EventArgs e)
        {
            replaceZero(4);
        }
        private void btn5_Click(object sender, EventArgs e)
        {
            replaceZero(5);
        }
        private void btn6_Click(object sender, EventArgs e)
        {
            replaceZero(6);
        }
        private void btn7_Click(object sender, EventArgs e)
        {
            replaceZero(7);
        }
        private void btn8_Click(object sender, EventArgs e)
        {
            replaceZero(8);
        }
        private void btn9_Click(object sender, EventArgs e)
        {
            replaceZero(9);
        }
        private void btn0_Click(object sender, EventArgs e)
        {
            replaceZero(0);
        }
        private void btnDecimal_Click(object sender, EventArgs e)
        {
            if (!lblTotal.Text.Contains('.'))
            {
                lblTotal.Text += ".";
            }
        }
        private void btnSumar_Click(object sender, EventArgs e)
        {
            replaceOperator('+');
        }
        private void btnRestar_Click(object sender, EventArgs e)
        {
            replaceOperator('-');
        }
        private void btnDividir_Click(object sender, EventArgs e)
        {
            replaceOperator('/');
        }
        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            replaceOperator('*');
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            calcular();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            erase();
        }
        private void btnNegativo_Click(object sender, EventArgs e)
        {
            negativo();
        }
        private void btnCuadrado_Click(object sender, EventArgs e)
        {
            square();
        }
        private void btnRaiz_Click(object sender, EventArgs e)
        {
            sqrt();
        }

        private void btnHistorial1_Click(object sender, EventArgs e)
        {
            historial(btnHistorial1.Text.ToString());

        }

        private void btnHistorial2_Click(object sender, EventArgs e)
        {
            historial(btnHistorial2.Text.ToString());
        }

        private void btnHistorial3_Click(object sender, EventArgs e)
        {
            historial(btnHistorial3.Text.ToString());
        }

        private void btnHistorial4_Click(object sender, EventArgs e)
        {
            historial(btnHistorial4.Text.ToString());
        }
        static double EvaluateEquation(string ecuacion)
        {
            DataTable dt = new DataTable();
            var resultado = dt.Compute(ecuacion, null);
            return Convert.ToDouble(resultado);
        }
    }
}
