using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace ejercice
{
    public partial class Form1 : Form
    {
        Carro carro;

        public Form1()
        {
            InitializeComponent();


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            string marca = txtMarca.Text;
            string color = txtColor.Text;
            int modelo = int.Parse(txtModelo.Text);

            carro = new Carro(marca, color, modelo);

            lblRespuesta.Text="Se creo un carro";

        }

        private void btnDarMarca_Click(object sender, EventArgs e)
        {
            lblRespuesta.Text = carro.darmarca();
        }

        private void btnCambiarMarca_Click(object sender, EventArgs e)
        {
            string marcaNueva = txtMarca.Text;
            carro.Cambiarmarca(marcaNueva);
            lblRespuesta.Text = "Se Cambio la Marca";
        }

        private void btnDarModelo_Click(object sender, EventArgs e)
        {
            lblRespuesta.Text = Convert.ToString(carro.darModelo());
        }

        private void btnCambiarModelo_Click(object sender, EventArgs e)
        {
            int modeloNuevo = int.Parse(txtModelo.Text);
            carro.CambiarModelo(modeloNuevo);
            lblRespuesta.Text = "Se Cambio el modelo";
        }

        private void btnDarColor_Click(object sender, EventArgs e)
        {
            lblRespuesta.Text = carro.darColor();
        }

        private void btnCambiarColor_Click(object sender, EventArgs e)
        {
            string colorNuevo = txtColor.Text;
            carro.CambiarColor(colorNuevo);
            lblRespuesta.Text = "Se Cambio el color";
        }

        private void btnInformacion_Click(object sender, EventArgs e)
        {
            lblRespuesta.Text = carro.informacion();
        }

        private void txtMarca_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
