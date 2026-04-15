namespace user_service.Domain.Entities
{
    public interface IUserRepository
    {
        User GetByEmail(string email);
        void Add(User user);
        void Update(User user);
        void ChangePassword(string oldPassword, string newPassword);
        void Active(Guid id);
        void Desactive(Guid id);        
    }
}
