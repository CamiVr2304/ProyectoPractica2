/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC17
 * Fecha: 02/12/2026
 * Hora: 07:17 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;


namespace Producto
{
	using System.Collections.Generic;


namespace ProyectoEquipo
{
    public class Producto
    {
        public string Clave { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }


        public static List<Producto> Lista =
            new List<Producto>();
    }
}
	public partial class FrmProducto : Form
    {
        ProyectoEquipo.Producto ProductoEditar;


        public FrmProducto()
        {
            InitializeComponent();
            ProductoEditar = null;
        }


        public FrmProducto(ProyectoEquipo.Producto producto)
        {
            InitializeComponent();


            ProductoEditar = producto;


            txtClave.Text = producto.Clave;
            txtNombre.Text = producto.Nombre;
            txtPrecio.Text = producto.Precio.ToString();


            txtClave.Enabled = false;
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            decimal precio;


            if (txtClave.Text == "" ||
                txtNombre.Text == "" ||
                txtPrecio.Text == "")
            {
                MessageBox.Show("Completa todos los campos");
                return;
            }


            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0)
            {
                MessageBox.Show("Escribe un precio válido");
                return;
            }


            if (ProductoEditar == null)
            {
                foreach (ProyectoEquipo.Producto p in ProyectoEquipo.Producto.Lista)
                {
                    if (p.Clave == txtClave.Text)
                    {
                        MessageBox.Show("Esa clave ya existe");
                        return;
                    }
                }


               ProyectoEquipo.Producto nuevo = new ProyectoEquipo.Producto();


                nuevo.Clave = txtClave.Text;
                nuevo.Nombre = txtNombre.Text;
                nuevo.Precio = precio;

                ProyectoEquipo.Producto.Lista.Add(nuevo);


                MessageBox.Show("Producto agregado");
            }
            else
            {
                ProductoEditar.Nombre = txtNombre.Text;
                ProductoEditar.Precio = precio;


                MessageBox.Show("Producto modificado");
            }


            this.DialogResult = DialogResult.OK;
            this.Close();
        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}