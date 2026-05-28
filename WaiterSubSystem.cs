using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace КУХНЯ
{
    internal class WaiterSubSystem
    {
        string name;
        string post;
        bool status;
        int orderNum;
        Random random = new Random(); 
        public WaiterSubSystem()
        {
            name = "Огузок";
            post = "официант";
            status = true;
        }
        public void WeiterOrder()
        {

            if (status)
            {
                orderNum = random.Next(1, 101);
                MessageBox.Show($"Официант принимает заказ {orderNum}");
                status = false;
                SendTokitchen();
            }
            else 
            {
                MessageBox.Show("Официант временно занят"); 
                status = true;
            }

        }
        void SendTokitchen()
        {
            MessageBox.Show($"Заказ {orderNum} передан на кухню. Ожидайте {random.Next(10, 61)} минут.");
        }
        public void BringOrderBack()
        {
            MessageBox.Show("Заказ готов! ПРиятного аппетита бон аппетит кароче");
            AcceptPayment();
        }

        public void AcceptPayment()
        {
            MessageBox.Show($"Чек на сумму {random.Next(250, 5001)} рублей.");
            Cleartable();
        }
        void Cleartable()
        {
            MessageBox.Show("Заказ готов! ПРиятного аппетита бон аппетит кароче");
        }
    }
}
