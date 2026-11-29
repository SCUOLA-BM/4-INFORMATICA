using System;
using System.Collections.Generic;
using System.Text;

namespace EsReGuardiePedoniBertoldoMatteo
{
    public abstract class CFigura
    {
        public string Nome { get; set; }

        public CFigura(string n)
        {
            Nome = n;
        }

        public event EventHandler<string>? Messaggio;

        public virtual void GestisciCattura(object sender, string nomeCattura)
        {
            if(sender is CGestionale g && nomeCattura == Nome)
            {
                g.Attacca -= GestisciAttacco;
                g.Cattura -= GestisciCattura;
            }
        }

        public virtual void GestisciAttacco(object sender, EventArgs e)
        {
            Messaggio?.Invoke(this, "");
        }

        protected void OnMessaggio(string e)
        {
            Messaggio?.Invoke(this, e); //scateno evento
        }

    }
}
