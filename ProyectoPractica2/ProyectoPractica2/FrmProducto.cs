/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC19
 * Fecha: 02/12/2026
 * Hora: 08:10 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoPractica2
{
	/// <summary>
	/// Description of FrmProducto.
	/// </summary>
	public partial class FrmProducto : Form
    {
        public FrmProducto()
        {
            InitializeComponent();
        }
        public FrmProducto(Producto productoEditar)
{
    InitializeComponent();

            dgvProductos.Columns.Add("Clave", "Clave");
            dgvProductos.Columns.Add("Nombre", "Nombre");
            dgvProductos.Columns.Add("Precio", "Precio");


            dgvProductos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;


            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;


            dgvProductos.MultiSelect = false;


            MostrarProductos();
        }


        private void MostrarProductos()
        {
            dgvProductos.Rows.Clear();


            foreach (Producto p in Producto.Lista)
            {
                dgvProductos.Rows.Add(
                    p.Clave,
                    p.Nombre,
                    p.Precio
                );
            }
        }
		void BtnAgregarClick(object sender, EventArgs e)
		{
			FrmProducto formulario = new FrmProducto();


            if (formulario.ShowDialog() == DialogResult.OK)
            {
                MostrarProductos();
            }
		}
		
		void BtnModificarClick(object sender, EventArgs e)
		{
			if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un producto");
                return;
            }


            string clave = dgvProductos.CurrentRow.Cells[0].Value.ToString();


            Producto seleccionado = null;


            foreach (Producto p in Producto.Lista)
            {
                if (p.Clave == clave)
                {
                    seleccionado = p;
                    break;
                }
            }


            if (seleccionado != null)
            {
                FrmProducto formulario = new FrmProducto(seleccionado);



                if (formulario.ShowDialog() == DialogResult.OK)
                {
                    MostrarProductos();
                }
            }
		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
			 if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un producto");
                return;
            }


            string clave = dgvProductos.CurrentRow.Cells[0].Value.ToString();


            DialogResult respuesta = MessageBox.Show(
                "¿Deseas eliminar el producto " + clave + "?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );


            if (respuesta == DialogResult.Yes)
            {
                for (int i = 0; i < Producto.Lista.Count; i++)
                {
                    if (Producto.Lista[i].Clave == clave)
                    {
                        Producto.Lista.RemoveAt(i);
                        break;
                    }
                }


                MostrarProductos();
                MessageBox.Show("Producto eliminado correctamente");
            }
		}
		
		void BtnRegresarClick(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
