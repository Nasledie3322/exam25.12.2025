using System;

class Program
{
    static void Main()
    {
        var carService = new CarService();
        var customerService = new CustomerService();
        var rentalService = new RentalService();

        while (true)
        {
            Console.WriteLine("1. cars");
            Console.WriteLine("2. customers");
            Console.WriteLine("3. rentals");
            Console.WriteLine("0. exit");
            Console.Write("choose: ");
            var choice = Console.ReadLine();

            if (choice == "1") carMenu(carService);
            else if (choice == "2") customerMenu(customerService);
            else if (choice == "3") rentalMenu(rentalService);
            else if (choice == "0") break;
        }
    }

    static void carMenu(CarService carService)
    {
        while (true)
        {
            Console.WriteLine("1. add car");
            Console.WriteLine("2. get cars");
            Console.WriteLine("3. get car by id");
            Console.WriteLine("4. update brand");
            Console.WriteLine("5. update model");
            Console.WriteLine("6. update year");
            Console.WriteLine("7. update daily price");
            Console.WriteLine("8. update is available");
            Console.WriteLine("9. delete car");
            Console.WriteLine("0. back");
            Console.Write("choose: ");
            var choice = Console.ReadLine();

            if (choice == "1")
            {
                var car = new Car();
                Console.Write("brand: "); car.brand = Console.ReadLine();
                Console.Write("model: "); car.model = Console.ReadLine();
                Console.Write("year: "); car.year = Convert.ToInt32(Console.ReadLine());
                Console.Write("daily price: "); car.dailyprice = Convert.ToInt32(Console.ReadLine());
              Console.Write("is available (1/0): ");
             int val = Convert.ToInt32(Console.ReadLine());
                 car.isavailable = val == 1;
                carService.AddCar(car);
            }
            else if (choice == "2") carService.GetCars();
            else if (choice == "3") carService.GetItemById();
            else if (choice == "4")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.Write("new brand: ");
string brand = Console.ReadLine();
Console.WriteLine(carService.UpdateCarBrand(id, brand));

            }
            else if (choice == "5")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
               Console.Write("new model: ");
string model = Console.ReadLine(); 
Console.WriteLine(carService.UpdateCarModel(id, model)); 

            }
            else if (choice == "6")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.Write("new year: ");
                int year = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(carService.UpdateCarYear(id, year));
            }
            else if (choice == "7")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.Write("new daily price: ");
                int price = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(carService.UpdateCarDailyprice(id, price));
            }
            else if (choice == "8")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
               Console.Write("new is available (1/0): ");
bool val = Console.ReadLine() == "1"; 
Console.WriteLine(carService.UpdateCarIsavailable(id, val));

            }
            else if (choice == "9")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(carService.DeleteCar(id) ? "deleted" : "not deleted");
            }
            else if (choice == "0") break;
        }
    }

    static void customerMenu(CustomerService customerService)
    {
        while (true)
        {
            Console.WriteLine("1. add customer");
            Console.WriteLine("2. get customers");
            Console.WriteLine("3. get customer by id");
            Console.WriteLine("4. update fullname");
            Console.WriteLine("5. update phone");
            Console.WriteLine("6. update license");
            Console.WriteLine("7. update is active");
            Console.WriteLine("8. delete customer");
            Console.WriteLine("0. back");
            Console.Write("choose: ");
            var choice = Console.ReadLine();

            if (choice == "1")
            {
                var c = new Customer();
                Console.Write("fullname: "); c.fullname = Console.ReadLine();
                Console.Write("phone: "); c.phone = Console.ReadLine();
                Console.Write("license: "); c.driverlicensenumber = Console.ReadLine();
                c.isactive = Console.ReadLine() == "1";
                customerService.AddCustomer(c);
            }
            else if (choice == "2") customerService.GetCustomer();
            else if (choice == "3") customerService.GetCustomerById();
            else if (choice == "4")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
               Console.Write("new fullname: ");
string name = Console.ReadLine();
Console.WriteLine(customerService.UpdateCustomerFullname(id, name));

            }
            else if (choice == "5")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.Write("new phone: ");
string phone = Console.ReadLine();
Console.WriteLine(customerService.UpdateCustomerPhone(id, phone));
            }
            else if (choice == "6")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.Write("new license: ");
string lic = Console.ReadLine();
Console.WriteLine(customerService.UpdateCustomerDriverlicensenumber(id, lic));

            }
            else if (choice == "7")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.Write("new is active (1/0): ");
bool val = Console.ReadLine() == "1";
Console.WriteLine(customerService.UpdateCustomerIsactive(id, val));
            }
            else if (choice == "8")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(customerService.DeleteCustomer(id) ? "deleted" : "not deleted");
            }
            else if (choice == "0") break;
        }
    }

    static void rentalMenu(RentalService rentalService)
    {
        while (true)
        {
            Console.WriteLine("1. add rental");
            Console.WriteLine("2. get rentals");
            Console.WriteLine("3. get rental by id");
            Console.WriteLine("4. update return date");
            Console.WriteLine("5. update total price");
            Console.WriteLine("6. delete rental");
            Console.WriteLine("0. back");
            Console.Write("choose: ");
            var choice = Console.ReadLine();

            if (choice == "1")
            {
                var r = new Rental();
                Console.Write("car id: "); r.carid = Convert.ToInt32(Console.ReadLine());
                Console.Write("customer id: "); r.customerid = Convert.ToInt32(Console.ReadLine());
                Console.Write("rent date: "); r.rentdate = DateTime.Parse(Console.ReadLine());
                Console.Write("return date: "); r.returndate = DateTime.Parse(Console.ReadLine());
                Console.Write("total price: "); r.totalprice = Convert.ToDecimal(Console.ReadLine());
                rentalService.AddRental(r);
            }
            else if (choice == "2") rentalService.GetRentals();
            else if (choice == "3") rentalService.GetRentalById();
            else if (choice == "4")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.Write("new return date: ");
                DateTime d = DateTime.Parse(Console.ReadLine());
                Console.WriteLine(rentalService.UpdateRentalReturnDate(id, d));
            }
            else if (choice == "5")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.Write("new total price: ");
                decimal p = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine(rentalService.UpdateRentalTotalPrice(id, p));
            }
            else if (choice == "6")
            {
                Console.Write("id: ");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(rentalService.DeleteRental(id) ? "deleted" : "not deleted");
            }
            else if (choice == "0") break;
        }
    }
}
