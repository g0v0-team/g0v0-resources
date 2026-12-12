// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class MatchesStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Matches";

        /// <summary>
        /// "Combo"
        /// </summary>
        public static LocalisableString MatchScoreStatsCombo => new TranslatableString(getKey(@"match.score.stats.combo"), @"Combo");

        /// <summary>
        /// "Head-to-head"
        /// </summary>
        public static LocalisableString MatchTeamTypesHeadToHead => new TranslatableString(getKey(@"match.team_types.head_to_head"), @"Head-to-head");

        /// <summary>
        /// "Team VS"
        /// </summary>
        public static LocalisableString MatchTeamTypesTeamVersus => new TranslatableString(getKey(@"match.team_types.team_versus"), @"Team VS");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}