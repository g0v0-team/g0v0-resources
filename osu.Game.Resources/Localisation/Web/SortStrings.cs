// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class SortStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Sort";

        /// <summary>
        /// "Sort by"
        /// </summary>
        public static LocalisableString Default => new TranslatableString(getKey(@"_"), @"Sort by");

        /// <summary>
        /// "All"
        /// </summary>
        public static LocalisableString All => new TranslatableString(getKey(@"all"), @"All");

        /// <summary>
        /// "Friends"
        /// </summary>
        public static LocalisableString Friends => new TranslatableString(getKey(@"friends"), @"Friends");

        /// <summary>
        /// "Recently active"
        /// </summary>
        public static LocalisableString LastVisit => new TranslatableString(getKey(@"last_visit"), @"Recently active");

        /// <summary>
        /// "Recent"
        /// </summary>
        public static LocalisableString New => new TranslatableString(getKey(@"new"), @"Recent");

        /// <summary>
        /// "Old"
        /// </summary>
        public static LocalisableString Old => new TranslatableString(getKey(@"old"), @"Old");

        /// <summary>
        /// "Rank"
        /// </summary>
        public static LocalisableString Rank => new TranslatableString(getKey(@"rank"), @"Rank");

        /// <summary>
        /// "Top"
        /// </summary>
        public static LocalisableString Top => new TranslatableString(getKey(@"top"), @"Top");

        /// <summary>
        /// "Username"
        /// </summary>
        public static LocalisableString Username => new TranslatableString(getKey(@"username"), @"Username");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}