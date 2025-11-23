using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auditorias
{
    public class Auditoria
    {
        private readonly string _ruta;

        public Auditoria(string ruta)
        {
            string carpeta = Path.GetDirectoryName(ruta)!;
            if (!Directory.Exists(carpeta)){
                Directory.CreateDirectory(carpeta);
            }
            
            _ruta = ruta;
            Console.WriteLine(_ruta);
        }

        public void Log(string msg)
        {
            using (var writer = new StreamWriter(_ruta, append: true))
            {
                writer.WriteLine(msg);
            }

        }


    }
}
