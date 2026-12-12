// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class LayoutStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Layout";

        /// <summary>
        /// "info"
        /// </summary>
        public static LocalisableString HeaderBeatmapsetsShow => new TranslatableString(getKey(@"header.beatmapsets.show"), @"info");

        /// <summary>
        /// "listing"
        /// </summary>
        public static LocalisableString HeaderChangelogIndex => new TranslatableString(getKey(@"header.changelog.index"), @"listing");

        /// <summary>
        /// "index"
        /// </summary>
        public static LocalisableString HeaderHelpIndex => new TranslatableString(getKey(@"header.help.index"), @"index");

        /// <summary>
        /// "modding"
        /// </summary>
        public static LocalisableString HeaderUsersModding => new TranslatableString(getKey(@"header.users.modding"), @"modding");

        /// <summary>
        /// "info"
        /// </summary>
        public static LocalisableString HeaderUsersShow => new TranslatableString(getKey(@"header.users.show"), @"info");

        /// <summary>
        /// "I&#39;ve forgotten my details"
        /// </summary>
        public static LocalisableString PopupLoginLoginForgot => new TranslatableString(getKey(@"popup_login.login.forgot"), @"I've forgotten my details");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}