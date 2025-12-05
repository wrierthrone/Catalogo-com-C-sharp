using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colecao_11_24
{
    public class Carecas
    {
        // Atributos
        public string nome { get; set; }
        public int idade { get; set; }
        public float altura { get; set; }
        public Image imagem;
        
        public Carecas(string nome)
        {
            this.nome = nome;
        }
    }
}
