// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class CommentsStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Comments";

        /// <summary>
        /// "deleted"
        /// </summary>
        public static LocalisableString Deleted => new TranslatableString(getKey(@"deleted"), @"deleted");

        /// <summary>
        /// "{0} deleted comment|{0} deleted comments"
        /// </summary>
        public static LocalisableString DeletedCount(int countDelimited) => new PluralisableString(new TranslatableString(getKey(@"deleted_count"), @"{0} deleted comment|{0} deleted comments", countDelimited), countDelimited, '|');

        /// <summary>
        /// "pinned"
        /// </summary>
        public static LocalisableString Pinned => new TranslatableString(getKey(@"pinned"), @"pinned");

        /// <summary>
        /// "No comments yet."
        /// </summary>
        public static LocalisableString Empty => new TranslatableString(getKey(@"empty"), @"No comments yet.");

        /// <summary>
        /// "load replies"
        /// </summary>
        public static LocalisableString LoadReplies => new TranslatableString(getKey(@"load_replies"), @"load replies");

        /// <summary>
        /// "{0} reply|{0} replies"
        /// </summary>
        public static LocalisableString RepliesCount(int countDelimited) => new PluralisableString(new TranslatableString(getKey(@"replies_count"), @"{0} reply|{0} replies", countDelimited), countDelimited, '|');

        /// <summary>
        /// "Comments"
        /// </summary>
        public static LocalisableString Title => new TranslatableString(getKey(@"title"), @"Comments");

        /// <summary>
        /// "Sign in to comment"
        /// </summary>
        public static LocalisableString GuestButtonNew => new TranslatableString(getKey(@"guest_button.new"), @"Sign in to comment");

        /// <summary>
        /// "Sign in to reply"
        /// </summary>
        public static LocalisableString GuestButtonReply => new TranslatableString(getKey(@"guest_button.reply"), @"Sign in to reply");

        /// <summary>
        /// "Type new comment here"
        /// </summary>
        public static LocalisableString PlaceholderNew => new TranslatableString(getKey(@"placeholder.new"), @"Type new comment here");

        /// <summary>
        /// "Type your response here"
        /// </summary>
        public static LocalisableString PlaceholderReply => new TranslatableString(getKey(@"placeholder.reply"), @"Type your response here");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}