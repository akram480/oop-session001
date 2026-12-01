using assignment_oop;
namespace assignment_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            //a- deliveryaddress won't be changed because the 2 variables will have the same string values but not they are not pointing at the same variable or the same strcut
            //b- customer will be changed because the 2 objects will be  pointing at  or the same object
            #endregion


            #region q2
            //a-the three filed variables are public and not private so any one can change their values from outside the class in the main
            //b-when setting the fields to private the devolper can set the rules of accepting the field variable and making validations to it that's by making the property get and set which are functions that print the variables or setting a value to it
            #endregion


            #region part2 q1

            DeliveryAddress da = new DeliveryAddress();
            DeliveryAddress da2 = new DeliveryAddress();
            da = da2;
            da.STREET = "abbas el akkad";
            Console.WriteLine(da2.STREET);
            Console.WriteLine(da.STREET);
          
            #endregion
            #region delivery center question
            Delivery_Center dc = new Delivery_Center();
            Shipment_CLass sc=new Shipment_CLass();
            string TrackingCode;
            string Description;
            int Weight;
            int DeliveryFees;
            string city;
            string street; 
            int BulidingNumber;
            DeliveryAddress da_user=new DeliveryAddress();
            for (int i = 0; i <= 2; i++)
            {

                Console.WriteLine($"enter Description of shipment {i + 1}");
                Description = Console.ReadLine();
                sc.DESCRIPTION = Description;
                Console.WriteLine($"enter Weight of shipment {i + 1}");
                Weight = int.Parse(Console.ReadLine());
                sc.WEIGHT = Weight;
                Console.WriteLine($"enter city of shipment {i + 1}");
                city = Console.ReadLine();
                da_user.CITY = city;
                Console.WriteLine($"enter street of shipment {i + 1}");
                street = Console.ReadLine();
                da_user.STREET = street;
                Console.WriteLine($"enter building number of shipment {i + 1}");
                BulidingNumber = int.Parse(Console.ReadLine());
                da_user.BN = BulidingNumber;
                Console.WriteLine($"enter tracking code of shipment {i + 1}");
                TrackingCode = Console.ReadLine();
                sc.TRACKINGCODE = TrackingCode;
                dc.AddShipment(sc);
                Shipment_CLass ShipmentResult = dc[i];
                Shipment_CLass ShipmentResultByTC = dc[TrackingCode];
            }
            Console.WriteLine($"enter tracking code of shipment");
            TrackingCode = Console.ReadLine();
            Shipment_CLass ShipmentSearchByTC = dc[TrackingCode];
            sc.PrintShipment();



            da2.CITY = "Alexandria";
            da2.STREET = "Gamal Abdel Nasser";
            da2.BN = 15;

            Console.WriteLine("Original address:");
            Console.WriteLine(da.GetFullAddress());

            Console.WriteLine("Copied address:");
            Console.WriteLine(da2.GetFullAddress());
            #endregion
        }
    }
}
