// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class UserVerificationStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.UserVerification";

        /// <summary>
        /// "Make sure to check your spam folder if you can&#39;t find the email."
        /// </summary>
        public static LocalisableString BoxInfoCheckSpam => new TranslatableString(getKey(@"box.info.check_spam"), @"Make sure to check your spam folder if you can't find the email.");

        /// <summary>
        /// "email recovery process here"
        /// </summary>
        public static LocalisableString BoxInfoRecoverLink => new TranslatableString(getKey(@"box.info.recover_link"), @"email recovery process here");

        /// <summary>
        /// "request another code"
        /// </summary>
        public static LocalisableString BoxInfoReissueLink => new TranslatableString(getKey(@"box.info.reissue_link"), @"request another code");

        /// <summary>
        /// "sign out"
        /// </summary>
        public static LocalisableString BoxInfoLogoutLink => new TranslatableString(getKey(@"box.info.logout_link"), @"sign out");

        /// <summary>
        /// "Please enter the code from your authenticator app."
        /// </summary>
        public static LocalisableString BoxTotpHeading => new TranslatableString(getKey(@"box_totp.heading"), @"Please enter the code from your authenticator app.");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}