// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class WikiStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Wiki";

        /// <summary>
        /// "Requested page is not yet translated to the selected language ({0}). Showing English version."
        /// </summary>
        public static LocalisableString ShowFallbackTranslation(LocalisableString language) => new TranslatableString(getKey(@"show.fallback_translation"), @"Requested page is not yet translated to the selected language ({0}). Showing English version.", language);

        /// <summary>
        /// "The content on this page is incomplete or outdated. If you are able to help out, please consider updating the article!"
        /// </summary>
        public static LocalisableString ShowIncompleteOrOutdated => new TranslatableString(getKey(@"show.incomplete_or_outdated"), @"The content on this page is incomplete or outdated. If you are able to help out, please consider updating the article!");

        /// <summary>
        /// "This page does not meet the standards of the osu! wiki and needs to be cleaned up or rewritten. If you are able to help out, please consider updating the article!"
        /// </summary>
        public static LocalisableString ShowNeedsCleanupOrRewrite => new TranslatableString(getKey(@"show.needs_cleanup_or_rewrite"), @"This page does not meet the standards of the osu! wiki and needs to be cleaned up or rewritten. If you are able to help out, please consider updating the article!");

        /// <summary>
        /// "This article is incomplete and waiting on someone to expand it."
        /// </summary>
        public static LocalisableString ShowStub => new TranslatableString(getKey(@"show.stub"), @"This article is incomplete and waiting on someone to expand it.");

        /// <summary>
        /// "Contents"
        /// </summary>
        public static LocalisableString ShowToc => new TranslatableString(getKey(@"show.toc"), @"Contents");

        /// <summary>
        /// "Show on GitHub"
        /// </summary>
        public static LocalisableString ShowEditLink => new TranslatableString(getKey(@"show.edit.link"), @"Show on GitHub");

        /// <summary>
        /// "This page contains an outdated translation of the original content. Please check the {0} for the most accurate information (and consider updating the translation if you are able to help out)!"
        /// </summary>
        public static LocalisableString ShowTranslationOutdated(LocalisableString @default) => new TranslatableString(getKey(@"show.translation.outdated"), @"This page contains an outdated translation of the original content. Please check the {0} for the most accurate information (and consider updating the translation if you are able to help out)!", @default);

        /// <summary>
        /// "English version"
        /// </summary>
        public static LocalisableString ShowTranslationDefault => new TranslatableString(getKey(@"show.translation.default"), @"English version");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}