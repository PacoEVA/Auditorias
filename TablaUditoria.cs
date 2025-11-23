using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auditorias
{
    public class TablaUditoria
    {
        private readonly int _nextId = 1;
        private int Id { get; set; }

        public Usuario Usuario { get; set; }

        public DateTime FechaAccion { get; set; } = DateTime.Now;

        public string Ip { get; set; } = string.Empty;

        public TablaUditoria(Usuario usuario)
        {
            Id = _nextId++;
            Usuario = usuario;
            Ip = usuario.Ip;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Usuario: {Usuario.Name}, Fecha: {FechaAccion}, Ip: {Ip}";
        }
    }
}
