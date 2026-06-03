namespace PunchCards.Domain.PunchMarks
{
    public record PunchMarkId(Guid Value)
    {
        public static PunchMarkId Empty()
        {
            return new PunchMarkId(Guid.Empty);
        }

        public static PunchMarkId New()
        {
            return new PunchMarkId(Guid.NewGuid());
        }

        public override string ToString()
        {
            return Value.ToString();
        }

    }
}
