namespace oop_session01

{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part 01 : Theoretical Questions
            #region Q1
            //Q1
            //(a): DeliveryAddress is a struct where this is value type.
            //when assiginig it to another variable copies the whole value only.
            //when modifiying the copy dose not affect the original.

            //(b): Customer is a class where this is referance type.
            //when assisgn it copies only the reference.
            //when modifiy the object through one variable is visible through the other;
            #endregion
            #region Q2
            //(a):
            // 1)All fields are public so any code can read or change them directly.
            // 2)There is no validation: Weight or DeliveryFee can be set to zero or negative values and Description can be null or empty.
            // 3)There is no control over read/write access: values that should be read-only or set only inside the struct (like DeliveryFee) can be changed from anywhere.

            //(b):
            //Fields become private so they can only be changed through the struct's own code.
            //Public properties add validation in the set accessor, so invalid values are rejected and the previous valid value is kept.
            #endregion

            //Part 02 : Practical 
            #region Q1
            //DeliveryAddress original = new DeliveryAddress("Cairo", "Mustafa Kamel", 15);
            //DeliveryAddress copy = original;   // copies the VALUE
            //copy.Street = "Tahrir Street";
            //copy.BuildingNumber = 20;

            //Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            //Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");

            #endregion

            #region Q6 
            DeliveryCenter center = new DeliveryCenter();

            // Read 3 shipments
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int building = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, building);
                Shipment shipment = new Shipment(code, description, weight, fee, address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("\nShipment added successfully.\n");
                else
                    Console.WriteLine("\nDelivery center is full.\n");
            }
            #endregion


        }
    }
}
