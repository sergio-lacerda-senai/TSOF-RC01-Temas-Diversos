using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rec_Tema_4
{
    public class Temperatura
    {
        public string temperatura(int graus)
        {
            if (graus >= 25) return "Quente";
            if (graus <= 10) return "Frio";
            return "Agradável";
        }

        public bool temperaturaValida(int graus)
        {
            return graus >= -5 && graus <= 40;
        }
    }
}
