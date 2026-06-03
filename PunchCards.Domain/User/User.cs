namespace PunchCards.Domain.Users
{
    internal class User
    {
        public UserId Id { get;}
        public string Name { get; private set; }
        public string Email { get; private set; }
        public DateTime CreatedAt { get; }

        private readonly List<Card> _cards = new();

        private User(UserId id, string name, string email, DateTime createdAt)
        {
            Id = id;
            Name = name;
            Email = email;
            CreatedAt = createdAt;
        }

        public static User New(UserId id, string name,string email)
        {
            return new User(id, name, email, DateTime.UtcNow);
        }

        public void UpdateDetails(string name, string email)
        {
            Name = name;
            Email = email;
        }
    }
}
