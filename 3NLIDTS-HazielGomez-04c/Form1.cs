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
using System.IO;
using MySql.Data.MySqlClient;

namespace _3NLIDTS_HazielGomez_04c
{
    public partial class Form1 : Form 
    {
        string ConexionSQL = "Server-localhost,Port3306;Database=dbpersonas;Uid=root;Pwd=1234";
        public Form1()
        {
            InitializeComponent();
            tbNombre.TextChanged += validarNombre;
            tbApellido.TextChanged += validarApellido;
            tbEdad.TextChanged += validarEdad;
            tbEstatura.TextChanged += validarEstatura;
            tbTelefono.TextChanged += validarTelefono;

        }

        private void InsertarRegistro(string nombre, string apellido, int edad, string genero, decimal estatura,string telefono )
        {
            using (MySqlConnection conn = new MySqlConnection(ConexionSQL))
            {
                conn.Open();
                string insertQuery = "INSERT INTO (nombre,apellido,telefono,estatura,edad,genero) " +
                                     "VALUES (@Nombre, @Apellido, @Telefono, @Estatura, @Edad, @Genero)";
                using (MySqlCommand comando = new MySqlCommand(insertQuery, conn))
                {
                    comando.Parameters.AddWithValue("@Nombre", nombre);
                    comando.Parameters.AddWithValue("@Apellido", apellido);
                    comando.Parameters.AddWithValue("@Telefono", telefono);
                    comando.Parameters.AddWithValue("@Telefono", telefono);
                    comando.Parameters.AddWithValue("@Estatura", estatura);
                    comando.Parameters.AddWithValue("@Edad", edad);
                    comando.Parameters.AddWithValue("@Genero", genero);
                    comando.ExecuteNonQuery(); // Se realiza la inserción a la BD
                }
                conn.Close();
            }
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
            TextBox textbox = (TextBox)sender;
            if (!EsTextoValido(textbox.Text))
            {
                MessageBox.Show("Por favor ingrese un texto (Letras y espacio)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textbox.Clear();
            }
        }
        private void validarEdad(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!EsTextoValido(textbox.Text))
            {
                MessageBox.Show("Por favor ingrese un texto (Letras y espacio)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textbox.Clear();
            }
        }
        private void validarEstatura(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!EsTextoValido(textbox.Text))
            {
                MessageBox.Show("Por favor ingrese un texto (Letras y espacio)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textbox.Clear();
            }
        }
        private bool EsEnteroValidoDe10Digitos(string valor)
        {
            long resultado;
            return long.TryParse(valor, out resultado) && valor.Length == 10;
        }
        private void validarTelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string input = textBox.Text;
            // Eliminar espacios en blanco y guiones si es necesario
            //input = input.Replace(" ", "").Replace("-", "");
            if (input.Length > 10)
            {
                if (!EsEnteroValidoDe10Digitos(input))
                {
                    MessageBox.Show("Por favor, ingrese un número de teléfono válido de 10 dígitos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox.Clear();
                }
            }
            else if (!EsEnteroValidoDe10Digitos(input))
            {
                MessageBox.Show("Por favor, ingrese un número de teléfono válido de 10 dígitos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool EsTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"[A-Za-z\s]");
        }
    }
}