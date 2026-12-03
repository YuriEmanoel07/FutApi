using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FutApi.Models.Enuns;

namespace FutApi.Models
{
    public class Jogadores
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        public int Velocidade { get; set; }
        public int Idade { get; set; }
        public ClasseEnum classe { get; set; }
    }
}