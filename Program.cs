using System;
using System.Globalization;

namespace ParkingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");

            const decimal MotorcycleRate = 10m;
            const decimal CarRate = 20m;
            const decimal MediumDiscount = 0.10m;
            const decimal HighDiscount = 0.20m;

            int menuChoice;

            // TODO 1: สร้างเมนูและวนซ้ำ
            do
            {
                Console.WriteLine("=== Parking Fee ===");
                Console.WriteLine("1. Calculate parking fees");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

            // TODO 2: ตรวจสอบตัวเลือกเมนู
            if (!int.TryParse(Console.ReadLine(), out menuChoice))
            {
                menuChoice = -1;
            }

            switch (menuChoice)
            {
                case 1:
                {
                    decimal totalRevenue = 0m;
                    int motorcycleCount = 0;
                    int carCount = 0;
                    int vehicleCount;

                    Console.Write("Vehicle count: ");
                    while (!int.TryParse(Console.ReadLine(), out vehicleCount) || vehicleCount < 1 || vehicleCount > 20)
                    {
                        Console.WriteLine("Invalid input.");
                        Console.Write("Vehicle count: ");
                    }

            // TODO 3: วนรับประเภทรถและชั่วโมง
                    for (int vehicleNumber = 1; vehicleNumber <= vehicleCount; vehicleNumber++)
                    {
                        int vehicleType;
                        int hours;

                        Console.Write($"Vehicle {vehicleNumber} type (1/2): ");
                        while (!int.TryParse(Console.ReadLine(), out vehicleType) || (vehicleType != 1 && vehicleType != 2))
                        {
                            Console.WriteLine("Invalid input.");
                            Console.Write($"Vehicle {vehicleNumber} type (1/2): ");
                        }

                        Console.Write("Hours: ");
                        while (!int.TryParse(Console.ReadLine(), out hours) || hours < 1 || hours > 24)
                        {
                            Console.WriteLine("Invalid input.");
                            Console.Write("Hours: ");
                        }

            // TODO 4: เลือกอัตราและส่วนลด
                    decimal ratePerHour = 0m;
                    switch (vehicleType)
                    {
                        case 1:
                            ratePerHour = MotorcycleRate;
                            break;
                        case 2:
                            ratePerHour = CarRate;
                            break;
                    }

                    decimal discountRate;
                    if (hours <= 4)
                    {
                        discountRate = 0m;
                    }
                    else if (hours <= 9)
                    {
                        discountRate = MediumDiscount;
                    }
                    else
                    {
                        discountRate = HighDiscount;
                    }

            // TODO 5: คำนวณและสะสมผลรายคัน
                    decimal feeBeforeDiscount = hours * ratePerHour;
                    decimal discount = feeBeforeDiscount * discountRate;
                    decimal netFee = feeBeforeDiscount - discount;

                    totalRevenue += netFee;

                    if (vehicleType == 1)
                    {
                        motorcycleCount++;
                    }
                    else if (vehicleType == 2)
                    {
                        carCount++;
                    }

                    Console.WriteLine($"Fee: {netFee:N2} Baht");
                    }

            // TODO 6: แสดงรายงาน แล้ววนกลับไปเมนู
                    Console.WriteLine("=== Batch Summary ===");
                    Console.WriteLine($"Vehicles: {vehicleCount}");
                    Console.WriteLine($"Motorcycles: {motorcycleCount}");
                    Console.WriteLine($"Cars: {carCount}");
                    Console.WriteLine($"Total revenue: {totalRevenue:N2} Baht");
                    break;
                }

                case 0:
                    Console.WriteLine("Goodbye.");
                    break;

                default:
                    Console.WriteLine("Invalid input.");
                    break;
                }
            } while (menuChoice != 0);
        }
    }
}
