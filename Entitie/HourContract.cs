using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio_1.Entitie
{
    internal class HourContract
    {
        public DateTime Data { get; set; }
        public double ValueHour { get; set; }

        public int Hours { get; set; }
        public HourContract()
        { 
        }

        public HourContract(DateTime data, double valueHour, int hours)
        {
            Data = data;
            ValueHour = valueHour;
            Hours = hours;
        }

        public double TotalValue()
        {
            return ValueHour * Hours;
        }
    }
}
