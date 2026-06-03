namespace PunchCards.Domain.PunchMarks
{
    internal class PunchMark
    {
        public PunchMarkId Id { get; }
        public CardId CardId { get; }
        public Card? Card { get; private set; }
        public int PunchIndex { get; private set; }
        public DateTime PunchedAt { get; private set; }

        private PunchMark(PunchMarkId id, CardId cardId, int punchIndex, DateTime punchedAt)
        {
            Id = id;
            CardId = cardId;
            PunchIndex = punchIndex;
            PunchedAt = punchedAt;
        }

        public static PunchMark New(PunchMarkId id, CardId cardId, int punchIndex)
        {
            return new PunchMark(id, cardId, punchIndex, DateTime.UtcNow);
        }
    }
}
