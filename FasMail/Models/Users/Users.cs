using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FasMail.Models.Users
{
    public class Users
    {
        [Key]
        [Column("id")]
        public string Id { get; set; }

        [Column("nama_lengkap")]
        public string NamaLengkap { get; set; }

        [Column("email")]
        public string Email { get; set; }

        [Column("password")]
        public string Password { get; set; }

        [Column("role_id")]
        public string RoleId { get; set; }

    }
}
