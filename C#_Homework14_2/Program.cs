namespace C__Homework14_2
{
    internal class Program
    {
        class Device
        {
            public string name;
            public string brand;
            public int price;
        }

        static void Main(string[] args)
        {
            Device[] devices1 =
        {
            new Device { name = "Phone", brand = "Apple", price = 1000 },
            new Device { name = "Laptop", brand = "Dell", price = 1500 },
            new Device { name = "Tablet", brand = "Samsung", price = 700 }
        };

            Device[] devices2 =
            {
            new Device { name = "Watch", brand = "Apple", price = 500 },
            new Device { name = "PC", brand = "HP", price = 1200 },
            new Device { name = "TV", brand = "Samsung", price = 900 }
        };

            List<Device> difference = new List<Device>();

            for (int i = 0; i < devices1.Length; i++)
            {
                bool found = false;

                for (int j = 0; j < devices2.Length; j++)
                {
                    if (devices1[i].brand == devices2[j].brand)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    difference.Add(devices1[i]);
                }
            }

            Console.WriteLine("Difference:");
            foreach (Device device in difference)
            {
                Console.WriteLine(device.name + " " + device.brand);
            }

            IEnumerable<Device> intersection =
                from device in devices1
                where devices2.Any(device2 => device2.brand == device.brand)
                select device;

            Console.WriteLine("\nIntersection:");
            foreach (Device device in intersection)
            {
                Console.WriteLine(device.name + " " + device.brand);
            }

            List<Device> unionList = new List<Device>();

            for (int i = 0; i < devices1.Length; i++)
            {
                bool found = false;

                for (int j = 0; j < unionList.Count; j++)
                {
                    if (unionList[j].brand == devices1[i].brand)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    unionList.Add(devices1[i]);
                }
            }

            for (int i = 0; i < devices2.Length; i++)
            {
                bool found = false;

                for (int j = 0; j < unionList.Count; j++)
                {
                    if (unionList[j].brand == devices2[i].brand)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    unionList.Add(devices2[i]);
                }
            }

            Console.WriteLine("\nUnion:");
            foreach (Device device in unionList)
            {
                Console.WriteLine(device.name + " " + device.brand);
            }
        }
    }
}
