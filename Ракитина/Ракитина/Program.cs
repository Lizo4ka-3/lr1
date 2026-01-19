using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Ракитина
{
    class Program
    {
        public static void Main()
        {
            Employee e = new Employee();
            e.FullName = "Иванов";//задаю значение ФИО
            e.Salary = 63500;//задаю значение зарплаты

            e.Show();

            int annualSalary = e.CalculateAnnualSalary();//ввод переменной: расчитать годовую зарплату
            Console.WriteLine($"Годовая зарплата: {annualSalary}");//вывод на экран годовой зарплаты
            Console.ReadKey();//удержание экрана
        }
    }
}
public class Employee
    {
    //открытые поля для хранения ФИО и зарплаты
    public string FullName;
    public int Salary;

    // вычислительные методы
    public int CalculateAnnualSalary()//расчет годовой зарплаты
    {
         int cas = Salary * 12;
         return cas;
    }
    public void Show()
    {
            Console.WriteLine($"Данные о сотруднике:");
            Console.WriteLine($"ФИО: {FullName}");
            Console.WriteLine($"Зарплата в месяц: {Salary}");
        }
    }

    


