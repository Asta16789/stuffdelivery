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
        private JsonNode json = JsonNode.Parse(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Data.json")));
        /// <summary>
        /// в начале поиска мы присваиваем Exit Mycost=1 чтобы не было ошибок что exit просто не взялся в обработку, затем возвращаем настоящую цену, для этого и эта переменная
        /// </summary>
        private int _realCostExit;
        /// <summary>
        /// в начале поиска мы присваиваем Start Mycost=1 чтобы не было ошибок что exit просто не взялся в обработку, затем возвращаем настоящую цену, для этого и эта переменная
        /// </summary>
        private int _realCostStart;
        //private Cell cashCell;
        private MyPoint Start; //начальная точка маршрута
        private bool _findingWay = false;
        private bool _exitFound = false;
        
        public int distance;
        public int cost;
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
        //тесты: 1 тест
        //на вход подаем правильный старт и выход    старт 00 выход 22   поле   3 на 3 итог: праивльное поле, вывод 0
        //на вход подаем неправильный старт или выход   старт -1 0 выход 2 2 поле 3 на 3 итог: вывод 2
        //на вход подаем поле с зданиями перекрывающими путь   ожидание: будет получено сообщение что пути нет некорректные данные итог: ошибка программы, нужно исправить
        //на вход подаем старт==финишу ожиидание: программа не будет работать итог: программа выводит неправильность но работает
        /// <summary>
        /// начало работы навигатора, инициализация, проглатывание первой рабочей клетки,
        /// весь цикл спрятанный в методах до самого конца нахождения пути
        /// 0 - успешное выполнение
        /// 1 - путь не найден
        /// 2 - некорректные координаты 
        /// 3 - старт совпадает с финишем
        /// </summary>
        public int StartFindingWay() 
        {
            distance = 0;
            _exitFound = false;
            FieldCell.ClearOpened();
            if (Start.X >= 0 && Start.X <= FieldCell.cells.GetLength(0) - 1 && Start.Y >= 0 && Start.Y <= FieldCell.cells.GetLength(1) - 1 && Exit.X >= 0 && Exit.X <= FieldCell.cells.GetLength(0) - 1 && Exit.Y >= 0 && Exit.Y <= FieldCell.cells.GetLength(1) - 1)
            {
                if ((Start.X != Exit.X) || (Start.Y != Exit.Y))
                {
                    _realCostStart = FieldCell.cells[Start.X, Start.Y].MyCost;
                    FieldCell.cells[Start.X, Start.Y].MyCost = 1;
                    _realCostExit = FieldCell.cells[Exit.X, Exit.Y].MyCost;
                    FieldCell.cells[Exit.X, Exit.Y].MyCost = 1;

                    FieldCell.cells[Start.X, Start.Y].AllCost = 1;
                    FieldCell.cells[Start.X, Start.Y].Function = CalculateDistance(Start);

                    AddToOpen(Start);
                    GoIteration(Start);
                    Cell cell = FieldCell.SearchNewActive(ref _findingWay);
                    if (!_findingWay ) // if(cell != null)
                    {
                        if (_exitFound) //29.10.26 считаю что проверкой на выход можно пренебречь тк 
                        {
                            Search_Ending();
                            return 0;
                        }
                        return 1;
                    }
                    do
                    {
                        GoIteration(cell.MyLocalPoint);
                        cell = FieldCell.SearchNewActive(ref _findingWay);
                        if (!_findingWay) // if(cell != null)
                        {
                            if (_exitFound) //29.10.26 считаю что проверкой на выход можно пренебречь тк 
                            {
                                Search_Ending();
                                return 0;
                            }
                            return 1;
                        }
                    } while ((cell.MyLocalPoint.X != Exit.X) || (cell.MyLocalPoint.Y != Exit.Y)); //вот здесь проблема какая то точно есть все таки ее нет ноя так оставлю
                    _exitFound = true;
                    Search_Ending();
                    return 0;
                }
                else
                {
                    return 3;
                }
            }
            else
            {
                return 2;
            }
        }
        /// <summary>
        /// конец поиска пути, выдает роботу список пути считает хз зачем дистанцию
        /// </summary>
        public void Search_Ending() //если 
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
            FieldCell.cells[Exit.X, Exit.Y].MyCost = _realCostExit;
            FieldCell.cells[Start.X, Start.Y].MyCost = _realCostStart;

            Robot.SetWay(_currentWay);

            cost = FieldCell.cells[Exit.X, Exit.Y].AllCost;
            json["Delivery"]["PriceDelivery"] = cost*4; //также мб надо будет хранить дистанцию но пока не вижу смысла

            File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Data.json"), json.ToJsonString());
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
        public void GoIteration(MyPoint Active)//итерация активной клетки
        {
            Cell cell;
            
            if (Active.Y < FieldCell.cells.GetLength(1) - 1) //GetLength(0) это Х, а  1 - Y
            {
                
                cell = FieldCell.cells[Active.X, Active.Y + 1]; //вот эти 4 перебора надо вынести в 1 цикл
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
        public void AddToOpen(MyPoint point)//добавляет клетку в OpenList
        {
            FieldCell.Opened.Enqueue(FieldCell.cells[point.X, point.Y], FieldCell.cells[point.X, point.Y].Function);
        }

        public void AddToClose(MyPoint point) //закрывает обработанную клетку
        {
            FieldCell.cells[point.X, point.Y].State = 2;
        }

        public int CalculateDistance(MyPoint point) //считает расстояние до цели
        {
            return FieldCell.cells[point.X, point.Y].Distance = Math.Abs(point.X - Exit.X) + Math.Abs(point.Y - Exit.Y);
        }
        /// <summary>
        /// next - клетка в которой мы считаем функцию active - клетка из которой мы пришли(активная клетка)
        /// </summary>
        /// <param name="active"></param>
        /// <param name="next"></param>
        public void CalculateFunctionWithLastCell(MyPoint Active, MyPoint Next)//считает функцию F 
        {
            Cell active = FieldCell.cells[Active.X, Active.Y];
            Cell next = FieldCell.cells[Next.X, Next.Y];
            next.Function = active.AllCost + next.MyCost + next.Distance;
        }
        public void CalculateFunction(Cell cell)//считает функцию F 
        {
            cell.Function = cell.AllCost + cell.Distance;
        }
        public void CalculateAllCost(MyPoint Active, MyPoint Next)
        {
            FieldCell.cells[Next.X, Next.Y].AllCost = FieldCell.cells[Next.X, Next.Y].MyCost + FieldCell.cells[Active.X, Active.Y].AllCost;
        }
        /// <summary>
        /// выдает возможно пустую последовательность пути, нужна проверка извне, принимает последнюю клетку(exit) и движется пока не достигнет старта
        /// </summary>
        /// <param name="exit"></param>
        /// <returns></returns>
        public LinkedList<MyPoint> Buildpath(MyPoint exit) //возможно лишнее
        {
            LinkedList<MyPoint> way = new LinkedList<MyPoint>();
            MyPoint cash = exit;
            if (FieldCell.cells[cash.X, cash.Y] != null)
            {
                way.AddFirst(cash);
                while (FieldCell.cells[cash.X, cash.Y].MyLocalPoint.X != Start.X && FieldCell.cells[cash.X, cash.Y].MyLocalPoint.Y != Start.Y)
                {
                    cash = FieldCell.cells[cash.X, cash.Y].Previous;
                    way.AddFirst(cash);
                }
                way.AddFirst(cash);
            }
            return way;
        }
    }
}
