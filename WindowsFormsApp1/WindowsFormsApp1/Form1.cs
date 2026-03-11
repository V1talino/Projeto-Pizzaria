using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            if (txtQuantPizzas.Text != string.Empty && txtQueijo.Text != string.Empty && txtMolho.Text != string.Empty && txtMassa.Text != string.Empty)
            {
                // Tipos de Variáveis
                int quantPizzas = Convert.ToInt32(txtQuantPizzas.Text);
                double valorMolho = Convert.ToDouble(txtMolho.Text);
                double valorQueijo = Convert.ToDouble(txtQueijo.Text);
                double valorMassa = Convert.ToDouble(txtMassa.Text);

                // quantidade de ingredientes
                double queijoKg = (quantPizzas * 200) / 1000.0;
                double molhoKg = (quantPizzas * 150) / 1000.0;
                int massas = quantPizzas;

                // custos
                double custoQueijo = valorQueijo * queijoKg;
                double custoMolho = valorMolho * molhoKg;
                double custoMassa = massas * valorMassa;

                // custo total
                double custoTotal = custoQueijo + custoMolho + custoMassa;

                // saidas (quantidades)
                lblQtdQueijo.Text = queijoKg.ToString("F2") + " Kg";
                lblQtdMolho.Text = molhoKg.ToString("F2") + " Kg";
                lblQtdMassa.Text = massas.ToString() + " unidades";

                // saidas (custos)
                lblCustoTotal.Text = custoTotal.ToString("C");
            }

            else
            {
                MessageBox.Show("Informe todos os valores !! ", "Informações", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );

            }
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            // Limpa os TextBoxes
            txtQuantPizzas.Clear();
            txtMolho.Clear();
            txtQueijo.Clear();
            txtMassa.Clear();

            // Limpa os Labels
            lblQtdMolho.Text = "";
            lblQtdQueijo.Text = "";
            lblQtdMassa.Text = "";
            lblCustoTotal.Text = "";

            // Foco no primeiro TextBox para facilitar entrada
            txtQuantPizzas.Focus();
        }

        private void btnfechar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Finalizar Sistema? ", "Informação", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)

            {

                this.Close();

            }
        }
    }
}
