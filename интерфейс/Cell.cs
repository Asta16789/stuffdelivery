using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace интерфейс
{
    enum CellState
    {
        Road = 1,
        Bridge = 2,
        Green = 3,
        Sand = 4,
        Water = 20,
        Building = 999
    }
    internal class Cell
    {
        /// <summary>
        /// Position of the previous cell in the path     объявляется при обработке клетки
        /// </summary>
        public MyPoint Previous;

        /// <summary>
        /// 0 - NotSearched, 1 - Opened, 2 - Closed   объявляется при создании поля. меняется сначала при обработке клетки затем в случае когда становится активной
        /// </summary>
        public byte State;

        /// <summary>
        /// Function = AllCost + ManhattanDistance    объявляется при обработке клетки
        /// </summary>
        public int Function;
        /// <summary>
        /// тип клетки который работ должен считать, от типа клетки зависит цена прохождения цвет отображения и шанс появляения препятствия
        /// бывают клетки типа: дорога трава песок вода здание 
        /// </summary>
        public CellState TypeOfCell;

        
        /// <summary>
        /// объявляется при создании поля
        /// </summary>
        public MyPoint MyLocalPoint;

        /// <summary>
        /// стоимость самой клетки             объявляется при создании поля
        /// </summary>
        public int MyCost;

        /// <summary>
        /// стоимость пути до клетки       объявляется при обработке клетки
        /// </summary>
        public int AllCost;

        /// <summary>
        /// Ивристическая дистанция по Манхеттену      объявляется при обработке клетки
        /// </summary>
        public int Distance;

        //public Cell(int myValue)
        //{
        //    MyCost = myValue;
        //}
        public Cell(int typeOfCell, int xposition, int yposition)
        {
            TypeOfCell = (CellState)typeOfCell;
            MyCost = typeOfCell * 1;
            MyLocalPoint = new MyPoint(xposition, yposition);
            State = 0;
            Function = 0;
            Distance = 0;
            AllCost = 0;
            
        }
        //public void ReWriteCell(int typeOfCell/*, int xposition, int yposition*/)
        //{
        //    TypeOfCell = (CellState)typeOfCell;
        //    MyCost = typeOfCell * 1;
        //    State = 0;
        //}
        /// <summary>
        /// проверь что этот конструктор не используется при 
        /// </summary>
        public Cell()
        {

        }
    }
    public struct MyPoint
    {
        public int X;
        public int Y;
        public MyPoint(int x, int y)
        {
            X = x;
            Y = y;
        }
        /// <summary>
        /// 2 варианта: сделать nullable type или как то проверять на правильность предыдущей клетки тк default = (0;0)
        /// </summary>
        public void Clearing()
        {
            X = 0;
            Y = 0;
        }
    }
}
