using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rec_Tema_1
{
    public class Notas
    {
        public string mencao(float nota)
        {
            if (nota >= 90) return "MB";
            if (nota >= 75) return "B";
            if (nota >= 50) return "R";
            return "I";
        }

        public bool aprovado(float nota)
        {
            return nota >= 5;
        }
    }
}
