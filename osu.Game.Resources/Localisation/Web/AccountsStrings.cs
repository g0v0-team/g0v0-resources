// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class AccountsStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Accounts";

        /// <summary>
        /// "Notifications"
        /// </summary>
        public static LocalisableString NotificationsTitle => new TranslatableString(getKey(@"notifications.title"), @"Notifications");

        /// <summary>
        /// "block private messages from people not on your friends list"
        /// </summary>
        public static LocalisableString PrivacyFriendsOnly => new TranslatableString(getKey(@"privacy.friends_only"), @"block private messages from people not on your friends list");

        /// <summary>
        /// "this block also applies to g0v0! multiplayer invites and ranked play duel requests"
        /// </summary>
        public static LocalisableString PrivacyFriendsOnlyInfo => new TranslatableString(getKey(@"privacy.friends_only_info"), @"this block also applies to g0v0! multiplayer invites and ranked play duel requests");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}