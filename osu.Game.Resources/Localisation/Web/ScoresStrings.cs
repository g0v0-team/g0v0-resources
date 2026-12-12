// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class ScoresStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Scores";

        /// <summary>
        /// "Played by"
        /// </summary>
        public static LocalisableString ShowPlayerBy => new TranslatableString(getKey(@"show.player.by"), @"Played by");

        /// <summary>
        /// "Only personal best scores award pp"
        /// </summary>
        public static LocalisableString StatusNonBest => new TranslatableString(getKey(@"status.non_best"), @"Only personal best scores award pp");

        /// <summary>
        /// "pp is not awarded for this score"
        /// </summary>
        public static LocalisableString StatusNoPp => new TranslatableString(getKey(@"status.no_pp"), @"pp is not awarded for this score");

        /// <summary>
        /// "This score is still being calculated and will be displayed soon"
        /// </summary>
        public static LocalisableString StatusProcessing => new TranslatableString(getKey(@"status.processing"), @"This score is still being calculated and will be displayed soon");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}