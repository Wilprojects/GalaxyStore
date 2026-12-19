using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tienda.Domain
{
    public static class Envio
    {
        public static int Calcular(int monto)
        {
            if(monto < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(monto));
            }
            
            return monto >= 10000 ? 0 : 1200;
        }
    }
}