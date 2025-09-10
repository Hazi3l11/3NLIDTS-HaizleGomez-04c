using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_HazielGomez_04c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            tbNombre.TextChanged += validarNombre;
            tbApellido.TextChanged += validarApellido;
            tbEdad.TextChanged += validarEdad;
            tbEstatura.TextChanged += validarEstatura;
            tbTelefono.TextChanged += validarTelefono;
            
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            tbEdad.Clear();
            tbNombre.Clear();
            tbApellido.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            rbFemenino.Checked = false;
            rbMaculino.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string apellido = tbApellido.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string telefono = tbTelefono.Text;
            string genero = "";
            if (rbMaculino.Checked)
            {
                genero = "Masculino";
            }
            else if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }
            string datos = $"Nombre: {nombre}\r\nApellidos :{apellido}\r\n" +
                $"Edad :{edad}\r\n" + $"Estatura :{estatura}\r\n";
            MessageBox.Show(datos, "Valores Resgistrados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void validarNombre(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!EsTextoValido(textbox.Text))
            {
                MessageBox.Show("Por favor ingrese un texto (Letras y espacio)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textbox.Clear();
            }
        }
        private void validarApellido(object sender, EventArgs e)
        {

        }
        private void validarEdad(object sender, EventArgs e)
        {

        }
        private void validarEstatura(object sender, EventArgs e)
        {

        }
        private void validarTelefono(object sender, EventArgs e)
        {

        }
        
        private bool EsTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"[A-Za-z]");
        }
    }
}
