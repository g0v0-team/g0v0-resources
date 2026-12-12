// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class ErrorsStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Errors";

        /// <summary>
        /// "Unknown error occurred."
        /// </summary>
        public static LocalisableString Unknown => new TranslatableString(getKey(@"unknown"), @"Unknown error occurred.");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}