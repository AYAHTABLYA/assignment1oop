using assignment1app.@enum;
using System;
using System.Globalization;
using System.Security;

namespace assignment1app
{
    internal class Program
    {
        static void Main()
        {
            foreach (string name in Enum.GetNames(typeof(Weekdays)))
            {
                Console.WriteLine(name);
            }
           

            Console.Write("Enter a season (Spring, Summer, Autumn, Winter): ");

            string input = Console.ReadLine();

            if (Enum.TryParse<Season>(input, true, out Season season))
            {
                string range = Seasonrange.GetRange(season);
                Console.WriteLine($"{season}: {range}");
            }
            else
            {
                Console.WriteLine("Invalid season name!");
            }
            Console.ReadLine();


            Permission  userPermission = new Permission();
            userPermission |= Permission.Read;
            Console.WriteLine(userPermission);
            userPermission &= ~Permission.Write;
            Console.WriteLine(userPermission);
            bool hasDelete = (userPermission & Permission.Delete) == Permission.Delete;
            Console.WriteLine(hasDelete);

           

            Console.WriteLine("Enter color");
            string userChoice=Console.ReadLine();
            if (Enum.TryParse<Colors>(userChoice, true, out Colors color))
            {
                Console.WriteLine($"{color} is a primary color.");
            }
            else
            {
                Console.WriteLine("This is not a primary color.");
            }
            

            Permissions read = new Permissions { Id = 1, Name = "Read" };
            Permissions write = new Permissions { Id = 2, Name = "Write" };

            
            Role editorRole = new Role
            {
                Name = "Editor",
                Permissions = new Permissions[] { read, write }
            };

            
            User user = new User
            {
                Name = "Aya",
                Roles = new Role[] { editorRole }
            };

            Console.WriteLine($"User: {user.Name}");
            foreach (var role in user.Roles)
            {
                Console.WriteLine($"Role: {role.Name}");
                foreach (var perm in role.Permissions)
                {
                    Console.WriteLine($"Permission: {perm.Name}");
                }
            }

            //6 q
            Permission currentpermission = Permission.Read;
            currentpermission = currentpermission | Permission.Execute;
            currentpermission = currentpermission | Permission.Write;
            Console.WriteLine(currentpermission);
           bool checkpermission = (currentpermission & Permission.Delete) == Permission.Delete;
            Console.WriteLine(checkpermission);
            currentpermission = currentpermission ^ Permission.Execute;
            currentpermission &= ~Permission.Write;
            Console.WriteLine(currentpermission.HasFlag(Permission.Write));
            if (currentpermission.HasFlag(Permission.Read) && currentpermission.HasFlag(Permission.Execute))
                Console.WriteLine("User is ALLOWED to run this program");
            else
                Console.WriteLine("User is DENIED to run this program");

            if (currentpermission.HasFlag(Permission.Delete))
                Console.WriteLine("User can DELETE records");
            else
                Console.WriteLine("User cannot DELETE records");

            if (currentpermission == Permission.None)
                Console.WriteLine("User has no access");

            //q7 
            static bool CanPerformAction (Permission userPermissions,Permission[] requiredPermissions)
            {
                if (requiredPermissions == null | requiredPermissions.Length == 0)
                {
                    Console.WriteLine("“Invalid request: no permissions specified.");
                    return false;
                }
                if (userPermissions==Permission.None)
                {
                    Console.WriteLine("Access Denied: User has no permissions.");
                    return false;

                }

                foreach (var perm in requiredPermissions)
                {
                    if (!userPermissions.HasFlag(perm))  
                    {
                        Console.WriteLine($"Missing: {perm}");
                        return false;   
                    }
                }

                //point 4 
                if (true) 
                {
                    Console.WriteLine("Action ALLOWED for all required permissions.");
                    return true;
                }
                else
                {
                    return false; 
                }







            }

        class User 
        {
            public Role[] Roles;
            public string Name;
        }
       class Role
        {
            public string Name;
            public Permissions[] Permissions ;
        }
        class Permissions
        {
            public int Id;
            public string Name;
        }
    }
    
}
