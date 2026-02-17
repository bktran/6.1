using System.ComponentModel.Design;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace _6._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            House house1 = new House("Ranch", 123, "Chicago");
            House house2 = new House("Duplex", 234, "San Diego");
            House house3 = new House("Colonial", 345, "Charleston");
            House house4 = new House("Mansion", 123, "LA");
            House house5 = new House("Beach House", 123, "San Diego");

            LinkedList houseList = new LinkedList();
            houseList.DisplayHouses();
            houseList.AddTailHouse(house1);
            houseList.AddTailHouse(house2);
            houseList.AddTailHouse(house3);
            houseList.AddHeadHouse(house4);
            
            houseList.DisplayHouses();

            Console.WriteLine();
            Console.WriteLine("***Removing***");
            House removedTail = houseList.RemoveTailHouse();
            Console.WriteLine("Removed from tail: " + removedTail.DisplayHouseInfo() );
            House removedHead = houseList.RemoveHeadHouse();
            Console.WriteLine("Removed from head" + removedHead.DisplayHouseInfo());

            Console.WriteLine();
            houseList.DisplayHouses();

            Console.WriteLine();
            houseList.AddTailHouse(house5);
            Console.WriteLine("Search for house:");
            houseList.SearchHouseLocation("san");
        }
    }

    class House
    {
        public string HouseType;
        public int HouseNumber;
        public string HouseLocation;
        public House next;

        public House(string type, int number, string location)
        {
            this.HouseType = type;
            this.HouseNumber = number;
            this.HouseLocation = location;
            this.next = null; ;
        }

        public string DisplayHouseInfo() 
        {
            return $"Type: {this.HouseType}, House Number: {this.HouseNumber}, Location: {this.HouseLocation}";
        }
    }
    class LinkedList
    {
        House head;
        House tail;
        int size;

        public LinkedList ()
        {
            this.head = null;
            this.tail = null;
            size = 0;
        }

        public bool IsEmpty()
        {
            return size == 0;
        }

        public void AddHeadHouse(House data)
        {
            House newHouse = new House(data.HouseType, data.HouseNumber, data.HouseLocation);
            if (IsEmpty())
            {
                this.head = newHouse;
                this.tail = newHouse;
            }
            else
            {
                newHouse.next = head;
                head = newHouse;

            }
            size++;
        }

        public void AddTailHouse(House data)
        { 
            House newHouse = new House(data.HouseType, data.HouseNumber, data.HouseLocation);
            if (IsEmpty())
            {
                this.head = newHouse;
                this.tail = newHouse;
            }
            else 
            {
                tail.next = newHouse;
                tail = newHouse ;
            }
            size++;
        }

        public House RemoveHeadHouse()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("No house to remove");
            }
            else
            {
                House temp = head;
                head = head.next;
                size--;
                if (IsEmpty())
                {
                    tail = null;
                }
                return temp;
            }
        }

        public House RemoveTailHouse()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("No house to remove");
            }
            else
            { 
                House temp = head;
                int i = 1;
                while (i < size - 1 )
                {
                    temp = temp.next;
                    i++;
                }
                House lastHouse = tail;
                tail = temp;
                tail.next = null;
                size--;
                return lastHouse;
            }
        }

        public void DisplayHouses()
        {
            int i = 1;
            House temp = head;
            if (IsEmpty())
            {
                Console.WriteLine("Empty list");
                return;
            }
            else
            { 
                while (i <= size && temp != null)
                {
                    Console.WriteLine($"Type:{temp.HouseType}, Number:{temp.HouseNumber}, Location:{temp.HouseLocation}");
                    i++;
                    temp = temp.next;
                }
            }
        }

        public void SearchHouseLocation(string city)
        {
            House temp = head;
            int i = 1;
            int count = 0;
            while (temp != null && i <= size)
            {
                if ((temp.HouseLocation.ToLower().Contains(city.ToLower())))
                {
                    if (count == 0) 
                    { 
                        Console.WriteLine($"keyword: \"{city}\" found");
                    }
                    Console.WriteLine(temp.DisplayHouseInfo());
                    temp = temp.next;
                    i++;
                    count++;
                }
                else
                {
                    temp = temp.next;
                    i++;
                }
            }
        }
    }
}
