using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; //Libreria para lectura de archivos de TXT
using System.Text.RegularExpressions; //Libreria para evaluaciones de estrucuturas de texto
using MySql.Data.MySqlClient; // Libreria para la conexión y uso de MySQL
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.Remoting.Messaging;
using System.Runtime.InteropServices;



namespace _3N_LDST_williamGutierrez_04._3Formulario_Vr3.c_
{
    public partial class Form1 : Form
    {
        //string SQLConection 
        //"Server=localhost;Port=3306;Database=programacion;Uid=root;Pwd=;"
        string SQLConection =
        "Server=127.0.0.1;Port=3306;Database=programacion;Uid=root;Pwd=root;";

        public Form1()
        {
            InitializeComponent();

            //Declaracion de los manejadores de eventos
            tbEdad.TextChanged += ValidarEdad;
            tbApellidos.TextChanged += ValidarApellidos;
            tbNombre.TextChanged += ValidarNombre;
            tbEstatura.TextChanged += ValidarEstatura;
            tbTelefon.Leave += ValidarTelefono;

        }
        private void insertarRegistros(string nombre, string apellidos, int edad,
       decimal estatura, string telefono, string genero)
        {
            using (MySqlConnection conectar = new MySqlConnection(SQLConection))
            {
                conectar.Open();

                string insertQuery =
                "INSERT INTO registros (nombres, apellidos, telefono, estatura, edad, genero) " +
                "VALUES (@nombres, @apellidos,@telefono,@estatura,@edad,@genero)";

                using (MySqlCommand comando = new MySqlCommand(insertQuery, conectar))
                {
                    comando.Parameters.AddWithValue("@nombres", nombre);
                    comando.Parameters.AddWithValue("@apellidos", apellidos);
                    comando.Parameters.AddWithValue("@telefono", telefono);
                    comando.Parameters.AddWithValue("@estatura", estatura);
                    comando.Parameters.AddWithValue("@edad", edad);
                    comando.Parameters.AddWithValue("@genero", genero);

                    comando.ExecuteNonQuery();
                }

                conectar.Close();
            }
        }

        private void ValidarNombre(object sender, EventArgs e)
        {
            TextBox cajaNombre = (TextBox)sender;

            if (!EsTextoValido(cajaNombre.Text))
            {
                MessageBox.Show("Ingrese valores correctos para el Nombre",
                "Error Nombre", MessageBoxButtons.OK,
                MessageBoxIcon.Error);

                cajaNombre.Clear();
            }
        }

        private void ValidarApellidos(object sender, EventArgs e)
        {
            TextBox cajaApellidos = (TextBox)sender;

            if (!EsTextoValido(cajaApellidos.Text))
            {
                MessageBox.Show("Ingrese valores correctos para el apellido",
                "Error Apellido", MessageBoxButtons.OK,
                MessageBoxIcon.Error);

                cajaApellidos.Clear();
            }
        }

        private bool EsTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"^[a zA Z\s]+$");
            //return false;
        }

        private void ValidarEdad(object sender, EventArgs e)
        {
            TextBox textboxEdad = (TextBox)sender;

            if (!EsEnteroValido(TextboxEdad.Text))
            {
                MessageBox.Show("Ingrese valores correctos para la edad",
                "Error edad", MessageBoxButtons.OK,
                MessageBoxIcon.Error);

                textboxEdad.Clear();
            }
        }

        private bool EsEnteroValido(string valor)
        {
            int resultado;
            return int.TryParse(valor, out resultado);
        }

        private void ValidarEstatura(object sender, EventArgs e)
        {
            TextBox TextBoxEstatura = (TextBox)sender;

            if (!EsFlotanteValido(TextBoxEstatura.Text))
            {
                MessageBox.Show("Ingrese valores correctos para la estatura",
                "Error Estatura", MessageBoxButtons.OK,
                MessageBoxIcon.Error);

                textBoxEstatura.Clear();
            }
        }

        private bool EsFlotanteValido(string valor)
        {
            float resultado;
            return float.TryParse(valor, out resultado);
        }

        private void ValidarTelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string input = textBox.Text;

            if (input.Length > 10)
            {
                if (!EsEnteroValidoDe10Digitos(input))
                {
                    textBox.BackColor = Color.Red;
                }
            }
            else if (!EsEnteroValidoDe10Digitos(input))
            {
                textBox.BackColor = Color.Yellow;
            }
            else
            {
                textBox.BackColor = Color.SeaGreen;
            }
        }

        private bool EsEnteroValidoDe10Digitos(string valor)
{
    long resultado;
    return long.TryParse(valor, out resultado) && valor.Length == 10;
}

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string apellidos = tbApellidos.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string telefono = tbTelefon.Text;

            string genero = "";

            if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            else if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }

            // Validar campos
            if (EsEnteroValido(edad) &&
                EsFlotanteValido(estatura) &&
                EsEnteroValidoDe10Digitos(telefono) &&
                EsTextoValido(nombre) &&
                EsTextoValido(apellidos))
            {
                string datos =
                $"Nombres: {nombre}\r\nApellidos: {apellidos}\r\nTeléfono: {telefono} " +
                $"kg\r\nEstatura: {estatura} cm\r\nEdad: {edad} años\r\nGénero: {genero}\r\n";

                string rutaArchivo = "C:/Users/ygbal/Documents/3o12.txt";
                bool archivoExiste = File.Exists(rutaArchivo);

                if (archivoExiste == false)
                {
                    File.WriteAllText(rutaArchivo, datos);
                }
                else
                {
                    using (StreamWriter writer = new StreamWriter(rutaArchivo, true))
                    {
                        if (archivoExiste)
                        {
                            writer.WriteLine();
                        }

                        writer.WriteLine(datos);

                        insertarRegistros(
                            nombre,
                            apellidos,
                            int.Parse(edad),
                            decimal.Parse(estatura),
                            telefono,
                            genero
                        );

                        MessageBox.Show("Datos insertados en la Base de Datos:\n\n" + datos,
                        "Información BD",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingrese datos válidos en los campos.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            tbApellidos.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbEdad.Clear();
            tbTelefon.Clear();

            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }






        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
    

