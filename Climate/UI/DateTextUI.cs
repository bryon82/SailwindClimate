using UnityEngine;
using static Climate.Configs;

namespace Climate
{
    internal class DateTextUI
    {
        internal static TextMesh textMesh;

        internal static void UpdateDateText()
        {
            var day = GameState.day % yearLength.Value;
            var year = GameState.day / yearLength.Value;

            string season;
            int seasonDay;
            int seasonLength;

            if (yearLength.Value == 92)
            {
                seasonLength = 23;
                if (day < seasonLength)
                {
                    season = "Winter";
                    seasonDay = day + 1;
                }
                else if (day < 2 * seasonLength)
                {
                    season = "Spring";
                    seasonDay = day - seasonLength + 1;
                }
                else if (day < 3 * seasonLength)
                {
                    season = "Summer";
                    seasonDay = day - 2 * seasonLength + 1;
                }
                else
                {
                    season = "Autumn";
                    seasonDay = day - 3 * seasonLength + 1;
                }
            }
            else
            {
                seasonLength = 91;
                if (day >= 355 || day <= 80)
                {
                    season = "Winter";

                    // Dec 21 = day 355
                    if (day >= 355)
                        seasonDay = day - 354;
                    else
                        seasonDay = day + 11;
                }
                else if (day <= 171)
                {
                    season = "Spring";
                    seasonDay = day - 80;
                }
                else if (day <= 263)
                {
                    season = "Summer";
                    seasonDay = day - 171;
                    seasonLength = 92;
                }
                else
                {
                    season = "Autumn";
                    seasonDay = day - 263;
                }
            }

            textMesh.text = $"Year: {year}  Day: {day}    {season} ({seasonDay}/{seasonLength})";
        }
    }
}
