// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class CommonStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Common";

        /// <summary>
        /// "Saved"
        /// </summary>
        public static LocalisableString Saved => new TranslatableString(getKey(@"saved"), @"Saved");

        /// <summary>
        /// ", "
        /// </summary>
        public static LocalisableString ArrayAndWordsConnector => new TranslatableString(getKey(@"array_and.words_connector"), @", ");

        /// <summary>
        /// " and "
        /// </summary>
        public static LocalisableString ArrayAndTwoWordsConnector => new TranslatableString(getKey(@"array_and.two_words_connector"), @" and ");

        /// <summary>
        /// ", and "
        /// </summary>
        public static LocalisableString ArrayAndLastWordConnector => new TranslatableString(getKey(@"array_and.last_word_connector"), @", and ");

        /// <summary>
        /// "Return to previous position"
        /// </summary>
        public static LocalisableString ButtonsBackToPrevious => new TranslatableString(getKey(@"buttons.back_to_previous"), @"Return to previous position");

        /// <summary>
        /// "Back to top"
        /// </summary>
        public static LocalisableString ButtonsBackToTop => new TranslatableString(getKey(@"buttons.back_to_top"), @"Back to top");

        /// <summary>
        /// "Cancel"
        /// </summary>
        public static LocalisableString ButtonsCancel => new TranslatableString(getKey(@"buttons.cancel"), @"Cancel");

        /// <summary>
        /// "Clear"
        /// </summary>
        public static LocalisableString ButtonsClear => new TranslatableString(getKey(@"buttons.clear"), @"Clear");

        /// <summary>
        /// "Close"
        /// </summary>
        public static LocalisableString ButtonsClose => new TranslatableString(getKey(@"buttons.close"), @"Close");

        /// <summary>
        /// "collapse"
        /// </summary>
        public static LocalisableString ButtonsCollapse => new TranslatableString(getKey(@"buttons.collapse"), @"collapse");

        /// <summary>
        /// "Delete"
        /// </summary>
        public static LocalisableString ButtonsDelete => new TranslatableString(getKey(@"buttons.delete"), @"Delete");

        /// <summary>
        /// "Edit"
        /// </summary>
        public static LocalisableString ButtonsEdit => new TranslatableString(getKey(@"buttons.edit"), @"Edit");

        /// <summary>
        /// "expand"
        /// </summary>
        public static LocalisableString ButtonsExpand => new TranslatableString(getKey(@"buttons.expand"), @"expand");

        /// <summary>
        /// "hide"
        /// </summary>
        public static LocalisableString ButtonsHide => new TranslatableString(getKey(@"buttons.hide"), @"hide");

        /// <summary>
        /// "permalink"
        /// </summary>
        public static LocalisableString ButtonsPermalink => new TranslatableString(getKey(@"buttons.permalink"), @"permalink");

        /// <summary>
        /// "Post"
        /// </summary>
        public static LocalisableString ButtonsPost => new TranslatableString(getKey(@"buttons.post"), @"Post");

        /// <summary>
        /// "Reply"
        /// </summary>
        public static LocalisableString ButtonsReply => new TranslatableString(getKey(@"buttons.reply"), @"Reply");

        /// <summary>
        /// "Save"
        /// </summary>
        public static LocalisableString ButtonsSave => new TranslatableString(getKey(@"buttons.save"), @"Save");

        /// <summary>
        /// "see more"
        /// </summary>
        public static LocalisableString ButtonsSeeMore => new TranslatableString(getKey(@"buttons.see_more"), @"see more");

        /// <summary>
        /// "Show deleted"
        /// </summary>
        public static LocalisableString ButtonsShowDeleted => new TranslatableString(getKey(@"buttons.show_deleted"), @"Show deleted");

        /// <summary>
        /// "show more"
        /// </summary>
        public static LocalisableString ButtonsShowMore => new TranslatableString(getKey(@"buttons.show_more"), @"show more");

        /// <summary>
        /// "Update"
        /// </summary>
        public static LocalisableString ButtonsUpdate => new TranslatableString(getKey(@"buttons.update"), @"Update");

        /// <summary>
        /// "{0} hour|{0} hours"
        /// </summary>
        public static LocalisableString CountHours(int countDelimited) => new PluralisableString(new TranslatableString(getKey(@"count.hours"), @"{0} hour|{0} hours", countDelimited), countDelimited, '|');

        /// <summary>
        /// "{0} minute|{0} minutes"
        /// </summary>
        public static LocalisableString CountMinutes(int countDelimited) => new PluralisableString(new TranslatableString(getKey(@"count.minutes"), @"{0} minute|{0} minutes", countDelimited), countDelimited, '|');

        /// <summary>
        /// "Keyboard"
        /// </summary>
        public static LocalisableString DeviceKeyboard => new TranslatableString(getKey(@"device.keyboard"), @"Keyboard");

        /// <summary>
        /// "Mouse"
        /// </summary>
        public static LocalisableString DeviceMouse => new TranslatableString(getKey(@"device.mouse"), @"Mouse");

        /// <summary>
        /// "Tablet"
        /// </summary>
        public static LocalisableString DeviceTablet => new TranslatableString(getKey(@"device.tablet"), @"Tablet");

        /// <summary>
        /// "Touch Screen"
        /// </summary>
        public static LocalisableString DeviceTouch => new TranslatableString(getKey(@"device.touch"), @"Touch Screen");

        /// <summary>
        /// "search..."
        /// </summary>
        public static LocalisableString InputSearch => new TranslatableString(getKey(@"input.search"), @"search...");

        /// <summary>
        /// "prev"
        /// </summary>
        public static LocalisableString PaginationPrevious => new TranslatableString(getKey(@"pagination.previous"), @"prev");

        /// <summary>
        /// "next"
        /// </summary>
        public static LocalisableString PaginationNext => new TranslatableString(getKey(@"pagination.next"), @"next");

        /// <summary>
        /// "{0} day ago|{0} days ago"
        /// </summary>
        public static LocalisableString TimeDaysAgo(int countDelimited) => new PluralisableString(new TranslatableString(getKey(@"time.days_ago"), @"{0} day ago|{0} days ago", countDelimited), countDelimited, '|');

        /// <summary>
        /// "now"
        /// </summary>
        public static LocalisableString TimeNow => new TranslatableString(getKey(@"time.now"), @"now");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}