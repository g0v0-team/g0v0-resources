// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class FollowsStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Follows";

        /// <summary>
        /// "mapping subscribers"
        /// </summary>
        public static LocalisableString MappingFollowers => new TranslatableString(getKey(@"mapping.followers"), @"mapping subscribers");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}