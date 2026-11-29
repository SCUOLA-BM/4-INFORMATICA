using System;
using System.Collections.Generic;
using System.Text;

namespace EsReGuardiePedoniBertoldoMatteo
{
    internal class CGuardia : CFigura
    {

        public CGuardia(string n) : base(n) { }

        public override void GestisciAttacco(object sender, EventArgs e)
        {
            OnMessaggio("Guardia " + Nome + " sta difendendo\n");
        }
    }
}
