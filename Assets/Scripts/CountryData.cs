using UnityEngine;

public static class CountryDatabase
{
    public static readonly string[] Names = new string[]
    {
        "USA", "United Kingdom", "Iran", "New Zealand", "Palestine",
        "Brazil", "France", "Germany", "Japan", "Canada",
        "Australia", "China", "India", "Italy", "Spain",
        "Mexico", "South Korea", "Turkey", "Argentina", "Netherlands",
        "Sweden", "Norway", "Portugal", "Switzerland", "Egypt"
    };

    public static readonly string[] Codes = new string[]
    {
        "US", "GB", "IR", "NZ", "PS",
        "BR", "FR", "DE", "JP", "CA",
        "AU", "CN", "IN", "IT", "ES",
        "MX", "KR", "TR", "AR", "NL",
        "SE", "NO", "PT", "CH", "EG"
    };

    public const int Count = 25;
}
