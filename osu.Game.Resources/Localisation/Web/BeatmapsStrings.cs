// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class BeatmapsStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Beatmaps";

        /// <summary>
        /// "Hype: {0}/{1}"
        /// </summary>
        public static LocalisableString HypeRequiredText(LocalisableString current, LocalisableString required) => new TranslatableString(getKey(@"hype.required_text"), @"Hype: {0}/{1}", current, required);

        /// <summary>
        /// "Nominations: {0}/{1}"
        /// </summary>
        public static LocalisableString NominationsRequiredText(LocalisableString current, LocalisableString required) => new TranslatableString(getKey(@"nominations.required_text"), @"Nominations: {0}/{1}", current, required);

        /// <summary>
        /// "type in keywords..."
        /// </summary>
        public static LocalisableString ListingSearchPrompt => new TranslatableString(getKey(@"listing.search.prompt"), @"type in keywords...");

        /// <summary>
        /// "... nope, nothing found."
        /// </summary>
        public static LocalisableString ListingSearchNotFoundQuote => new TranslatableString(getKey(@"listing.search.not-found-quote"), @"... nope, nothing found.");

        /// <summary>
        /// "Extra"
        /// </summary>
        public static LocalisableString ListingSearchFiltersExtra => new TranslatableString(getKey(@"listing.search.filters.extra"), @"Extra");

        /// <summary>
        /// "General"
        /// </summary>
        public static LocalisableString ListingSearchFiltersGeneral => new TranslatableString(getKey(@"listing.search.filters.general"), @"General");

        /// <summary>
        /// "Genre"
        /// </summary>
        public static LocalisableString ListingSearchFiltersGenre => new TranslatableString(getKey(@"listing.search.filters.genre"), @"Genre");

        /// <summary>
        /// "Language"
        /// </summary>
        public static LocalisableString ListingSearchFiltersLanguage => new TranslatableString(getKey(@"listing.search.filters.language"), @"Language");

        /// <summary>
        /// "Mode"
        /// </summary>
        public static LocalisableString ListingSearchFiltersMode => new TranslatableString(getKey(@"listing.search.filters.mode"), @"Mode");

        /// <summary>
        /// "Explicit Content"
        /// </summary>
        public static LocalisableString ListingSearchFiltersNsfw => new TranslatableString(getKey(@"listing.search.filters.nsfw"), @"Explicit Content");

        /// <summary>
        /// "Played"
        /// </summary>
        public static LocalisableString ListingSearchFiltersPlayed => new TranslatableString(getKey(@"listing.search.filters.played"), @"Played");

        /// <summary>
        /// "Rank Achieved"
        /// </summary>
        public static LocalisableString ListingSearchFiltersRank => new TranslatableString(getKey(@"listing.search.filters.rank"), @"Rank Achieved");

        /// <summary>
        /// "Categories"
        /// </summary>
        public static LocalisableString ListingSearchFiltersStatus => new TranslatableString(getKey(@"listing.search.filters.status"), @"Categories");

        /// <summary>
        /// "Title"
        /// </summary>
        public static LocalisableString ListingSearchSortingTitle => new TranslatableString(getKey(@"listing.search.sorting.title"), @"Title");

        /// <summary>
        /// "Artist"
        /// </summary>
        public static LocalisableString ListingSearchSortingArtist => new TranslatableString(getKey(@"listing.search.sorting.artist"), @"Artist");

        /// <summary>
        /// "Difficulty"
        /// </summary>
        public static LocalisableString ListingSearchSortingDifficulty => new TranslatableString(getKey(@"listing.search.sorting.difficulty"), @"Difficulty");

        /// <summary>
        /// "Favourites"
        /// </summary>
        public static LocalisableString ListingSearchSortingFavourites => new TranslatableString(getKey(@"listing.search.sorting.favourites"), @"Favourites");

        /// <summary>
        /// "Updated"
        /// </summary>
        public static LocalisableString ListingSearchSortingUpdated => new TranslatableString(getKey(@"listing.search.sorting.updated"), @"Updated");

        /// <summary>
        /// "Ranked"
        /// </summary>
        public static LocalisableString ListingSearchSortingRanked => new TranslatableString(getKey(@"listing.search.sorting.ranked"), @"Ranked");

        /// <summary>
        /// "Rating"
        /// </summary>
        public static LocalisableString ListingSearchSortingRating => new TranslatableString(getKey(@"listing.search.sorting.rating"), @"Rating");

        /// <summary>
        /// "Plays"
        /// </summary>
        public static LocalisableString ListingSearchSortingPlays => new TranslatableString(getKey(@"listing.search.sorting.plays"), @"Plays");

        /// <summary>
        /// "Relevance"
        /// </summary>
        public static LocalisableString ListingSearchSortingRelevance => new TranslatableString(getKey(@"listing.search.sorting.relevance"), @"Relevance");

        /// <summary>
        /// "Nominations"
        /// </summary>
        public static LocalisableString ListingSearchSortingNominations => new TranslatableString(getKey(@"listing.search.sorting.nominations"), @"Nominations");

        /// <summary>
        /// "Include converted beatmaps"
        /// </summary>
        public static LocalisableString GeneralConverts => new TranslatableString(getKey(@"general.converts"), @"Include converted beatmaps");

        /// <summary>
        /// "Featured Artists"
        /// </summary>
        public static LocalisableString GeneralFeaturedArtists => new TranslatableString(getKey(@"general.featured_artists"), @"Featured Artists");

        /// <summary>
        /// "Subscribed mappers"
        /// </summary>
        public static LocalisableString GeneralFollows => new TranslatableString(getKey(@"general.follows"), @"Subscribed mappers");

        /// <summary>
        /// "Recommended difficulty"
        /// </summary>
        public static LocalisableString GeneralRecommended => new TranslatableString(getKey(@"general.recommended"), @"Recommended difficulty");

        /// <summary>
        /// "Spotlighted beatmaps"
        /// </summary>
        public static LocalisableString GeneralSpotlights => new TranslatableString(getKey(@"general.spotlights"), @"Spotlighted beatmaps");

        /// <summary>
        /// "Any"
        /// </summary>
        public static LocalisableString ModeAny => new TranslatableString(getKey(@"mode.any"), @"Any");

        /// <summary>
        /// "Any"
        /// </summary>
        public static LocalisableString StatusAny => new TranslatableString(getKey(@"status.any"), @"Any");

        /// <summary>
        /// "Favourites"
        /// </summary>
        public static LocalisableString StatusFavourites => new TranslatableString(getKey(@"status.favourites"), @"Favourites");

        /// <summary>
        /// "Graveyard"
        /// </summary>
        public static LocalisableString StatusGraveyard => new TranslatableString(getKey(@"status.graveyard"), @"Graveyard");

        /// <summary>
        /// "Has Leaderboard"
        /// </summary>
        public static LocalisableString StatusLeaderboard => new TranslatableString(getKey(@"status.leaderboard"), @"Has Leaderboard");

        /// <summary>
        /// "Loved"
        /// </summary>
        public static LocalisableString StatusLoved => new TranslatableString(getKey(@"status.loved"), @"Loved");

        /// <summary>
        /// "My Maps"
        /// </summary>
        public static LocalisableString StatusMine => new TranslatableString(getKey(@"status.mine"), @"My Maps");

        /// <summary>
        /// "Pending"
        /// </summary>
        public static LocalisableString StatusPending => new TranslatableString(getKey(@"status.pending"), @"Pending");

        /// <summary>
        /// "WIP"
        /// </summary>
        public static LocalisableString StatusWip => new TranslatableString(getKey(@"status.wip"), @"WIP");

        /// <summary>
        /// "Qualified"
        /// </summary>
        public static LocalisableString StatusQualified => new TranslatableString(getKey(@"status.qualified"), @"Qualified");

        /// <summary>
        /// "Ranked"
        /// </summary>
        public static LocalisableString StatusRanked => new TranslatableString(getKey(@"status.ranked"), @"Ranked");

        /// <summary>
        /// "Any"
        /// </summary>
        public static LocalisableString GenreAny => new TranslatableString(getKey(@"genre.any"), @"Any");

        /// <summary>
        /// "Unspecified"
        /// </summary>
        public static LocalisableString GenreUnspecified => new TranslatableString(getKey(@"genre.unspecified"), @"Unspecified");

        /// <summary>
        /// "Video Game"
        /// </summary>
        public static LocalisableString GenreVideoGame => new TranslatableString(getKey(@"genre.video-game"), @"Video Game");

        /// <summary>
        /// "Anime"
        /// </summary>
        public static LocalisableString GenreAnime => new TranslatableString(getKey(@"genre.anime"), @"Anime");

        /// <summary>
        /// "Rock"
        /// </summary>
        public static LocalisableString GenreRock => new TranslatableString(getKey(@"genre.rock"), @"Rock");

        /// <summary>
        /// "Pop"
        /// </summary>
        public static LocalisableString GenrePop => new TranslatableString(getKey(@"genre.pop"), @"Pop");

        /// <summary>
        /// "Other"
        /// </summary>
        public static LocalisableString GenreOther => new TranslatableString(getKey(@"genre.other"), @"Other");

        /// <summary>
        /// "Novelty"
        /// </summary>
        public static LocalisableString GenreNovelty => new TranslatableString(getKey(@"genre.novelty"), @"Novelty");

        /// <summary>
        /// "Hip Hop"
        /// </summary>
        public static LocalisableString GenreHipHop => new TranslatableString(getKey(@"genre.hip-hop"), @"Hip Hop");

        /// <summary>
        /// "Electronic"
        /// </summary>
        public static LocalisableString GenreElectronic => new TranslatableString(getKey(@"genre.electronic"), @"Electronic");

        /// <summary>
        /// "Metal"
        /// </summary>
        public static LocalisableString GenreMetal => new TranslatableString(getKey(@"genre.metal"), @"Metal");

        /// <summary>
        /// "Classical"
        /// </summary>
        public static LocalisableString GenreClassical => new TranslatableString(getKey(@"genre.classical"), @"Classical");

        /// <summary>
        /// "Folk"
        /// </summary>
        public static LocalisableString GenreFolk => new TranslatableString(getKey(@"genre.folk"), @"Folk");

        /// <summary>
        /// "Jazz"
        /// </summary>
        public static LocalisableString GenreJazz => new TranslatableString(getKey(@"genre.jazz"), @"Jazz");

        /// <summary>
        /// "Any"
        /// </summary>
        public static LocalisableString LanguageAny => new TranslatableString(getKey(@"language.any"), @"Any");

        /// <summary>
        /// "English"
        /// </summary>
        public static LocalisableString LanguageEnglish => new TranslatableString(getKey(@"language.english"), @"English");

        /// <summary>
        /// "Chinese"
        /// </summary>
        public static LocalisableString LanguageChinese => new TranslatableString(getKey(@"language.chinese"), @"Chinese");

        /// <summary>
        /// "French"
        /// </summary>
        public static LocalisableString LanguageFrench => new TranslatableString(getKey(@"language.french"), @"French");

        /// <summary>
        /// "German"
        /// </summary>
        public static LocalisableString LanguageGerman => new TranslatableString(getKey(@"language.german"), @"German");

        /// <summary>
        /// "Italian"
        /// </summary>
        public static LocalisableString LanguageItalian => new TranslatableString(getKey(@"language.italian"), @"Italian");

        /// <summary>
        /// "Japanese"
        /// </summary>
        public static LocalisableString LanguageJapanese => new TranslatableString(getKey(@"language.japanese"), @"Japanese");

        /// <summary>
        /// "Korean"
        /// </summary>
        public static LocalisableString LanguageKorean => new TranslatableString(getKey(@"language.korean"), @"Korean");

        /// <summary>
        /// "Spanish"
        /// </summary>
        public static LocalisableString LanguageSpanish => new TranslatableString(getKey(@"language.spanish"), @"Spanish");

        /// <summary>
        /// "Swedish"
        /// </summary>
        public static LocalisableString LanguageSwedish => new TranslatableString(getKey(@"language.swedish"), @"Swedish");

        /// <summary>
        /// "Russian"
        /// </summary>
        public static LocalisableString LanguageRussian => new TranslatableString(getKey(@"language.russian"), @"Russian");

        /// <summary>
        /// "Polish"
        /// </summary>
        public static LocalisableString LanguagePolish => new TranslatableString(getKey(@"language.polish"), @"Polish");

        /// <summary>
        /// "Instrumental"
        /// </summary>
        public static LocalisableString LanguageInstrumental => new TranslatableString(getKey(@"language.instrumental"), @"Instrumental");

        /// <summary>
        /// "Other"
        /// </summary>
        public static LocalisableString LanguageOther => new TranslatableString(getKey(@"language.other"), @"Other");

        /// <summary>
        /// "Unspecified"
        /// </summary>
        public static LocalisableString LanguageUnspecified => new TranslatableString(getKey(@"language.unspecified"), @"Unspecified");

        /// <summary>
        /// "Hide"
        /// </summary>
        public static LocalisableString NsfwExclude => new TranslatableString(getKey(@"nsfw.exclude"), @"Hide");

        /// <summary>
        /// "Show"
        /// </summary>
        public static LocalisableString NsfwInclude => new TranslatableString(getKey(@"nsfw.include"), @"Show");

        /// <summary>
        /// "Any"
        /// </summary>
        public static LocalisableString PlayedAny => new TranslatableString(getKey(@"played.any"), @"Any");

        /// <summary>
        /// "Played"
        /// </summary>
        public static LocalisableString PlayedPlayed => new TranslatableString(getKey(@"played.played"), @"Played");

        /// <summary>
        /// "Unplayed"
        /// </summary>
        public static LocalisableString PlayedUnplayed => new TranslatableString(getKey(@"played.unplayed"), @"Unplayed");

        /// <summary>
        /// "Has Video"
        /// </summary>
        public static LocalisableString ExtraVideo => new TranslatableString(getKey(@"extra.video"), @"Has Video");

        /// <summary>
        /// "Has Storyboard"
        /// </summary>
        public static LocalisableString ExtraStoryboard => new TranslatableString(getKey(@"extra.storyboard"), @"Has Storyboard");

        /// <summary>
        /// "Silver SS"
        /// </summary>
        public static LocalisableString RankXH => new TranslatableString(getKey(@"rank.xh"), @"Silver SS");

        /// <summary>
        /// "SS"
        /// </summary>
        public static LocalisableString RankX => new TranslatableString(getKey(@"rank.x"), @"SS");

        /// <summary>
        /// "Silver S"
        /// </summary>
        public static LocalisableString RankSH => new TranslatableString(getKey(@"rank.sh"), @"Silver S");

        /// <summary>
        /// "S"
        /// </summary>
        public static LocalisableString RankS => new TranslatableString(getKey(@"rank.s"), @"S");

        /// <summary>
        /// "A"
        /// </summary>
        public static LocalisableString RankA => new TranslatableString(getKey(@"rank.a"), @"A");

        /// <summary>
        /// "B"
        /// </summary>
        public static LocalisableString RankB => new TranslatableString(getKey(@"rank.b"), @"B");

        /// <summary>
        /// "C"
        /// </summary>
        public static LocalisableString RankC => new TranslatableString(getKey(@"rank.c"), @"C");

        /// <summary>
        /// "D"
        /// </summary>
        public static LocalisableString RankD => new TranslatableString(getKey(@"rank.d"), @"D");

        /// <summary>
        /// "Playcount: {0}"
        /// </summary>
        public static LocalisableString PanelPlaycount(LocalisableString count) => new TranslatableString(getKey(@"panel.playcount"), @"Playcount: {0}", count);

        /// <summary>
        /// "Favourites: {0}"
        /// </summary>
        public static LocalisableString PanelFavourites(LocalisableString count) => new TranslatableString(getKey(@"panel.favourites"), @"Favourites: {0}", count);

        /// <summary>
        /// "4K"
        /// </summary>
        public static LocalisableString VariantMania4k => new TranslatableString(getKey(@"variant.mania.4k"), @"4K");

        /// <summary>
        /// "7K"
        /// </summary>
        public static LocalisableString VariantMania7k => new TranslatableString(getKey(@"variant.mania.7k"), @"7K");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
