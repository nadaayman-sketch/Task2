using Task2.obj;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
 
                Console.Write("Enter Id: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("---------------------------------------------------------");

                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

                Console.WriteLine("---------------------------------------------------------");

                Console.Write("Enter Age: ");
                int age = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("---------------------------------------------------------");

                int genderChoice;
                do
                {
                    Console.WriteLine("Choose Gender:");
                    Console.WriteLine($"{(int)Gender.Male}. Male");
                    Console.WriteLine($"{(int)Gender.Female}. Female");
                    Console.Write("Choice: ");
                    int.TryParse(Console.ReadLine(), out genderChoice);

                    if (genderChoice != 1 && genderChoice != 2)
                    {
                        Console.WriteLine("Invalid choice! Please enter 1 or 2.\n");
                    }
                } while (genderChoice != 1 && genderChoice != 2);

                Gender selectedGender = (Gender)genderChoice;

                Console.WriteLine("---------------------------------------------------------");

  
                int membershipChoice;
                do
                {
                    Console.WriteLine("Choose Membership Type:");
                    Console.WriteLine($"{(int)MembershipType.Standard}. Standard");
                    Console.WriteLine($"{(int)MembershipType.Premium}. Premium");
                    Console.Write("Choice: ");
                    int.TryParse(Console.ReadLine(), out membershipChoice);

                    if (membershipChoice != 1 && membershipChoice != 2)
                    {
                        Console.WriteLine("Invalid choice! Please enter 1 or 2.\n");
                    }
                } while (membershipChoice != 1 && membershipChoice != 2);

                MembershipType selectedMembership = (MembershipType)membershipChoice;

                int membershipPrice = (selectedMembership == MembershipType.Standard) ? 500 : 1000;

                Console.WriteLine("---------------------------------------------------------");

                Console.WriteLine("Member Data ");
                Console.WriteLine($"Id: {id}");
                Console.WriteLine($"Name: {name}");
                Console.WriteLine($"Age: {age}");
               
                Console.WriteLine($"Gender: {selectedGender.ToString().ToLower()}");
                Console.WriteLine($"Membership: {selectedMembership}");
                Console.WriteLine($"Membership Price: {membershipPrice}");
            }
        }
    }

