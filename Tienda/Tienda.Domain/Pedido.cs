using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tienda.Domain
{
    public class Pedido
    {
        private readonly List<LineaPedido> _lineas = new();

        public List<LineaPedido> Lineas => _lineas;

        public void Agregar(Producto producto)
        => Agregar(producto, 1);

        public void Agregar(Producto producto, int cantidad)
        {

            if(cantidad <= 0)
            {
                throw new ArgumentException("La cantidad es inválida");
            }

            _lineas.Add(new LineaPedido(producto.Nombre, producto.Precio, cantidad));
        }

        public decimal Total(IDescuento descuento)
        {   
            if(_lineas.Count == 0)
            {
                throw new InvalidOperationException("El pedido no tiene líneas");
            }

            // decimal subtotal = 0;
            // foreach(var linea in _lineas)
            // {
            //     subtotal += linea.Subtotal;
            // }

            decimal subtotal = _lineas.Sum(linea => linea.Subtotal);  //Programación funcional

            decimal monto = descuento.Calcular(subtotal);

            if(monto < 0 || monto > subtotal)
            {
                throw new InvalidOperationException("El descuento es inválido");
            }

            return subtotal - monto;
        }
    }
}