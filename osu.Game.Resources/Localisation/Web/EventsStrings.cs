// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class EventsStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Events";

        /// <summary>
        /// "This user hasn&#39;t done anything notable recently!"
        /// </summary>
        public static LocalisableString Empty => new TranslatableString(getKey(@"empty"), @"This user hasn't done anything notable recently!");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}