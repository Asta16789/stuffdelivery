using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace интерфейс
{
    internal class ProcGeneration
    {
        private Random _rand = new Random();
        private int _minStep = 15; // Минимальная ширина квартала
        private int _maxStep = 30; // Максимальная ширина квартала
        private int _roadWidth = 2; // Ширина главной дороги

        // 1 - дорога  2 - мост  3 - зелень  4 - песок  20 - вода  999 - здание

        private void fillMapBuild(int[,] map, int width, int height)
        {
            for (int i = 0; i < width; i++)
            {
                for (int o = 0; o < height; o++)
                {
                    map[i, o] = 999;
                }
            }
        }

        private List<int> getRandomRoadCords(int size)
        {
            List<int> cords = new List<int>();
            cords.Add(0);

            int lastPos = 0;

            while (lastPos < size - _maxStep)
            {
                int step = _rand.Next(_minStep, _maxStep + 1);
                lastPos += step;

                if (lastPos < size - _minStep)
                {
                    cords.Add(lastPos);
                }
            }
            cords.Add(size - _roadWidth);

            return cords;
        }

        private void doVerticalRoad(int[,] map, int width, int height, List<int> roadsX)
        {
            for (int i = 0; i < roadsX.Count; i++)
            {
                int startCordX = roadsX[i];

                for (int o = 0; o < _roadWidth; o++)
                {
                    int x = startCordX + o;
                    if (x < width)
                    {
                        for (int y = 0; y < height; y++)
                        {
                            map[x, y] = 1;
                        }
                    }
                }
            }
        }

        private void doHorizontalRoad(int[,] map, int width, int height, List<int> roadsY)
        {
            for (int i = 0; i < roadsY.Count; i++)
            {
                int startCordY = roadsY[i];

                for (int o = 0; o < _roadWidth; o++)
                {
                    int y = startCordY + o;
                    if (y < height)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            map[x, y] = 1;
                        }
                    }
                }
            }
        }



        private void doSubRoadAndGreen(int[,] map, List<int> roadsX, List<int> roadsY)
        {
            for (int i = 0; i < roadsX.Count - 1; i++)
            {
                for (int o = 0; o < roadsY.Count - 1; o++)
                {
                    int x1 = roadsX[i] + _roadWidth; // Левая стена квартала
                    int x2 = roadsX[i + 1];          // Правая
                    int y1 = roadsY[o] + _roadWidth; // Верхняя
                    int y2 = roadsY[o + 1];          // Нижняя


                    //квартал с парком
                    if (_rand.Next(100) < 20)
                    {
                        for (int x = x1; x < x2; x++)
                        {
                            for (int y = y1; y < y2; y++)
                            {
                                map[x, y] = 3;
                            }
                        }
                        continue;
                    }

                    // переулки
                    if (x2 - x1 > 20)
                    {
                        int splitX = _rand.Next(x1 + 6, x2 - 6);
                        for (int y = y1; y < y2; y++)
                        {
                            map[splitX, y] = 1;
                        }
                    }

                    if (y2 - y1 > 20)
                    {
                        int splitY = _rand.Next(y1 + 6, y2 - 6);
                        for (int x = x1; x < x2; x++)
                        {
                            map[x, splitY] = 1;
                        }
                    }
                }
            }
        }
        private void doRiver(int[,] map, int width, int height)
        {
            int baseLine = _rand.Next(height / 3, height * 2 / 3); //высота реки
            int amplitude = _rand.Next(10, 20);                    //амплитуда изгиба
            double plavnost = 0.04;

            int riverRadius = 3; //ширина реки (3*2 + 1)
            int sandWidth = 1;   //ширина песка
            int nabWidth = 2;   //ширина набережной
            int totalRadius = riverRadius + sandWidth + nabWidth;

            for (int x = 0; x < width; x++)
            {
                int centerY = baseLine + (int)(Math.Sin(x * plavnost) * amplitude + Math.Sin(x * 0.07) * 5);

                for (int y = centerY - totalRadius; y <= centerY + totalRadius; y++)
                {
                    if (y < 0 || y >= height) continue;

                    int dist = Math.Abs(y - centerY);

                    if (dist <= riverRadius)
                    {
                        map[x, y] = 20; // вода
                    }
                    else if (dist <= riverRadius + sandWidth)
                    {
                        map[x, y] = 4;  // песок
                    }
                    else
                    {
                        map[x, y] = 1;
                    }
                }
            }
        }

        private void doBridges(int[,] map, int width, int height, List<int> roadsX)
        {
            for (int i = 0; i < roadsX.Count; i++)
            {
                if (i % 2 == 0) continue;
                int startCordX = roadsX[i];

                for (int o = 0; o < _roadWidth; o++)
                {
                    int x = startCordX + o;
                    if (x < width)
                    {
                        for (int y = 0; y < height; y++)
                        {
                            if (map[x, y] == 20)
                            {
                                map[x, y] = 2; //поверх воды
                            }
                            else if (map[x, y] == 4)
                            {
                                map[x, y] = 1; //поверх песка 
                            }
                        }
                    }
                }
                int leftX = startCordX - 1;
                int rightX = startCordX + _roadWidth;

                for (int y = 0; y < height; y++)
                {
                    if (leftX >= 0 && (map[leftX, y] == 20 || map[leftX, y] == 4))
                    {
                        map[leftX, y] = 999;
                    }

                    if (rightX < width && (map[rightX, y] == 20 || map[rightX, y] == 4))
                    {
                        map[rightX, y] = 999;
                    }
                }
            }
        }


        public int[,] MainGenerateMap(int width = 150, int height = 150)
        {
            int[,] map = new int[width, height];

            fillMapBuild(map, width, height);

            List<int> roadsX = getRandomRoadCords(width);
            List<int> roadsY = getRandomRoadCords(height);

            doVerticalRoad(map, width, height, roadsX);
            doHorizontalRoad(map, width, height, roadsY);
            doSubRoadAndGreen(map, roadsX, roadsY);


            doRiver(map, width, height);
            doBridges(map, width, height, roadsX);



            return map;
        }

        //private Random _rand = new Random();
        //private int _minStep = 15; // Минимальная ширина квартала 
        //private int _maxStep = 30; // Максимальная ширина квартала 
        //private int _roadWidth = 2; // Ширина главной дороги 

        //// 1 - дорога  2 - мост  3 - зелень  4 - песок  20 - вода  999 - здание 

        //private void fillMapBuild(int[,] map, int width, int height)
        //{
        //    for (int i = 0; i < width; i++)
        //    {
        //        for (int o = 0; o < height; o++)
        //        {
        //            map[i, o] = 999;
        //        }
        //    }
        //}

        //private List<int> getRandomRoadCords(int size)
        //{
        //    List<int> cords = new List<int>();
        //    cords.Add(0);
        //    int lastPos = 0;
        //    while (lastPos < size - _maxStep)
        //    {
        //        int step = _rand.Next(_minStep, _maxStep + 1);
        //        lastPos += step;

        //        if (lastPos < size - _roadWidth)
        //        {
        //            cords.Add(lastPos);
        //        }
        //    }
        //    return cords;
        //}

        //private void doVerticalRoad(int[,] map, int width, int height, List<int> roadsX)
        //{
        //    for (int i = 0; i < roadsX.Count; i++)
        //    {
        //        int startCordX = roadsX[i];
        //        for (int o = 0; o < _roadWidth; o++)
        //        {
        //            int x = startCordX + o;
        //            if (x < width)
        //            {
        //                for (int y = 0; y < height; y++)
        //                {
        //                    map[x, y] = 1;
        //                }
        //            }
        //        }
        //    }
        //}

        //private void doHorizontalRoad(int[,] map, int width, int height, List<int> roadsY)
        //{
        //    for (int i = 0; i < roadsY.Count; i++)
        //    {
        //        int startCordY = roadsY[i];

        //        for (int o = 0; o < _roadWidth; o++)
        //        {
        //            int y = startCordY + o;
        //            if (y < height)
        //            {
        //                for (int x = 0; x < width; x++)
        //                {
        //                    map[x, y] = 1;
        //                }
        //            }
        //        }
        //    }
        //}


        //private void doSubRoadAndGreen(int[,] map, List<int> roadsX, List<int> roadsY)
        //{
        //    for (int i = 0; i < roadsX.Count - 1; i++)
        //    {
        //        for (int o = 0; o < roadsY.Count - 1; o++)
        //        {
        //            int x1 = roadsX[i] + _roadWidth; // Левая стена квартала 
        //            int x2 = roadsX[i + 1];          // Правая 
        //            int y1 = roadsY[o] + _roadWidth; // Верхняя 
        //            int y2 = roadsY[o + 1];          // Нижняя 

        //            //квартал с парком 
        //            if (_rand.Next(100) < 20)
        //            {
        //                for (int x = x1; x < x2; x++)
        //                {
        //                    for (int y = y1; y < y2; y++)
        //                    {
        //                        map[x, y] = 3;
        //                    }
        //                }
        //                continue;
        //            }

        //            // переулки 
        //            if (x2 - x1 > 20)
        //            {
        //                int splitX = _rand.Next(x1 + 6, x2 - 6);
        //                for (int y = y1; y < y2; y++)
        //                {
        //                    map[splitX, y] = 1;
        //                }
        //            }

        //            if (y2 - y1 > 20)
        //            {
        //                int splitY = _rand.Next(y1 + 6, y2 - 6);
        //                for (int x = x1; x < x2; x++)
        //                {
        //                    map[x, splitY] = 1;
        //                }
        //            }
        //        }
        //    }
        //}
        //private void doRiver(int[,] map, int width, int height)
        //{
        //    int baseLine = _rand.Next(height / 3, height * 2 / 3); //высота реки
        //    int amplitude = _rand.Next(10, 20);                    //амплитуда изгиба 
        //    double plavnost = 0.04;

        //    int riverRadius = 3; //ширина реки (3*2 + 1) 
        //    int sandWidth = 2;   //ширина песка 
        //    int totalRadius = riverRadius + sandWidth;

        //    for (int x = 0; x < width; x++)
        //    {
        //        int centerY = baseLine + (int)(Math.Sin(x * plavnost) * amplitude);

        //        for (int y = centerY - totalRadius; y <= centerY + totalRadius; y++)
        //        {
        //            if (y < 0 || y >= height) continue;

        //            int dist = Math.Abs(y - centerY);

        //            if (dist <= riverRadius)
        //            {
        //                map[x, y] = 20; // вода 
        //            }
        //            else
        //            {
        //                map[x, y] = 4;  // песок 
        //            }
        //        }
        //    }
        //}
        //private void doBridges(int[,] map, int width, int height, List<int> roadsX)
        //{
        //    for (int i = 0; i < roadsX.Count; i++)
        //    {
        //        int startCordX = roadsX[i];

        //        for (int o = 0; o < _roadWidth; o++)
        //        {
        //            int x = startCordX + o;
        //            if (x < width)
        //            {
        //                for (int y = 0; y < height; y++)
        //                {
        //                    if (map[x, y] == 20)
        //                    {
        //                        map[x, y] = 2; //поверх воды 
        //                    }
        //                    else if (map[x, y] == 4)
        //                    {
        //                        map[x, y] = 1; //поверх песка  
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}


        //public int[,] MainGenerateMap(int width = 150, int height = 150)
        //{
        //    int[,] map = new int[width, height];

        //    fillMapBuild(map, width, height);

        //    List<int> roadsX = getRandomRoadCords(width);
        //    List<int> roadsY = getRandomRoadCords(height);

        //    doVerticalRoad(map, width, height, roadsX);
        //    doHorizontalRoad(map, width, height, roadsY);
        //    doSubRoadAndGreen(map, roadsX, roadsY);

        //    doRiver(map, width, height);
        //    doBridges(map, width, height, roadsX);

        //    return map;
        //}
        public void CreatSavetxt(int x1, int y1)
        {
            int[,] map = MainGenerateMap(x1, y1);

            int width = map.GetLength(0);
            int height = map.GetLength(1);

            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Field.txt");

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine(width + " " + height);

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        writer.Write(map[x, y]);
                        if (x < width - 1) writer.Write(" ");
                    }
                    writer.WriteLine();
                }
            }
        }
    }
}
