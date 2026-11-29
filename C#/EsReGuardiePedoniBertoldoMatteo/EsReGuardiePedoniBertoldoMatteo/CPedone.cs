using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace EsReGuardiePedoniBertoldoMatteo
{
    internal class CPedone : CFigura
    {

        public CPedone(string n) : base(n) { }

        public override void GestisciAttacco(object sender, EventArgs e)
        {
            OnMessaggio("Pedone "+ Nome + " si sta preparando\n" );
        }
    }
}
