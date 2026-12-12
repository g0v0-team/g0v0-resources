// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class BeatmappacksStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Beatmappacks";

        /// <summary>
        /// "by {0}"
        /// </summary>
        public static LocalisableString ShowCreatedBy(LocalisableString author) => new TranslatableString(getKey(@"show.created_by"), @"by {0}", author);

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}