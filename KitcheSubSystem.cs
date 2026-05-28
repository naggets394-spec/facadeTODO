using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace КУХНЯ
{
    internal class KitcheSubSystem
    {
        Dictionary<string, bool> zones;
        public KitcheSubSystem()
        {
            zones = new Dictionary<string, bool>()
            {
                ["Кондитерская"] = true,
                ["Салаты"] = true,
                ["Бар"] = true,
                ["Горячее"] = false,
                ["Пекарня"] = true,
            };
        }
        public void PrepareFood ()
        {
            MessageBox.Show("Нужно вызвать официанта.");
            
        }
        void ClearKitchen()
        {
            Random rnd = new Random();
            switch (rnd.Next(2))
            {
                case 0:
                    MessageBox.Show("Молоко убежало. Интересно, оно вернется?");
                    break;
                case 1:
                    MessageBox.Show("На удивление все чисто. Погодите, кажется, будильник звонит...");
                    break;
            }

        }
    }
}
