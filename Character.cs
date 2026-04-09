class Character
{
    public string Name { get; set; }
    public string Role { get; set; }
    public int Level { get; set; }
    public int Health { get; set; }
    public int Gold { get; set; }
    public CharacterStatus Status { get; set; }

    public Character(string name, string role, int level, int health, int gold, CharacterStatus status)
    {
        Name = name;
        Role = role;
        Level = level;
        Health = health;
        Gold = gold;
        Status = status;
    }

    public override string ToString()
    {
        return $"{Name} | {Role} | lvl {Level} | hp {Health} | gold {Gold} | {Status}";
    }
}
