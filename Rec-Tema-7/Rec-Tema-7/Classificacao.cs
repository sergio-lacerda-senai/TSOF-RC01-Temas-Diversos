using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rec_Tema_7
{
    public class Classificacao
    {
        public string getClassificacao(int pontuacao)
        {
            if (pontuacao >= 1200) return "Mestre";
            if (pontuacao >= 750) return "Avançado";
            if (pontuacao >= 300) return "Intermediário";
            return "Iniciante";
        }

        public bool pontuacaoValida(int pontuacao)
        {
            return pontuacao >= 0 && pontuacao <= 5000;
        }
    }
}
