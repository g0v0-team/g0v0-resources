// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class GroupHistoryStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.GroupHistory";

        /// <summary>
        /// "View group history"
        /// </summary>
        public static LocalisableString View => new TranslatableString(getKey(@"view"), @"View group history");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}