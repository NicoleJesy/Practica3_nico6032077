using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.MonthCalendar;

namespace Ejercicio7_6932077
{
    public partial class EJERCICIO2 : Form
    {
        public EJERCICIO2()
        {
            InitializeComponent();
        }
        System.Data.OleDb.OleDbConnection conBD = new System.Data.OleDb.OleDbConnection();
        String sAccion = "";
        private void EJERCICIO2_Load(object sender, EventArgs e)
        {

            abrirConexion();
        }
        public void abrirConexion()
        {
            // Se crea el string de conexión a la base de datos

            conBD.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\Nicole\Desktop\3DSA\MODULO 1\Prof.Arcides\PRACTICA 3\EJERCICIO2\bd\BD_ejercicio7.accdb;Persist Security Info=False";
            try

            {
                // Se abre la base de datos

                conBD.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("¡Error real!: " + ex.Message);
            }
        }
        public void cerrarConexion()
        {
            // Se chequea si está la conexión abierta
            if (conBD.State == ConnectionState.Open)
            {
                // Se cierra la conexión
                conBD.Close();
            }
        }
        private void desactivarAcciones()
        {
            btnConsulta.Enabled = false;
            btnAlta.Enabled = false;
            btnBaja.Enabled = false;
            btnModificacion.Enabled = false;
            btnAceptar.Enabled = true;
            btnCancelar.Enabled = true;
        }
        private void activarAcciones()
        {
            btnConsulta.Enabled = true;
            btnAlta.Enabled = true;
            btnBaja.Enabled = true;
            btnModificacion.Enabled = true;
            btnAceptar.Enabled = false;
            btnCancelar.Enabled = false;
            // Se cancela la acción a realizar
            sAccion = "";
        }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                // Convertimos el texto de los cuadros a formato numérico (double)
                double baseNum = Convert.ToDouble(txtBase.Text);
                double alturaNum = Convert.ToDouble(txtAltura.Text);

                // Realizamos la operación matemática
                double resultado = baseNum * alturaNum;

                // Enviamos el resultado al cuadro de texto de superficie
                txtSuperficie.Text = resultado.ToString();
            }
            catch (Exception)
            {
                // Mensaje de advertencia si los campos están vacíos o no son números
                MessageBox.Show("Por favor, ingrese valores numéricos válidos en Base y Altura.");
            }

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Se cierra la conexión antes de terminar
            cerrarConexion();
            // Se finaliza el programa
            this.Close();
        }

      
        private void btnConsulta_Click(object sender, EventArgs e)
        {
            sAccion = "Consulta";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Alta";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Baja";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void btnModificacion_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Modificación";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            activarAcciones();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (sAccion == "") return;

            try
            {
                string sql = "";
                System.Data.OleDb.OleDbCommand cmd = new System.Data.OleDb.OleDbCommand();
                cmd.Connection = conBD;

                switch (sAccion)
                {
                    case "Alta":
                        // Insertar nuevo registro
                        sql = "INSERT INTO DATOS (Codigo, Base, Altura, Superficie) " +
                              "VALUES (@cod, @bas, @alt, @sup)";
                        cmd.Parameters.AddWithValue("@cod", txtCodigo.Text);
                        cmd.Parameters.AddWithValue("@bas", txtBase.Text);
                        cmd.Parameters.AddWithValue("@alt", txtAltura.Text);
                        cmd.Parameters.AddWithValue("@sup", txtSuperficie.Text);
                        break;

                    case "Baja":
                        // Eliminar por código
                        sql = "DELETE FROM DATOS WHERE Codigo = @cod";
                        cmd.Parameters.AddWithValue("@cod", txtCodigo.Text);
                        break;

                    case "Modificación":
                        // Actualizar registro existente
                        sql = "UPDATE DATOS SET Base=@bas, Altura=@alt, Superficie=@sup WHERE Codigo=@cod";
                        cmd.Parameters.AddWithValue("@bas", txtBase.Text);
                        cmd.Parameters.AddWithValue("@alt", txtAltura.Text);
                        cmd.Parameters.AddWithValue("@sup", txtSuperficie.Text);
                        cmd.Parameters.AddWithValue("@cod", txtCodigo.Text);
                        break;

                    case "Consulta":
                        // Buscar por código
                        sql = "SELECT Base, Altura, Superficie FROM DATOS WHERE Codigo = @cod";
                        cmd.Parameters.AddWithValue("@cod", txtCodigo.Text);
                        cmd.CommandText = sql;
                        System.Data.OleDb.OleDbDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            txtBase.Text = reader["Base"].ToString();
                            txtAltura.Text = reader["Altura"].ToString();
                            txtSuperficie.Text = reader["Superficie"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("Código no encontrado.");
                        }
                        reader.Close();
                        activarAcciones();
                        return; // Salimos para no ejecutar ExecuteNonQuery
                }

                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
                MessageBox.Show("Operación " + sAccion + " realizada con éxito.");

                // Limpiar campos y volver al estado inicial
                txtCodigo.Clear();
                txtBase.Clear();
                txtAltura.Clear();
                txtSuperficie.Clear();
                activarAcciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar la solicitud: " + ex.Message);
            }
        }
    }
    
}
