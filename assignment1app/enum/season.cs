namespace assignment1app.@enum
{
    public enum Season
    {
        Spring,
        Summer,
        Autumn,
        Winter 
     }
    public static class Seasonrange
    {
        public static string GetRange(Season season)
        {
            return season switch
            {
                Season.Spring => "March to May",
                Season.Summer => "June to August",
                Season.Autumn => "September to November",
                Season.Winter => "December to February",
                _ => "Unknown"
            };
        }
    }
}
