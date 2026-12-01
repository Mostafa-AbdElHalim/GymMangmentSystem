using GymMangmentSystem.Entities.Enums;

namespace GymMangmentSystem.Entities
{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; }




    }
}
