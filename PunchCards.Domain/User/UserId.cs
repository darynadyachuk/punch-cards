namespace PunchCards.Domain.Users
{
    public record UserId(string Value)
    {
        public static UserId FromClerk(string clerkId)
        {
            return new UserId(clerkId);
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
