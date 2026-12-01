using System;
using System.Text.RegularExpressions;
namespace assignment_oop
{
    internal class Delivery_Center
    {
        private Shipment_CLass[] shipment = new Shipment_CLass[10];

        public Shipment_CLass this[int index]
        {
            get
            {
                if (index >= 0 && index < shipment.Length)
                {
                    return shipment[index];
                }
                else
                {
                    Console.WriteLine("Invalid index value");
                    return null;
                }
            }
            set
            {
                if (index >= 0 && index < shipment.Length)
                {
                    shipment[index] = value;
                }
                else
                {
                    Console.WriteLine("Invalid index value");
                }
            }
        }
        public Shipment_CLass this[string trackingcode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingcode) ||
                    !Regex.IsMatch(trackingcode, @"^[a-zA-Z0-9]+$"))
                {
                    Console.WriteLine("Invalid tracking code");
                    return null;
                }
                for (int i = 0; i < shipment.Length; i++)
                {
                    if (shipment[i] != null &&
                        shipment[i].TRACKINGCODE == trackingcode)
                    {
                        Console.WriteLine("shipment found");
                        return shipment[i];
                    
                    }
                    if(shipment[i].TRACKINGCODE != trackingcode)
                    {
                        Console.WriteLine("no matched tracking code");
                        return null;
                    }
                }

                Console.WriteLine("Shipment not found");
                return null;
            }
            set
            {
                for (int i = 0; i < shipment.Length; i++)
                {
                    if (shipment[i] != null &&
                        shipment[i].TRACKINGCODE == trackingcode)
                    {
                        shipment[i] = value;
                        shipment[i].PrintShipment();
                    }
                }

                Console.WriteLine("Shipment not found");
            }
        }
        public bool AddShipment(Shipment_CLass newShipment)
        {
            for (int i = 0; i < shipment.Length; i++)
            {
                if (shipment[i] == null)
                {
                    shipment[i] = newShipment;
                    return true;
                }
            }

            return false;
        }
    }
}