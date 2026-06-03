namespace PunchCards.Domain.Cards
{
    internal class Card
    {
        private readonly List<PunchMark> _punches = new();

        public CardId Id { get; }
        public UserId UserId { get; }
        public User? User { get; private set; }
        public string Title { get; private set;}
        public int TotalMarks { get; private set;}
        public string? IconName { get; private set;}
        public string? BackgroundStyle { get; private set;}
        public bool IsCompleted { get; private set;}
        public DateTime CreatedAt { get;}

        public IReadOnlyCollection<PunchMark> Punches => _punches.AsReadOnly();
        private Card(CardId id, UserId userId, string title, int totalMarks, string iconName, string backgroundStyle, bool isCompleted, DateTime createdAt)
        {
            Id = id;
            UserId = userId;
            Title = title;
            TotalMarks = totalMarks;
            IconName = iconName;
            BackgroundStyle = backgroundStyle;
            IsCompleted = isCompleted;
            CreatedAt = createdAt;
        }

        public static Card New(CardId id, UserId userId, string title, int totalMarks, string iconName, string backgroundStyle)
        {
            return new Card(id, userId, title, totalMarks, iconName, backgroundStyle, false, DateTime.UtcNow);
        }

        public void UpdateDetails(string title, int totalMarks, string iconName, string backgroundStyle)
        {
            Title = title;
            TotalMarks = totalMarks;
            IconName = iconName;
            BackgroundStyle = backgroundStyle;
        }

        public void Mark(int punchIndex)
        {
            var mark = PunchMark.New(PunchMarkId.New(), Id, punchIndex);

            _punches.Add(mark);

            if (_punches.Count == TotalMarks)
            {
                IsCompleted = true;
            }
        }
    }
}
