// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class LegacyApiKeyStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.LegacyApiKey";

        /// <summary>
        /// "New Legacy API Key"
        /// </summary>
        public static LocalisableString New => new TranslatableString(getKey(@"new"), @"New Legacy API Key");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}