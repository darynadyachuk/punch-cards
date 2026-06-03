namespace PunchCards.Domain.Cards
{
    public record CardId(Guid Value)
    {
        public static CardId Empty()
        {
            return new CardId(Guid.Empty);
        }

        public static CardId New()
        {
            return new CardId(Guid.NewGuid());
        }

        public override string ToString()
        {
            return Value.ToString();
        }

    }
}
