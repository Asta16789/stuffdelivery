using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace интерфейс
{
    static class Robot //скорее всего сделаю его статическим классом
    {
        static public double SpeedMultiple { get; private set; } = 1;
        static private int _baseDelay = 500;

        static private LinkedList<MyPoint> _currentWay;
        //static private MyPoint _endingP;
        static public MyPoint CurrentPos { get; private set; } //нет проверки на положение на поле
        //static private int _stateDelivery;//забираем из дб заказ и затем уже в процессе работы меняем и сохраняем в дб
        /// <summary>
        /// higher=true - робот замедлится
        /// </summary>
        /// <param name="sign"></param>
        static public void ChanMultSpeed(bool lowerspeed)
        {
            SpeedMultiple = lowerspeed == true ? SpeedMultiple/2:SpeedMultiple*2;
        }
        /// <summary>
        /// считывает с файла данные
        /// 0 - значит принял корды
        /// </summary>
        /// <param name="jsposit"></param>
        /// <returns></returns>
        static public int ScanData(MyPoint jsposit)
        {
            CurrentPos = jsposit;
            return 0;
        }
        static public void SetWay(LinkedList<MyPoint> waay)
        {
            _currentWay = new LinkedList<MyPoint>();
            _currentWay = waay;
        }
        static public LinkedList<MyPoint> GetWay()
        {
            return _currentWay;
        }
        /// <summary>
        /// метод нужен для установки всех параметров в json файл. пока пустой
        /// </summary>
        static public void SetInData()
        {
            //еще не определился как записывать путь в файл
        }
        static public async Task RunningRob(Action<MyPoint> forMoved, Action<MyPoint> endTarg)
        {
            if(_currentWay == null)
            {
                return;
            }
            foreach (MyPoint p in _currentWay) //ошибка при переобъявлении маршрута, робот заново начнет маршрут
            {
                await Task.Delay((int)(_baseDelay/SpeedMultiple));
                CurrentPos = p;
                forMoved(p);
            }
            endTarg(CurrentPos);
        }
    }
}
