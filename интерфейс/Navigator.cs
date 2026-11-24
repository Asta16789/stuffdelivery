using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace интерфейс
{
    internal class Navigator
    {
        //private Cell cashCell;
        private MyPoint Start; //начальная точка маршрута
        private bool _findingWay = false;
        private bool _exitFound = false;
        public int distance;
        public int cost;
        private Cell _cashCell = new Cell();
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
            if (Start.X >= 0 && Start.X <= FieldCell.cells.GetLength(0) - 1 && Start.Y >= 0 && Start.Y <= FieldCell.cells.GetLength(1) - 1 && Exit.X >= 0 && Exit.X <= FieldCell.cells.GetLength(0) - 1 && Exit.Y >= 0 && Exit.Y <= FieldCell.cells.GetLength(1) - 1)
            {
                if ((Start.X != Exit.X) || (Start.Y != Exit.Y))
                {
                    FieldCell.Opened = new PriorityQueue<Cell, int>();//инициализация массива открытых клеток


                    FieldCell.cells[Start.X, Start.Y].MyCost = 1;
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

        public void Search_Ending() //если 
        {

            //if (_exitFound) //если путь найден то мы начинаем запись пути в навигатор курьера   сейчас эта проверка излишняя тк нам снаружи нужна знать состояние exit found и отрисовка через указатели
                _cashCell = FieldCell.cells[Exit.X, Exit.Y];
                cost = FieldCell.cells[Exit.X, Exit.Y].AllCost;
                while ((_cashCell.MyLocalPoint.X != Start.X) || (_cashCell.MyLocalPoint.Y != Start.Y))
                {
                    distance++; //что то здесь мне не нравится 29,10,2026
                    _cashCell = FieldCell.cells[_cashCell.Previous.X, _cashCell.Previous.Y];

                }
                return;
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
    }
}
