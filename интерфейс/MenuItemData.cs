using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace интерфейс
{
    public class MenuItemData : INotifyPropertyChanged
    {
        public string Name { get; private set; }
        public int Price { get; private set; }
        public string ImagePath { get; private set; }

        public int TagRest { get; private set; }

        public event PropertyChangedEventHandler PropertyChanged;
        public int Quantity { get; private set; } = 0;

        public MenuItemData( string name, int price, string imagePath, int tag)
        {
            TagRest = tag;
            Name = name;
            Price = price;
            ImagePath = imagePath;
        }
        public void ChangeQuantity(int number)
        {
            if(Quantity + number > -1 && Quantity + number < 100)
            {
                this.Quantity += number;
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Quantity"));
        }
        //public void TakePrice(ref int newPrice)
        //{
        //    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Price"));
        //}
    }
}
