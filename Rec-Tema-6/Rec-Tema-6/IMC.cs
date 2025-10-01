using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rec_Tema_6
{
    public class IMC
    {
        public string classificacao(float imc)
        {
            if (imc >= 40) return "Obesidade III";
            if (imc >= 35 && imc <= 39.9) return "Obesidade II";
            if (imc >= 30 && imc <= 34.9) return "Obesidade I";
            if (imc >= 25 && imc <= 29.9) return "Sobrepeso";
            if (imc >= 18.5 && imc <= 24.9) return "Peso Normal";
            return "Abaixo do peso";
        }

        public bool imcValido(float imc)
        {
            return imc > 0 && imc <= 50;
        }
    }
}
