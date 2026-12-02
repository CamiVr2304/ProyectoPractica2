/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC18
 * Fecha: 02/12/2026
 * Hora: 07:33 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Windows.Forms;


namespace ProyectoPractica2
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }


        void BtnProductosClick(object sender, EventArgs e)
        {
            MessageBox.Show("El apartado de productos estará disponible próximamente");
        }


        void BtnSalirClick(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Deseas salir del programa?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );


            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}