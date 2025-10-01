using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rec_Tema_3
{
    public class PesoFrete
    {
        public string classificacao(float peso)
        {
            if (peso >= 20) return "Muito pesado";
            if (peso >= 5.01 && peso <= 19.99) return "Muito pesado";
            if (peso >= 1.01 && peso <= 5) return "Médio";
            return "Leve";
        }

        public bool pesoValido(float peso)
        {
            return peso >= 0.01 && peso <= 50;
        }
    }
}
