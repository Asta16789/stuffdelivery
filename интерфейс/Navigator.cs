using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace интерфейс
{
    internal class Navigator
    {
        //private JsonNode json = JsonNode.Parse(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Data.json")));
        private MyPoint Start; //начальная точка маршрута
        private bool _findingWay = false;
        
        public int distance;
        public int cost { get; private set; }
        private Cell cashcell = new Cell();
        public void MakeStart(MyPoint point)
        {
            Start = point;
        }
        public MyPoint TakeStart()
        {
            return Start;
        }

        private MyPoint Exit; //конечная точка маршрута
        public void MakeExit(MyPoint point)
        {
            Exit = point;
        }
        public MyPoint TakeExit()
        {
            return Exit;
        }
        /// <summary>
        /// начало работы навигатора, инициализация, проглатывание первой рабочей клетки,
        /// весь цикл спрятанный в методах до самого конца нахождения пути
        /// 0 - успешное выполнение
        /// 1 - путь не найден
        /// 2 - некорректные координаты 
        /// 0 - старт совпадает с финишем не должно быть проблемой
        /// </summary>
        public int StartFindingWay() 
        {
            distance = 0;
            FieldCell.ClearOpened();
            if (Start.X >= 0 && Start.X <= FieldCell.cells.GetLength(0) - 1 && Start.Y >= 0 && Start.Y <= FieldCell.cells.GetLength(1) - 1 && Exit.X >= 0 && Exit.X <= FieldCell.cells.GetLength(0) - 1 && Exit.Y >= 0 && Exit.Y <= FieldCell.cells.GetLength(1) - 1)
            {
                if ((Start.X != Exit.X) || (Start.Y != Exit.Y))
                {
                    if(FieldCell.cells[Start.X, Start.Y].MyCost > 100 && FieldCell.cells[Exit.X, Exit.Y].MyCost > 100)
                        return 2;

                    FieldCell.cells[Start.X, Start.Y].AllCost = 1;
                    FieldCell.cells[Start.X, Start.Y].Function = CalculateDistance(Start);

                    AddToOpen(Start);
                    GoIteration(Start);
                    Cell cell = FieldCell.SearchNewActive(ref _findingWay);
                    while (_findingWay)
                    {
                        if ((cell.MyLocalPoint.X == Exit.X) && (cell.MyLocalPoint.Y == Exit.Y))
                        {
                            //_exitFound = true;
                            Search_Ending();
                            return 0;
                        }
                        GoIteration(cell.MyLocalPoint);
                        cell = FieldCell.SearchNewActive(ref _findingWay);
                    }
                    Search_Ending();
                    return 0;
                }
                return 3;
            }
            return 2;
        }
        /// <summary>
        /// конец поиска пути, выдает роботу список пути считает хз зачем дистанцию
        /// </summary>
        public void Search_Ending() 
        {
            LinkedList<MyPoint> _currentWay = new LinkedList<MyPoint>();

            cashcell = FieldCell.cells[Exit.X, Exit.Y];
            if(cashcell != null)
            {
                while ((cashcell != null) && ((cashcell.MyLocalPoint.X != Start.X) || (cashcell.MyLocalPoint.Y != Start.Y)))
                {
                    _currentWay.AddFirst(cashcell.MyLocalPoint);
                    distance++; //что то здесь мне не нравится 29,10,2026
                    cashcell = FieldCell.cells[cashcell.Previous.X, cashcell.Previous.Y];
                }//нет действий при cash == null
                _currentWay.AddFirst(cashcell.MyLocalPoint);
            }
            Robot.SetWay(_currentWay);
            cost = FieldCell.cells[Exit.X, Exit.Y].AllCost * 4;

            //File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Data.json"), json.ToJsonString());
        }
        /// <summary>
        /// проверяет клетку на то что у нее уже записан лучший Previous по сравнению с активной клеткой
        /// должны попадать уже клетки   open/// </summary>
        /// <param name="x"> указываем порядок из массива прост </param>
        /// <param name="y"></param>
        public void CheckLeastWayToCell(MyPoint Active, MyPoint Next)
        {
            Cell active = FieldCell.cells[Active.X, Active.Y];
            Cell next = FieldCell.cells[Next.X, Next.Y];
            int activeFunction = active.AllCost + next.MyCost + next.Distance;
            if ((next.State == 1) && (activeFunction < next.Function))
            {
                next.Previous = Active;
                next.AllCost = activeFunction - next.Distance;
                next.Function = activeFunction;
                FieldCell.Opened.Enqueue(next, next.Function);
            }
        }
        /// <summary>
        /// итерация активной клетки, проверяет соседние клетки на возможность пройти в них, если клетка уже открыта проверяет не лучше ли путь через активную клетку
        /// </summary>
        /// <param name="Active"></param>
        public void GoIteration(MyPoint Active)
        {
            Cell cell;
            //bool[,] directions = new bool[2, 2]{ если будет время то можно сократить 4 перебора в один цикл, но пока так
            //    { true, true},
            //    { true, true}};

            if (Active.Y < FieldCell.cells.GetLength(1) - 1) //GetLength(0) это Х, а  1 - Y
            {
                
                cell = FieldCell.cells[Active.X, Active.Y + 1];
                if (cell.MyCost < 100)
                {
                    if (cell.State == 0)
                    {
                        cell.Distance = CalculateDistance(cell.MyLocalPoint);
                        CalculateAllCost(Active, cell.MyLocalPoint);
                        CalculateFunctionWithLastCell(Active, cell.MyLocalPoint);

                        AddToOpen(cell.MyLocalPoint);
                        cell.State = 1;
                        cell.Previous = Active;
                    }
                    else if (cell.State == 1)
                    {
                        CheckLeastWayToCell(Active, cell.MyLocalPoint);
                    }
                }
            }
            if (Active.Y > 0)
            {
                cell = FieldCell.cells[Active.X, Active.Y - 1];
                if (cell.MyCost < 100)
                {
                    if (cell.State == 0)
                    {
                        cell.Distance = CalculateDistance(cell.MyLocalPoint);
                        CalculateAllCost(Active, cell.MyLocalPoint);
                        CalculateFunctionWithLastCell(Active, cell.MyLocalPoint);

                        AddToOpen(cell.MyLocalPoint);
                        cell.State = 1;
                        cell.Previous = Active;
                    }
                    else if (cell.State == 1)
                    {
                        CheckLeastWayToCell(Active, cell.MyLocalPoint);
                    }
                }
            }
            if (Active.X < FieldCell.cells.GetLength(0) - 1)
            {
                cell = FieldCell.cells[Active.X + 1, Active.Y];
                if (cell.MyCost < 100)
                {
                    if (cell.State == 0)
                    {
                        cell.Distance = CalculateDistance(cell.MyLocalPoint);
                        CalculateAllCost(Active, cell.MyLocalPoint);
                        CalculateFunctionWithLastCell(Active, cell.MyLocalPoint);

                        AddToOpen(cell.MyLocalPoint);
                        cell.State = 1;
                        cell.Previous = Active;
                    }
                    else if (cell.State == 1)
                    {
                        CheckLeastWayToCell(Active, cell.MyLocalPoint);
                    }
                }
            }
            if (Active.X > 0)
            {
                cell = FieldCell.cells[Active.X - 1, Active.Y];
                if (cell.MyCost < 100)
                {
                    if (cell.State == 0)
                    {
                        cell.Distance = CalculateDistance(cell.MyLocalPoint);
                        CalculateAllCost(Active, cell.MyLocalPoint);
                        CalculateFunctionWithLastCell(Active, cell.MyLocalPoint);

                        AddToOpen(cell.MyLocalPoint);

                        cell.State = 1;
                        cell.Previous = Active;
                    }
                    else if (cell.State == 1)
                    {
                        CheckLeastWayToCell(Active, cell.MyLocalPoint);
                    }
                }
            }
            FieldCell.cells[Active.X, Active.Y].State = 2;
        }
        /// <summary>
        /// добавляет клетку в  FieldCell OpenList
        /// </summary>
        /// <param name="point"></param>
        private void AddToOpen(MyPoint point)
        {
            FieldCell.Opened.Enqueue(FieldCell.cells[point.X, point.Y], FieldCell.cells[point.X, point.Y].Function);
        }
        /// <summary>
        /// считает расстояние до цели
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        private int CalculateDistance(MyPoint point) 
        {
            return FieldCell.cells[point.X, point.Y].Distance = Math.Abs(point.X - Exit.X) + Math.Abs(point.Y - Exit.Y);
        }
        /// <summary>
        /// считает функцию F. next - клетка в которой мы считаем функцию active - клетка из которой мы пришли(активная клетка)
        /// </summary>
        /// <param name="active"></param>
        /// <param name="next"></param>
        private void CalculateFunctionWithLastCell(MyPoint Active, MyPoint Next) 
        {
            Cell active = FieldCell.cells[Active.X, Active.Y];
            Cell next = FieldCell.cells[Next.X, Next.Y];
            next.Function = active.AllCost + next.MyCost + next.Distance;
        }
        public void CalculateAllCost(MyPoint Active, MyPoint Next)
        {
            FieldCell.cells[Next.X, Next.Y].AllCost = FieldCell.cells[Next.X, Next.Y].MyCost + FieldCell.cells[Active.X, Active.Y].AllCost;
        }
        
    }
}
