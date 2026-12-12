// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class NewsStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.News";

        /// <summary>
        /// "frontpage"
        /// </summary>
        public static LocalisableString IndexTitleInfo => new TranslatableString(getKey(@"index.title.info"), @"frontpage");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}