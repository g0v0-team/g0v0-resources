// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class ForumStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Forum";

        /// <summary>
        /// "Subforums"
        /// </summary>
        public static LocalisableString Subforums => new TranslatableString(getKey(@"subforums"), @"Subforums");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}