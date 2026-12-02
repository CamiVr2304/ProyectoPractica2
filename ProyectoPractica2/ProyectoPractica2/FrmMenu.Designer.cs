/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC18
 * Fecha: 02/12/2026
 * Hora: 07:33 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace ProyectoPractica2
{
	partial class FrmMenu
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.btnPRODUCTOS = new System.Windows.Forms.Button();
			this.btnSALIDA = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// btnPRODUCTOS
			// 
			this.btnPRODUCTOS.Location = new System.Drawing.Point(70, 72);
			this.btnPRODUCTOS.Name = "btnPRODUCTOS";
			this.btnPRODUCTOS.Size = new System.Drawing.Size(144, 40);
			this.btnPRODUCTOS.TabIndex = 0;
			this.btnPRODUCTOS.Text = "PRODUCTOS";
			this.btnPRODUCTOS.UseVisualStyleBackColor = true;
			// 
			// btnSALIDA
			// 
			this.btnSALIDA.Location = new System.Drawing.Point(70, 118);
			this.btnSALIDA.Name = "btnSALIDA";
			this.btnSALIDA.Size = new System.Drawing.Size(144, 42);
			this.btnSALIDA.TabIndex = 1;
			this.btnSALIDA.Text = "SALIDA";
			this.btnSALIDA.UseVisualStyleBackColor = true;
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(30, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(228, 33);
			this.label1.TabIndex = 2;
			this.label1.Text = "MENÚ PRINCIPAL";
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(70, 42);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(144, 23);
			this.label2.TabIndex = 3;
			this.label2.Text = "PROYECTO EQUIPO";
			// 
			// FrmMenu
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
			this.ClientSize = new System.Drawing.Size(284, 185);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnSALIDA);
			this.Controls.Add(this.btnPRODUCTOS);
			this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
			this.Name = "FrmMenu";
			this.Text = "FrmMenu";
			this.ResumeLayout(false);
		}
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnSALIDA;
		private System.Windows.Forms.Button btnPRODUCTOS;
	}
}
