/*
 * Creado por SharpDevelop.
 * Usuario: Lenovo
 * Fecha: 04/12/2026
 * Hora: 10:20 p. m.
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