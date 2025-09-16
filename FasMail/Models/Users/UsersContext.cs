using FasMail.Helpers;
using Npgsql;

namespace FasMail.Models.Users
{
    public class UsersContext
    {
        private readonly string _constr;
        private string _errorMsg;
        public UsersContext(string connString)
        {
            _constr = connString;
        }
        public bool RegisterPerson(Users person)
        {
            bool result = false;
            string query = string.Format(@"INSERT INTO users (nama_lengkap, email, password, role_id) 
                                  VALUES (@nama_lengkap, @email, @password, @role_id)");
            PostgresHelper db = new PostgresHelper(this._constr);

            try
            {
                NpgsqlCommand cmd = db.GetNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@nama_lengkap", person.NamaLengkap);
                cmd.Parameters.AddWithValue("@email", person.Email);
                cmd.Parameters.AddWithValue("@password", person.Password);
                cmd.Parameters.AddWithValue("@role_id", person.RoleId);

                int rowsAffected = cmd.ExecuteNonQuery();
                result = rowsAffected > 0;
                Console.WriteLine("Error in Register User: " + result);
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                _errorMsg = ex.Message;
                Console.WriteLine("Error in Register User: " + ex.Message);
            }

            return result;
        }
    }
}
