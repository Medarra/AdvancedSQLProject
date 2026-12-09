using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database_Controller
{
    internal class Program
    {
        // Replace with your actual SQL Server connection string
        private static readonly string connString = "Server=YOUR_SERVER;Database=EquipmentCentreDB;Trusted_Connection=True;";

        // Entry point of the application
        static void Main(string[] args)
        {
            Console.WriteLine("=== University Equipment Centre Database System ===");

            try
            {
                // Example 1: View Available Equipment
                Console.WriteLine("\n[1] Checking Available Inventory...");
                DisplayTable(GetEquipmentByStatus("Available"));

                // Example 2: Run a Parameterized Search
                Console.WriteLine("\n[2] Searching for 'Laptop' or 'Camera' types...");
                DisplayTable(SearchEquipment("Laptop"));

                // Example 3: Issue an item (Simulating a transaction)
                Console.WriteLine("\n[3] Attempting to issue Asset #A102 to User ID 1...");
                IssueItem(1, "A102");

                // Example 4: Load Visualization Trends via User Lookback Parameter
                Console.WriteLine("\n[4] Loading Borrowing Trends for the past 30 days...");
                DisplayTable(GetBorrowingTrends(30));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[ERROR] Application execution fault: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // 1. SEARCH EQUIPMENT (Safe from SQL Injection)
        public static DataTable SearchEquipment(string keyword)
        {
            string query = "SELECT i.AssetNumber, t.TypeName, i.Status FROM EquipmentItem i " +
                           "INNER JOIN EquipmentType t ON i.TypeID = t.TypeID WHERE t.TypeName LIKE @Keyword";
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                return dt;
            }
        }

        // 2. VIEW AVAILABILITY 
        public static DataTable GetEquipmentByStatus(string status)
        {
            string query = "SELECT AssetNumber, Status FROM EquipmentItem WHERE Status = @Status";
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Status", status);
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                return dt;
            }
        }

        // 3. ISSUE AN ITEM (Protects against concurrent race conditions using Stored Procedure)
        public static void IssueItem(int userId, string assetNumber)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand cmd = new SqlCommand("sp_IssueEquipmentLoan", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@AssetNumber", assetNumber);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    Console.WriteLine("--> Success: Item issued successfully!");
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"--> Transaction Blocked: {ex.Message}");
                }
            }
        }

        // 4. PARAMETER-DRIVEN STATISTICS FOR VISUALIZATION
        public static DataTable GetBorrowingTrends(int daysLookback)
        {
            string query = "SELECT t.TypeName, COUNT(l.LoanID) AS TotalLoans FROM Loan l " +
                           "INNER JOIN EquipmentItem i ON l.AssetNumber = i.AssetNumber " +
                           "INNER JOIN EquipmentType t ON i.TypeID = t.TypeID " +
                           "WHERE l.CheckoutDate >= DATEADD(day, -@LookbackDays, GETDATE()) GROUP BY t.TypeName";
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@LookbackDays", daysLookback);
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                return dt;
            }
        }

        // Helper method to output database structures clearly inside the console window
        private static void DisplayTable(DataTable table)
        {
            if (table.Rows.Count == 0) Console.WriteLine("   No records found.");
            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                    Console.Write($"| {row[i]} ");
                Console.WriteLine("|");
            }
        }
    }
}
