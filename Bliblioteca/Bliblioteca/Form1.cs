using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Bliblioteca
{
    public partial class Form1 : Form
    {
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

        private void btnCrear_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection);
                    { string query= Insert into Libro(Titulo, ISBN, AñoEdicion) values(@Titulo, @ISBN, @AñoEdicion);
                            SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                cmd.Parameters.AddWithValue("@ISBN", txtISBN.Text);
                cmd.Parameters.AddWithValue("@AñoEdicion", txtAño.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Libro creado exitosamente");
                mostrarDatos();
            }
        }

        private void brnLeer_Click(object sender, EventArgs e)
        {
            mostrarDatos();
        }

        private void mostrarDatos()
        {
            using (SqlConnection con = new SqlConnection)
            {
                string query = "SELECT * FROM Libro";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvLibros.DataSource = dt;
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.selectedRows.count > 0)
                {
                int 
        }
    }
}
