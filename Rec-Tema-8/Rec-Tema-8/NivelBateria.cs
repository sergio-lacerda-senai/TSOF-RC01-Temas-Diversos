using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rec_Tema_8
{
    public class NivelBateria
    {
        public string situacao(int nivel)
        {
            if (nivel >= 81 && nivel <= 100) return "Alta";
            if (nivel >= 31 && nivel <= 80) return "Média";
            if (nivel >= 11 && nivel <= 30) return "Baixa";
            return "Crítica";
        }

        public bool nivelValido(int nivel)
        {
            return nivel >= 0 && nivel <= 100;
        }
    }
}
