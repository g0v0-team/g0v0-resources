// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class PageTitleStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.PageTitle";

        /// <summary>
        /// "beatmap listing"
        /// </summary>
        public static LocalisableString MainBeatmapsetsControllerIndex => new TranslatableString(getKey(@"main.beatmapsets_controller.index"), @"beatmap listing");

        /// <summary>
        /// "beatmap info"
        /// </summary>
        public static LocalisableString MainBeatmapsetsControllerShow => new TranslatableString(getKey(@"main.beatmapsets_controller.show"), @"beatmap info");

        /// <summary>
        /// "changelog"
        /// </summary>
        public static LocalisableString MainChangelogControllerDefault => new TranslatableString(getKey(@"main.changelog_controller._"), @"changelog");

        /// <summary>
        /// "dashboard"
        /// </summary>
        public static LocalisableString MainHomeControllerIndex => new TranslatableString(getKey(@"main.home_controller.index"), @"dashboard");

        /// <summary>
        /// "news"
        /// </summary>
        public static LocalisableString MainNewsControllerDefault => new TranslatableString(getKey(@"main.news_controller._"), @"news");

        /// <summary>
        /// "rankings"
        /// </summary>
        public static LocalisableString MainRankingControllerDefault => new TranslatableString(getKey(@"main.ranking_controller._"), @"rankings");

        /// <summary>
        /// "player info"
        /// </summary>
        public static LocalisableString MainUsersControllerDefault => new TranslatableString(getKey(@"main.users_controller._"), @"player info");

        /// <summary>
        /// "wiki"
        /// </summary>
        public static LocalisableString MainWikiControllerDefault => new TranslatableString(getKey(@"main.wiki_controller._"), @"wiki");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}