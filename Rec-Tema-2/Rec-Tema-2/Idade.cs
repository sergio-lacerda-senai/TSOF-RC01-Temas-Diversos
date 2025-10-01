using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rec_Tema_2
{
    public class Idade
    {
        public string faixaEtaria(int idade)
        {
            if (idade >= 60) return "Idoso";
            if (idade >= 18 && idade <= 59) return "Adulto";
            if (idade >= 13 && idade <= 17) return "Adolescente";
            return "Criança";
        }

        public bool idadeValida(int idade)
        {
            return idade >= 0 && idade <= 130;
        }
    }
}
