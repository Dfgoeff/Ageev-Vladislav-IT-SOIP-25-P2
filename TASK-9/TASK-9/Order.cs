using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASK_9
{
    internal class Order
    {
        public int Id;
        public string CustomerName;
        public int ProductId;
        public int Quantity;

        public Order(int Id,string CustomerName,int ProductId,int Quantity)
        {
            this.Id = Id;
            this.CustomerName = CustomerName;
            this.ProductId = ProductId;
            this.Quantity = Quantity;
        }
    }
}
