// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class ReportStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Report";

        /// <summary>
        /// "Report"
        /// </summary>
        public static LocalisableString CommentButton => new TranslatableString(getKey(@"comment.button"), @"Report");

        /// <summary>
        /// "Report {0}&#39;s comment?"
        /// </summary>
        public static LocalisableString CommentTitle(LocalisableString username) => new TranslatableString(getKey(@"comment.title"), @"Report {0}'s comment?", username);

        /// <summary>
        /// "Report"
        /// </summary>
        public static LocalisableString UserButton => new TranslatableString(getKey(@"user.button"), @"Report");

        /// <summary>
        /// "Report {0}?"
        /// </summary>
        public static LocalisableString UserTitle(LocalisableString username) => new TranslatableString(getKey(@"user.title"), @"Report {0}?", username);

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}