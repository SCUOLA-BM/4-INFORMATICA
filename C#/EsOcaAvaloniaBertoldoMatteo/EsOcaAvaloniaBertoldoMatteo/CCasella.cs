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
        public EventHandler Evento { get; set; }
        public string Text { get; set; }
        public ETipoCasella Tipo { get; set; }

        public CCasella(int numero)
        {
            Numero = numero;
            Text = numero.ToString();
        }

        public void Turno()
        {
            Evento?.Invoke(this, EventArgs.Empty);
        }
    }
}
