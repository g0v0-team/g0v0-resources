// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class ModelValidationStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.ModelValidation";

        /// <summary>
        /// "Invalid {0} specified."
        /// </summary>
        public static LocalisableString Invalid(LocalisableString attribute) => new TranslatableString(getKey(@"invalid"), @"Invalid {0} specified.", attribute);

        /// <summary>
        /// "Email address"
        /// </summary>
        public static LocalisableString UserAttributesUserEmail => new TranslatableString(getKey(@"user.attributes.user_email"), @"Email address");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}