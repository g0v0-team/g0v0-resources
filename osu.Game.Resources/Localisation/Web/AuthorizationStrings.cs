// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class AuthorizationStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Authorization";

        /// <summary>
        /// "Please sign in to proceed."
        /// </summary>
        public static LocalisableString RequireLogin => new TranslatableString(getKey(@"require_login"), @"Please sign in to proceed.");

        /// <summary>
        /// "Comments are disabled"
        /// </summary>
        public static LocalisableString CommentStoreDisabled => new TranslatableString(getKey(@"comment.store.disabled"), @"Comments are disabled");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}