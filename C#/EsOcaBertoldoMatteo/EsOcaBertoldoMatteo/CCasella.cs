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
        public EventHandler Evento;
        public ETipoCasella? Tipo { get; set; }

        public CCasella(int numero) //il numero arriva dal tabellone: prima c'era un contatore static condiviso
        {
            Numero = numero;
        }

        public void Turno()
        {
            Evento?.Invoke(this, EventArgs.Empty);
        }
    }
}
