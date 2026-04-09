class PartyEvent
{
    public int TurnNumber { get; set; }
    public string Description { get; set; }
    public EventType Type { get; set; }
    public int StatChange { get; set; }

    public PartyEvent(int turnNumber, string description, EventType type, int statChange)
    {
        TurnNumber = turnNumber;
        Description = description;
        Type = type;
        StatChange = statChange;
    }

    public override string ToString()
    {
        return $"Turn {TurnNumber} | {Type} | {Description} | change: {StatChange}";
    }
}
