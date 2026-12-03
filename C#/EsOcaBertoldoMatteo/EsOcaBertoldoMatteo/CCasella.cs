using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsOcaBertoldoMatteo
{
    public class CCasella
    {
        public int Numero { get; set; }
        private static int num = 0;
        public EventHandler Evento;
        public ETipoCasella? Tipo { get; set; }

        public CCasella()
        {
            Numero = num;
            num++;
        }

        public void Turno()
        {
            Evento?.Invoke(this, EventArgs.Empty);
        }
    }
}
