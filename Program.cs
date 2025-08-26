using System;
using Microsoft.Data.SqlClient;
//Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False

class Program
{
    static string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Database=User1;Integrated Security=True;Connect Timeout=30;";

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("1. Sign In");
            Console.WriteLine("2. Sign Up");
            Console.WriteLine("3. Exit");
            Console.Write("Choose: ");
            string secim = Console.ReadLine();

            if (secim == "1")
                SignIn();
            else if (secim == "2")
                SignUp();
            else if (secim == "3")
                break;
            else
                Console.WriteLine("Wrong choose!");
        }
    }

    static void SignUp()
    {
        Console.Write("UserName: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        Console.Write("First Name: ");
        string fname = Console.ReadLine();

        Console.Write("Last Name: ");
        string lname = Console.ReadLine();

        Console.Write("Age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Gender (1: Female, 0: Male): ");
        bool gender = Console.ReadLine() == "1";

        string sql = "INSERT INTO User1 ([UserName], [Password], FirstName, LastName, Age, Gender) VALUES (@u, @p, @f, @l, @a, @g)";

        using (SqlConnection conn = new SqlConnection(connectionString))
        using (SqlCommand cmd = new SqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@f", fname);
            cmd.Parameters.AddWithValue("@l", lname);
            cmd.Parameters.AddWithValue("@a", age);
            cmd.Parameters.AddWithValue("@g", gender);

            conn.Open();
            cmd.ExecuteNonQuery();
            Console.WriteLine("Succesfuly.");
        }
    }

    static void SignIn()
    {
        Console.Write("UserName: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        string sql = "SELECT * FROM User1 WHERE [UserName] = @u AND [Password] = @p";

        using (SqlConnection conn = new SqlConnection(connectionString))
        using (SqlCommand cmd = new SqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            conn.Open();

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    Console.WriteLine("Welcome, " + reader["FirstName"] + " " + reader["LastName"]);
                }
                else
                {
                    Console.WriteLine("Username or parol is not true.");
                }
            }
        }
    }
}

