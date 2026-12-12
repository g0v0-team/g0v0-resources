// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class HomeStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Home";

        /// <summary>
        /// "type to search"
        /// </summary>
        public static LocalisableString SearchPlaceholder => new TranslatableString(getKey(@"search.placeholder"), @"type to search");

        /// <summary>
        /// "New Ranked Beatmaps"
        /// </summary>
        public static LocalisableString UserBeatmapsNew => new TranslatableString(getKey(@"user.beatmaps.new"), @"New Ranked Beatmaps");

        /// <summary>
        /// "Popular Beatmaps"
        /// </summary>
        public static LocalisableString UserBeatmapsPopular => new TranslatableString(getKey(@"user.beatmaps.popular"), @"Popular Beatmaps");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}