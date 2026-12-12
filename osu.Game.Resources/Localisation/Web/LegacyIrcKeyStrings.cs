// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class LegacyIrcKeyStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.LegacyIrcKey";

        /// <summary>
        /// "New Legacy IRC Password"
        /// </summary>
        public static LocalisableString New => new TranslatableString(getKey(@"new"), @"New Legacy IRC Password");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}