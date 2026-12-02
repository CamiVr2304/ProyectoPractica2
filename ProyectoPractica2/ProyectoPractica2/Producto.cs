/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC19
 * Fecha: 02/12/2026
 * Hora: 08:33 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;


namespace ProyectoPractica2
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