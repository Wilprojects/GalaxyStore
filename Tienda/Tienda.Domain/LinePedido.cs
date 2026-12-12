using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tienda.Domain
{
    public record LinePedido(string Nombre, decimal Precio, int Cantidad)
    {
        public decimal Subtotal => Precio * Cantidad;
    }
}