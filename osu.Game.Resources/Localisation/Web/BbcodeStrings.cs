// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class BbcodeStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Bbcode";

        /// <summary>
        /// "Bold"
        /// </summary>
        public static LocalisableString Bold => new TranslatableString(getKey(@"bold"), @"Bold");

        /// <summary>
        /// "Help"
        /// </summary>
        public static LocalisableString Help => new TranslatableString(getKey(@"help"), @"Help");

        /// <summary>
        /// "Image"
        /// </summary>
        public static LocalisableString Image => new TranslatableString(getKey(@"image"), @"Image");

        /// <summary>
        /// "Italic"
        /// </summary>
        public static LocalisableString Italic => new TranslatableString(getKey(@"italic"), @"Italic");

        /// <summary>
        /// "Link"
        /// </summary>
        public static LocalisableString Link => new TranslatableString(getKey(@"link"), @"Link");

        /// <summary>
        /// "List"
        /// </summary>
        public static LocalisableString List => new TranslatableString(getKey(@"list"), @"List");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}