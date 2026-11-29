using System;
using System.Collections.Generic;
using System.Text;

namespace EsReGuardiePedoniBertoldoMatteo
{
    internal class CRe: CFigura
    {

        public CRe(string n) : base(n) { }

        public override void GestisciAttacco(object sender, EventArgs e)
        {
            OnMessaggio("Il Re "+ Nome + " è sotto attacco\n" );
        }

        public event EventHandler? Allerta;

        public override void GestisciCattura(object sender, string nomeCattura)
        {
            if (sender is CGestionale g && nomeCattura == Nome)
            {
                Allerta?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
