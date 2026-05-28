using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace КУХНЯ
{
    internal class Focade
    {
        WaiterSubSystem waiterOguzok = new WaiterSubSystem();
        KitcheSubSystem subSystem = new KitcheSubSystem();
        public Focade()
        {
            waiterOguzok.WeiterOrder();
            subSystem.PrepareFood();
            waiterOguzok.AcceptPayment();
        }
    }
}
