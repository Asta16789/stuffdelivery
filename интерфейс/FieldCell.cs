using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace интерфейс
{
    internal static class FieldCell
    {
        static private int _xCells = 150;
        static private int _yCells = 150;
        static private int[] massive = { 1, 999, 3, 4, 20, 2 };
        //static public List<MyPoint> CurrentRobotWay = new List<MyPoint>(); //01.12.26 добавил новый лист чисто для робота, поэтому односвязный и чисто координаты, стоимость ему не надо считать, я ее верну сам
        static private Random rd = new Random();
        static private string _origSource = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Field.txt");
        static public PriorityQueue<Cell, int> Opened;
        static public Cell[,] cells = new Cell[_xCells, _yCells]; //x первый у второй
        static public bool MapReady { get; private set; } = false; //уже бесполезно но пока не удаляю
        static public void Change_MapReady()
        {
            MapReady = !MapReady;
        }
        public static void CreateField()
        {
            SettingRandomField();
            SaveField();
        }
        /// <summary>
        /// очищает клетки после прошлой работы навигатора
        /// </summary>
        public static void ClearOpened()
        {
            Opened = new PriorityQueue<Cell, int>();

            for (int x = 0; x < cells.GetLength(0); x++)
            {
                for (int y = 0; y < cells.GetLength(1); y++)
                {
                    Cell cell = cells[x, y];

                    cell.AllCost = 0;
                    cell.Distance = 0;
                    cell.Function = 0;
                    cell.State = 0;
                    cell.Previous.Clearing();
                }
            }
        }
        public static void SettingRandomField() //абсолютный рандом без проц генерации в будущем надо будет сделать тоже самое как в ReadField и 2 метода объединить в 1
        {
            for (int x = 0; x < cells.GetLength(0); x++)
            {
                for (int y = 0; y < cells.GetLength(1); y++)
                {
                    cells[x, y] = new Cell(massive[rd.Next(0, 2)], x, y); //здесь меняем Next если хотим добавить элементы
                }
            }
        }
        /// <summary>
        /// 29.10.26 если не находятся в открытых клетках хоть одной подходящей то hasways = false
        /// метод проходится по PriorutyQueue с открытыми клетками и выбирает с самой низкой ценой
        /// </summary>
        /// <param name="hasWays"></param>
        /// <returns></returns>
        static public Cell SearchNewActive(ref bool hasWays)
        {
            if (Opened.Count > 0)
            {
                hasWays = true;
                Cell cell = new Cell();
                int priority;
                while (Opened.TryDequeue(out cell, out priority))
                {
                    if (cell.State == 2 )
                    {
                        continue;
                    }
                    else if (priority != cell.Function)
                    {
                        continue;
                    }
                    return cell;

                }
            }
            hasWays = false;
            return null;
        }
        /// <summary>
        /// сохраняет поле клеток MyCost в Data,
        /// </summary>
        static public void SaveField() 
        {
            string[] lines = new string[cells.GetLength(1)+1];
            string row = string.Empty;
            lines[0] = (cells.GetLength(0)).ToString() + " " + cells.GetLength(1);
            for (int y = 0; y < cells.GetLength(1); y++)
            {
                row = string.Empty;
                for (int x = 0; x < cells.GetLength(0); x++)
                {
                    row += cells[x, y].MyCost.ToString() + " ";
                }
                row = row.TrimEnd();
                lines[y+1] = row;
            }
            File.WriteAllLines(_origSource, lines);
        }

        /// <summary>
        /// читает поле из сохраненного файла, либо стандартный Field.txt либо из конкретного path возвращает 1 если путь нечитаем и 0 если читаем+ сразуменяет поле на нужное
        /// </summary>
        static public int ReadField(string path = "")
        {
            if (path == String.Empty || !File.Exists(path))
            {
                path = _origSource;
            }
            string[] lines = File.ReadAllLines(path); //проблема если я захочу делать поле не только 15 на 15 то будет ошибка так что надо скорее всего
            if (lines.Length != _yCells+1 || (_yCells == 0 || _xCells == 0))
            {
                return 1;
            }

            string[] size = lines[0].Split();
            if (size.Length != 2 || !int.TryParse(size[0], out _xCells) || !int.TryParse(size[1], out _yCells))
            {
                return 2;
            }
            //bool empty = (cells[0, 0] == null) ? true : false;
            string[] row;
            for (int y = 0; y < cells.GetLength(1); y++)
            {
                row = lines[y + 1].Split();
                if (row.Length != cells.GetLength(0))
                {
                    return 3;
                }
                for (int x = 0; x < cells.GetLength(0); x++)
                {
                    if(int.TryParse(row[x], out int number))
                    {
                            cells[x, y] = new Cell(number, x, y);
                    }
                    else
                    {
                        return 4;
                    }
                }
            }
            return 0;
        }

    }
}
