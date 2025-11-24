using AdminEmpleados.BLL;
using AdminEmpleados.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminEmpleados
{
    public partial class Form1 : Form
    {
        EmpleadosDAL oEmpleadosDAL;
        public Form1()
        {
            oEmpleadosDAL = new EmpleadosDAL();
            InitializeComponent();

            LlenarGrid();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            bool exito = oEmpleadosDAL.Agregar(RecuperarInformacion());   

            if (exito == true) {
                MessageBox.Show("Persona Agregada con exito");
            }
            else
            {
                MessageBox.Show("No se pudo agregar a la persona a la base de datos");
            }

            LlenarGrid();
        }

        private EmpleadosBLL RecuperarInformacion()
        {
            EmpleadosBLL oEmpleadosBLL = new EmpleadosBLL();
            oEmpleadosBLL.Cedula = int.Parse(txtCedula.Text);   
            oEmpleadosBLL.Nombre = txtNombre.Text;
            oEmpleadosBLL.Apellido = txtApellido.Text;
            oEmpleadosBLL.Direccion = txtDireccion.Text;
            oEmpleadosBLL.Correo = txtCorreo.Text;

            return oEmpleadosBLL;
        }

        private void Seleccionar(object sender, DataGridViewCellMouseEventArgs e)
        {
            int indice = e.RowIndex;

            dgvEmpleados.ClearSelection();

            if (indice >= 0)
            {
                txtCedula.Text = dgvEmpleados.Rows[indice].Cells[0].Value.ToString();
                txtApellido.Text = dgvEmpleados.Rows[indice].Cells[1].Value.ToString();
                txtNombre.Text = dgvEmpleados.Rows[indice].Cells[2].Value.ToString();
                txtDireccion.Text = dgvEmpleados.Rows[indice].Cells[3].Value.ToString();
                txtCorreo.Text = dgvEmpleados.Rows[indice].Cells[4].Value.ToString();

                btnAgregar.Enabled = false;
                btnModificar.Enabled = true;
                btnBorrar.Enabled = true;
                btnCancelar.Enabled = true;
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            bool eliminado = oEmpleadosDAL.Eliminar(RecuperarInformacion());

            if (eliminado == true)
            {
                MessageBox.Show("Empleado eliminado con exito");
            }
            else
            {
                MessageBox.Show("No se pudo eliminar el empleado, no se encontro la cédula");
            }

            LlenarGrid();
            LimpiarCampos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            bool modificado = oEmpleadosDAL.Modificar(RecuperarInformacion());

            if (modificado == true)
            {
                MessageBox.Show("Empleado modificado con exito");
            }
            else
            {
                MessageBox.Show("No se pudo modificar el empleado, no se encontro la cédula");
            }

            LlenarGrid();
            LimpiarCampos();
        }

        public void LlenarGrid()
        {
            dgvEmpleados.DataSource = oEmpleadosDAL.MostrarEmpleados().Tables[0];

            dgvEmpleados.Columns[0].HeaderText = "Cédula";
            dgvEmpleados.Columns[1].HeaderText = "Apellido";
            dgvEmpleados.Columns[2].HeaderText = "Nombre";
            dgvEmpleados.Columns[3].HeaderText = "Dirección";
            dgvEmpleados.Columns[4].HeaderText = "Correo";
        }

        public void LimpiarCampos()
        {
            txtCedula.Text = "";
            txtApellido.Text = "";
            txtNombre.Text = "";
            txtDireccion.Text = "";
            txtCorreo.Text = "";


            btnAgregar.Enabled = true;
            btnModificar.Enabled = false;
            btnBorrar.Enabled = false;
            btnCancelar.Enabled = false;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}
