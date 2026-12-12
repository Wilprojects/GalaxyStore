using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tienda.Domain
{
    public interface IDescuento
    {
        decimal Calcular(decimal total);
    }

    public class SinDescuento : IDescuento
    {
        public decimal Calcular(decimal total)
        {
            return 0m;
        }
    }

    public class DescuentoDiezPorCiento : IDescuento
    {
        public decimal Calcular(decimal total)
        {
            return total * 0.1m;
        }
    }
}