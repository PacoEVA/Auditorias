using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auditorias
{
    public class Usuario
    {   
        private readonly int _nextId = 1;
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Ip { get; set; } = string.Empty;

        public Usuario(string name, string ip)
        {
            Name = name;
            Ip = ip;

        }

    }
}
