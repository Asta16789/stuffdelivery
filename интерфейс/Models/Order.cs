using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace интерфейс.Models
{
    internal class Order
    {
        public int Id { get; set; }
       
        /// <summary>
        /// адрес дома
        /// </summary>
        public int ToAddress_X { get; set; }
        public int ToAddress_Y { get; set; }
        /// <summary>
        /// тэг ресторана
        /// </summary>
        public int TagRest { get; set; }
        public int Price { get; set; }
        /// <summary>
        /// 0 не в доставке 1 доставляется до рестика 2 до дома 3 доставлен
        /// </summary>
        public int Status { get; set; } //0 не в доставке 1 доставляется 2 доставлен
    }
}
