using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace abstractpurpose
{
    abstract class HMWBS
    {
        public void BillDetails()
        {
            Console.WriteLine("HMWBS bill Generated");
        }
        public abstract void GetBill(double units);
    }
    class ResidentialCustomers : HMWBS
    {
        public override void GetBill(double units)
        {
            double bill = units * 7;
            Console.WriteLine("Residential customer bill is:" + bill);
        }

    }
    class CommercialCustomers : HMWBS
    {
        public override void GetBill(double units)
        {
            double bill = units * 10;
            Console.WriteLine("Commercial customer Bill is:" + bill);
        }

    }
    class AgriculturalCustomer : HMWBS
    {
        public override void GetBill(double units)
        {
            double bill = units * 0;
            Console.WriteLine("agricultural customer bill is:" + bill);
        }
    }
    class IndustryCustomer : HMWBS
    {
        public override void GetBill(double units)
        {
            double bill = units * 15;
            Console.WriteLine("Industry customer bill is:" + bill);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            HMWBS obj=new ResidentialCustomers();
            obj.BillDetails();
            Console.WriteLine("Enter number of units consumed:");
            double unit= Convert.ToDouble(Console.ReadLine());
            obj.GetBill(unit);
            obj = new CommercialCustomers();
            obj.GetBill(unit);
            obj = new IndustryCustomer();
            obj.GetBill(unit); ;
            obj = new AgriculturalCustomer();
            obj.GetBill(unit);
        }
    }
}
