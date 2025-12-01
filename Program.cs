using System;
using System.Configuration;
using System.Data.SqlClient;

namespace ComplaintManagementSystem
{
    class Program
    {
        static string conStr = ConfigurationManager.ConnectionStrings["DbCon"].ConnectionString;

        static void Main(string[] args)
        {
            int choice;
            do
            {
                Console.Clear();
                Console.WriteLine("===== Customer Complaint Management =====");
                Console.WriteLine("1. Add Complaint");
                Console.WriteLine("2. View All Complaints");
                Console.WriteLine("3. Search Complaint by ID");
                Console.WriteLine("4. Update Complaint Status");
                Console.WriteLine("5. Delete Complaint");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    choice = 0;
                }

                switch (choice)
                {
                    case 1: AddComplaint(); break;
                    case 2: ViewComplaints(); break;
                    case 3: SearchComplaint(); break;
                    case 4: UpdateComplaintStatus(); break;
                    case 5: DeleteComplaint(); break;
                    case 6: Console.WriteLine("Exiting..."); break;
                    default: Console.WriteLine("Invalid Choice."); break;
                }

                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();

            } while (choice != 6);
        }

        static void AddComplaint()
        {
            Console.Write("Enter Customer Name: ");
            string name = Console.ReadLine()?.Trim();

            Console.Write("Enter Complaint Details: ");
            string text = Console.ReadLine()?.Trim();

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = con.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Complaints (CustomerName, ComplaintText, Status) VALUES (@n, @c, 'Pending')";
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@c", text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            Console.WriteLine("Complaint Added Successfully.");
        }

        static void ViewComplaints()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Complaints", con))
            {
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n--- All Complaints ---\n");
                    if (!reader.HasRows)
                    {
                        Console.WriteLine("No complaints found.");
                        return;
                    }

                    while (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader["ComplaintID"]}, Name: {reader["CustomerName"]}");
                        Console.WriteLine($"Complaint: {reader["ComplaintText"]}");
                        Console.WriteLine($"Status: {reader["Status"]}");
                        Console.WriteLine(new string('-', 40));
                    }
                }
            }
        }

        static void SearchComplaint()
        {
            Console.Write("Enter Complaint ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Complaints WHERE ComplaintID = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();

                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        Console.WriteLine($"Name: {r["CustomerName"]}");
                        Console.WriteLine($"Complaint: {r["ComplaintText"]}");
                        Console.WriteLine($"Status: {r["Status"]}");
                    }
                    else
                    {
                        Console.WriteLine("Complaint Not Found.");
                    }
                }
            }
        }

        static void UpdateComplaintStatus()
        {
            Console.Write("Enter Complaint ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            Console.Write("Enter New Status (Pending/Resolved/Rejected): ");
            string status = Console.ReadLine()?.Trim();

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("UPDATE Complaints SET Status = @s WHERE ComplaintID = @id", con))
            {
                cmd.Parameters.AddWithValue("@s", status);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                int rows = cmd.ExecuteNonQuery();

                Console.WriteLine(rows > 0 ? "Status Updated." : "Complaint Not Found.");
            }
        }

        static void DeleteComplaint()
        {
            Console.Write("Enter Complaint ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Complaints WHERE ComplaintID = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine(rows > 0 ? "Complaint Deleted." : "Complaint Not Found.");
            }
        }
    }
}
