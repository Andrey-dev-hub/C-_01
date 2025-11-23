using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exercicio_1.Entitie.Enums;

namespace Exercicio_1.Entitie
{
    internal class Work
    {
        public string  Name { get; set; }
        public WorkLevel Level  { get; set; }

        public double BaseSalary { get; set; }
        public Department Department { get; set; }
        public List<HourContract> Contract { get; set; } = new List<HourContract>();

        public Work()
        { 
        }

        public Work(string name, WorkLevel level, double baseSalary, Department department)
        {
            Name = name;
            Level = level;
            BaseSalary = baseSalary;
            Department = department;
        }

        public void AddContract(HourContract contract)
        {
            Contract.Add(contract);
        }

        public void RemoveContract(HourContract contract)
        {
            Contract.Remove(contract);
        }   

        public double Income(int year, int month)
        {
            double sum= BaseSalary;
            foreach(var contract in Contract)
            {
                if (contract.Data.Year == year && contract.Data.Month==month)
                {
                    sum+= contract.TotalValue();    
                }
            }
            return sum;
        }


    }
}
