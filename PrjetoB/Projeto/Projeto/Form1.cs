namespace Projeto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // Função para calcular área do triângulo
        double AreaTriangulo(double b, double h)
        {
            return (b * h) / 2;
        }

        // Função para calcular área do quadrado
        double AreaQuadrado(double lado)
        {
            return lado * lado;
        }

        // Função para calcular área do retângulo
        double AreaRetangulo(double b, double h)
        {
            return b * h;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            string forma = comboBoxForma.Text;

            try
            {
                double resultado = 0;

                if (forma == "Triângulo")
                {
                    double b = double.Parse(textBase.Text);
                    double h = double.Parse(textAltura.Text);
                    resultado = AreaTriangulo(b, h);
                }
                else if (forma == "Quadrado")
                {
                    double lado = double.Parse(textLado.Text);
                    resultado = AreaQuadrado(lado);
                }
                else if (forma == "Retângulo")
                {
                    double b = double.Parse(textBase.Text);
                    double h = double.Parse(textAltura.Text);
                    resultado = AreaRetangulo(b, h);
                }
                else
                {
                    MessageBox.Show("Escolha uma forma geométrica!");
                    return;
                }

                lblResultado.Text = "Área = " + resultado.ToString("0.00") + " cm²";
            }
            catch
            {
                MessageBox.Show("Digite valores válidos!");
            }
        }
    }
}


    }
}