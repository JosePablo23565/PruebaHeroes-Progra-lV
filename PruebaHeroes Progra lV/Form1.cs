using Microsoft.Data.SqlClient;
using PruebaHeroes_Progra_lV.Conexion;
using System.Data;

namespace PruebaHeroes_Progra_lV
{
    public partial class FrmSuperheroes : Form
    {
        public FrmSuperheroes()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmSuperheroes_Load(object sender, EventArgs e)
        {
            cbGenero.SelectedIndex = -1;
            dgvHeroes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CargarHeroes();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string genero = cbGenero.Text;
            string poderes = "";

            foreach (var item in clbPoderes.CheckedItems)
            {
                poderes += item.ToString() + ", ";
            }

            if (poderes.EndsWith(", "))
            {
                poderes = poderes.Substring(0, poderes.Length - 2);
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del superhéroe");
                return;
            }

            if (cbGenero.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un género");
                return;
            }

            if (clbPoderes.CheckedItems.Count == 0)
            {
                MessageBox.Show("Seleccione al menos un poder");
                return;
            }

            ConexionBD conexionBD = new ConexionBD();

            try
            {
                using (SqlConnection con = conexionBD.ObtenerConexion())
                {
                    string query = "INSERT INTO Heroes (Nombre, Genero, Poderes) VALUES (@Nombre, @Genero, @Poderes)";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Genero", genero);
                    cmd.Parameters.AddWithValue("@Poderes", poderes);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Superhéroe guardado correctamente");

                    txtNombre.Clear();
                    cbGenero.SelectedIndex = -1;

                    for (int i = 0; i < clbPoderes.Items.Count; i++)
                    {
                        clbPoderes.SetItemChecked(i, false);
                    }

                    CargarHeroes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void CargarHeroes()
        {
            ConexionBD conexionBD = new ConexionBD();

            try
            {
                using (SqlConnection con = conexionBD.ObtenerConexion())
                {
                    string query = "SELECT * FROM Heroes";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvHeroes.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }
    }
}
