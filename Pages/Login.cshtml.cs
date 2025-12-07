using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace LoginPage.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Password { get; set; }
        public void OnGet()
        {
        }
        private readonly string connectionString;
        public LoginModel(IConfiguration config)
        {
            connectionString = config.GetConnectionString("Default");
        }
        public void OnPost()
        {
            SqlConnection conn = new SqlConnection(connectionString);


            string query = $"SELECT * FROM dbo.Login WHERE Username={Username} AND Password={Password}";
            using (SqlCommand cmd = new SqlCommand(query))
            {
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (reader != null)
                        {
                            Console.WriteLine("det virkede");
                        }
                    }
                }
            }

            conn.Close();
            

        }
    }
}
