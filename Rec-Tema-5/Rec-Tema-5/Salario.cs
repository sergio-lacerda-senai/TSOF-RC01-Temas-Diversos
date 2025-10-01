using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rec_Tema_5
{
    public class Salario
    {
        public string salario(float valor)
        {
            if (valor >= 10000) return "Muito Alto";
            if (valor >= 5000) return "Alto";
            if (valor >= 3000) return "Médio";
            if (valor >= 1500) return "Baixo";
            return "Muito baixo";
        }

        public bool salarioValido(float valor)
        {
            return (valor >= 0 && valor <= 100000);
        }
    }
}
