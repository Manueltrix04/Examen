using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen
{
    public partial class Tec : Form
    {
        Datos datos = new Datos();
        int id = -1;

        public Tec()
        {
            InitializeComponent();
        }

        public Tec(int id)
        {
            InitializeComponent();

            cargarCarreras();

            Datos data = new Datos();

            DataSet ds = data.getAllData("SELECT * FROM alumnos WHERE id=" + id);

            textBoxcontrol.Text = ds.Tables[0].Rows[0]["num_control"].ToString();
            textBoxnombre.Text = ds.Tables[0].Rows[0]["Nombre"].ToString();
            textBoxpaterno.Text = ds.Tables[0].Rows[0]["A_Paterno"].ToString();
            textBoxmaterno.Text = ds.Tables[0].Rows[0]["A_Materno"].ToString();

            comboBoxcarrera.SelectedItem = ds.Tables[0].Rows[0]["Carrera"].ToString();

            this.id = id;
            buttonagregar.Text = "Actualizar";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool resultado;
            Datos data = new Datos();

            if (id == -1)
            {
                string query = "INSERT INTO alumnos(num_control, Nombre, A_Paterno, A_Materno, Carrera) VALUES ('" +
                    textBoxcontrol.Text + "','" +
                    textBoxnombre.Text + "','" +
                    textBoxpaterno.Text + "','" +
                    textBoxmaterno.Text + "','" +
                    comboBoxcarrera.SelectedItem.ToString() + "')";

                resultado = data.ExecuteQuery(query);

                if (resultado)
                {
                    MessageBox.Show("Registro agregado", "Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al agregar el registro", "Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                string query = "UPDATE alumnos SET " +
                    "num_control='" + textBoxcontrol.Text +
                    "', Nombre='" + textBoxnombre.Text +
                    "', A_Paterno='" + textBoxpaterno.Text +
                    "', A_Materno='" + textBoxmaterno.Text +
                    "', Carrera='" + comboBoxcarrera.SelectedItem.ToString() +
                    "' WHERE id=" + id;

                resultado = data.ExecuteQuery(query);

                if (resultado)
                {
                    MessageBox.Show("Registro actualizado", "Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al actualizar el registro", "Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            mostrarDatos();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Tec_Load(object sender, EventArgs e)
        {
            cargarCarreras();
            mostrarDatos();
        }

        private void Tec_Activated(object sender, EventArgs e)
        {
            mostrarDatos();
        }

        private void cargarCarreras()
        {
            comboBoxcarrera.Items.Clear();
            comboBoxcarrera.Items.Add("Sistemas");
            comboBoxcarrera.Items.Add("Industrial");
            comboBoxcarrera.Items.Add("Mecatrónica");
            comboBoxcarrera.Items.Add("Gestión");
            comboBoxcarrera.Items.Add("Electrónica");

            if (comboBoxcarrera.Items.Count > 0)
                comboBoxcarrera.SelectedIndex = 0;
        }

        private void mostrarDatos()
        {
            DataSet ds = datos.getAllData(
                "SELECT id AS \"id\", num_control AS \"num_control\", " +
                "Nombre AS \"Nombre\", " +
                "A_Paterno AS \"A_Paterno\", " +
                "A_Materno AS \"A_Materno\", " +
                "Carrera AS \"Carrera\" " +
                "FROM Alumnos ORDER BY id"
            );

            if (ds != null)
            {
                Mostrar.DataSource = ds.Tables[0];
            }
            else
            {
                MessageBox.Show("Error al cargar los datos.", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttoneliminar_Click(object sender, EventArgs e)
        {
            if (Mostrar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un registro para eliminar.", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(Mostrar.SelectedRows[0].Cells["id"].Value);

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas eliminar este registro?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.No)
                return;

            Datos data = new Datos();
            bool resultado = data.ExecuteQuery("DELETE FROM alumnos WHERE id=" + id);

            if (resultado)
            {
                MessageBox.Show("Registro eliminado correctamente.", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                mostrarDatos();
            }
            else
            {
                MessageBox.Show("Error al eliminar el registro.", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void buttonmodificar_Click(object sender, EventArgs e)
        {
            if (Mostrar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un registro para modificar.", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            id = Convert.ToInt32(Mostrar.SelectedRows[0].Cells["id"].Value);
            textBoxcontrol.Text = Mostrar.SelectedRows[0].Cells["num_control"].Value.ToString();
            textBoxnombre.Text = Mostrar.SelectedRows[0].Cells["Nombre"].Value.ToString();
            textBoxpaterno.Text = Mostrar.SelectedRows[0].Cells["A_Paterno"].Value.ToString();
            textBoxmaterno.Text = Mostrar.SelectedRows[0].Cells["A_Materno"].Value.ToString();
            comboBoxcarrera.Text = Mostrar.SelectedRows[0].Cells["Carrera"].Value.ToString();
            buttonagregar.Text = "Actualizar";
        }

        private void buttonreporte_Click(object sender, EventArgs e)
        {
            Form2 asd = new Form2();
            asd.Show();
        }
    }
}
