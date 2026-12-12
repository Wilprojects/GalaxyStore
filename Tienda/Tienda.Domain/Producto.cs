using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tienda.Domain
{
    public class Producto
    {
        public string Nombre { get; }
        public decimal Precio { get; private set; }

        public Producto(string nombre, decimal precio)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("Nombre requerido");
            Nombre = nombre;
            CambiarPrecio(precio);
        }

        public void CambiarPrecio(decimal precio)
        {
            if (precio <= 0) throw new ArgumentException("Precio inválido");
            Precio = precio;
        }
    }
}