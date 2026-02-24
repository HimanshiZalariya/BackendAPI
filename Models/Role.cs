using BackendApi.Enums;

namespace BackendApi.Models
{
    public class Role
    {
        public int Id { get; set; }
        public RoleEnum Name { get; set; }
        public ICollection<User> Users { get; set; }
    }
}
