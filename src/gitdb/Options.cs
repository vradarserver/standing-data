namespace GitDB
{
    class Options
    {
        public Command Command { get; set; }

        public string SqbFile { get; set; }

        public string Folder { get; set; }

        public string UpdateCreditsOnDayOfWeek { get; set; } = "Mon";

        public int MaxAgeHours { get; set; } = 36;
    }
}
