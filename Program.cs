using Exercicio_1.Entitie;
using Exercicio_1.Entitie.Enums;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Exercicio_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite o nome do departamento: ");
            string deptName = Console.ReadLine();
            Console.WriteLine("Entre com os dados do trabalhador ");
            Console.WriteLine("Digite o nome do trabalhador: ");
            string workName = Console.ReadLine();
            Console.WriteLine("Digite o nivel do trabalhador (Junior/MidLevel/Senior): ");
            WorkLevel level = Enum.Parse<WorkLevel>(Console.ReadLine());
            Console.WriteLine("Digite o salario base do trabalhador: ");
            double baseSalary = double.Parse(Console.ReadLine());
            Department dept= new Department() { Name = deptName };
            Work worker = new Work(workName, level, baseSalary, dept);
            Console.WriteLine("Quantos contratos serão adicionados: ");
            int n = int.Parse(Console.ReadLine());
            for(int i = 1; i < n; i++)
            {
                Console.WriteLine($"Digite o {i}º contrato ");
                Console.Write("Data: ");
                DateTime data= DateTime.Parse(Console.ReadLine());
                Console.Write("Valor por hora: ");
                double valuehour= double.Parse(Console.ReadLine());
                Console.WriteLine("Duração(hora): ");
                int hours = int.Parse(Console.ReadLine());
                HourContract hourContract= new HourContract(data,valuehour,hours);
                worker.AddContract(hourContract);
            }

            Console.WriteLine("Digite o mês e o ano do contrato para ser buscado: ");
            string MonthandYear = Console.ReadLine();
            int month = int.Parse(MonthandYear.Substring(0, 2));
            int year= int.Parse(MonthandYear.Substring(3));
            Console.Write($"Nome: {worker.Name}\t");
            Console.Write($"Departamento: {worker.Department.Name}\t");
            Console.WriteLine($"Salario em {MonthandYear}: {worker.Income(year,month)}");


        }
    }
}
