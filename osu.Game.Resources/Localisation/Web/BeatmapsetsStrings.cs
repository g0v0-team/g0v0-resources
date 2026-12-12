// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class BeatmapsetsStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Beatmapsets";

        /// <summary>
        /// "This beatmap is currently not available for download."
        /// </summary>
        public static LocalisableString AvailabilityDisabled => new TranslatableString(getKey(@"availability.disabled"), @"This beatmap is currently not available for download.");

        /// <summary>
        /// "Portions of this beatmap have been removed at the request of the creator or a third-party rights holder."
        /// </summary>
        public static LocalisableString AvailabilityPartsRemoved => new TranslatableString(getKey(@"availability.parts-removed"), @"Portions of this beatmap have been removed at the request of the creator or a third-party rights holder.");

        /// <summary>
        /// "Check here for more information."
        /// </summary>
        public static LocalisableString AvailabilityMoreInfo => new TranslatableString(getKey(@"availability.more-info"), @"Check here for more information.");

        /// <summary>
        /// "Slow down, play more."
        /// </summary>
        public static LocalisableString DownloadLimitExceeded => new TranslatableString(getKey(@"download.limit_exceeded"), @"Slow down, play more.");

        /// <summary>
        /// "Featured Artist"
        /// </summary>
        public static LocalisableString FeaturedArtistBadgeLabel => new TranslatableString(getKey(@"featured_artist_badge.label"), @"Featured Artist");

        /// <summary>
        /// "download"
        /// </summary>
        public static LocalisableString PanelDownloadAll => new TranslatableString(getKey(@"panel.download.all"), @"download");

        /// <summary>
        /// "download with video"
        /// </summary>
        public static LocalisableString PanelDownloadVideo => new TranslatableString(getKey(@"panel.download.video"), @"download with video");

        /// <summary>
        /// "download without video"
        /// </summary>
        public static LocalisableString PanelDownloadNoVideo => new TranslatableString(getKey(@"panel.download.no_video"), @"download without video");

        /// <summary>
        /// "Explicit"
        /// </summary>
        public static LocalisableString NsfwBadgeLabel => new TranslatableString(getKey(@"nsfw_badge.label"), @"Explicit");

        /// <summary>
        /// "by {0}"
        /// </summary>
        public static LocalisableString ShowDetailsByArtist(LocalisableString artist) => new TranslatableString(getKey(@"show.details.by_artist"), @"by {0}", artist);

        /// <summary>
        /// "favourite this beatmap"
        /// </summary>
        public static LocalisableString ShowDetailsFavourite => new TranslatableString(getKey(@"show.details.favourite"), @"favourite this beatmap");

        /// <summary>
        /// "sign in to favourite this beatmap"
        /// </summary>
        public static LocalisableString ShowDetailsFavouriteLogin => new TranslatableString(getKey(@"show.details.favourite_login"), @"sign in to favourite this beatmap");

        /// <summary>
        /// "mapped by {0}"
        /// </summary>
        public static LocalisableString ShowDetailsMappedBy(LocalisableString mapper) => new TranslatableString(getKey(@"show.details.mapped_by"), @"mapped by {0}", mapper);

        /// <summary>
        /// "unfavourite this beatmap"
        /// </summary>
        public static LocalisableString ShowDetailsUnfavourite => new TranslatableString(getKey(@"show.details.unfavourite"), @"unfavourite this beatmap");

        /// <summary>
        /// "Download"
        /// </summary>
        public static LocalisableString ShowDetailsDownloadDefault => new TranslatableString(getKey(@"show.details.download._"), @"Download");

        /// <summary>
        /// "without Video"
        /// </summary>
        public static LocalisableString ShowDetailsDownloadNoVideo => new TranslatableString(getKey(@"show.details.download.no-video"), @"without Video");

        /// <summary>
        /// "with Video"
        /// </summary>
        public static LocalisableString ShowDetailsDownloadVideo => new TranslatableString(getKey(@"show.details.download.video"), @"with Video");

        /// <summary>
        /// "Description"
        /// </summary>
        public static LocalisableString ShowInfoDescription => new TranslatableString(getKey(@"show.info.description"), @"Description");

        /// <summary>
        /// "Genre"
        /// </summary>
        public static LocalisableString ShowInfoGenre => new TranslatableString(getKey(@"show.info.genre"), @"Genre");

        /// <summary>
        /// "Language"
        /// </summary>
        public static LocalisableString ShowInfoLanguage => new TranslatableString(getKey(@"show.info.language"), @"Language");

        /// <summary>
        /// "Mapper Tags"
        /// </summary>
        public static LocalisableString ShowInfoMapperTags => new TranslatableString(getKey(@"show.info.mapper_tags"), @"Mapper Tags");

        /// <summary>
        /// "Nominators"
        /// </summary>
        public static LocalisableString ShowInfoNominators => new TranslatableString(getKey(@"show.info.nominators"), @"Nominators");

        /// <summary>
        /// "Points of Failure"
        /// </summary>
        public static LocalisableString ShowInfoPointsOfFailure => new TranslatableString(getKey(@"show.info.points-of-failure"), @"Points of Failure");

        /// <summary>
        /// "Source"
        /// </summary>
        public static LocalisableString ShowInfoSource => new TranslatableString(getKey(@"show.info.source"), @"Source");

        /// <summary>
        /// "This beatmap contains storyboard"
        /// </summary>
        public static LocalisableString ShowInfoStoryboard => new TranslatableString(getKey(@"show.info.storyboard"), @"This beatmap contains storyboard");

        /// <summary>
        /// "Success Rate"
        /// </summary>
        public static LocalisableString ShowInfoSuccessRate => new TranslatableString(getKey(@"show.info.success-rate"), @"Success Rate");

        /// <summary>
        /// "User Tags"
        /// </summary>
        public static LocalisableString ShowInfoUserTags => new TranslatableString(getKey(@"show.info.user_tags"), @"User Tags");

        /// <summary>
        /// "This beatmap contains video"
        /// </summary>
        public static LocalisableString ShowInfoVideo => new TranslatableString(getKey(@"show.info.video"), @"This beatmap contains video");

        /// <summary>
        /// "Country Ranking"
        /// </summary>
        public static LocalisableString ShowScoreboardCountry => new TranslatableString(getKey(@"show.scoreboard.country"), @"Country Ranking");

        /// <summary>
        /// "Friend Ranking"
        /// </summary>
        public static LocalisableString ShowScoreboardFriend => new TranslatableString(getKey(@"show.scoreboard.friend"), @"Friend Ranking");

        /// <summary>
        /// "Global Ranking"
        /// </summary>
        public static LocalisableString ShowScoreboardGlobal => new TranslatableString(getKey(@"show.scoreboard.global"), @"Global Ranking");

        /// <summary>
        /// "Team Ranking"
        /// </summary>
        public static LocalisableString ShowScoreboardTeam => new TranslatableString(getKey(@"show.scoreboard.team"), @"Team Ranking");

        /// <summary>
        /// "Accuracy"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersAccuracy => new TranslatableString(getKey(@"show.scoreboard.headers.accuracy"), @"Accuracy");

        /// <summary>
        /// "Max Combo"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersCombo => new TranslatableString(getKey(@"show.scoreboard.headers.combo"), @"Max Combo");

        /// <summary>
        /// "Mods"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersMods => new TranslatableString(getKey(@"show.scoreboard.headers.mods"), @"Mods");

        /// <summary>
        /// "Player"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersPlayer => new TranslatableString(getKey(@"show.scoreboard.headers.player"), @"Player");

        /// <summary>
        /// "pp"
        /// </summary>
        public static LocalisableString ShowScoreboardHeaderspp => new TranslatableString(getKey(@"show.scoreboard.headers.pp"), @"pp");

        /// <summary>
        /// "Rank"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersRank => new TranslatableString(getKey(@"show.scoreboard.headers.rank"), @"Rank");

        /// <summary>
        /// "Score"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersScore => new TranslatableString(getKey(@"show.scoreboard.headers.score"), @"Score");

        /// <summary>
        /// "Total Score"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersScoreTotal => new TranslatableString(getKey(@"show.scoreboard.headers.score_total"), @"Total Score");

        /// <summary>
        /// "Time"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersTime => new TranslatableString(getKey(@"show.scoreboard.headers.time"), @"Time");

        /// <summary>
        /// "No one from your country has set a score on this map yet!"
        /// </summary>
        public static LocalisableString ShowScoreboardNoScoresCountry => new TranslatableString(getKey(@"show.scoreboard.no_scores.country"), @"No one from your country has set a score on this map yet!");

        /// <summary>
        /// "None of your friends have set a score on this map yet!"
        /// </summary>
        public static LocalisableString ShowScoreboardNoScoresFriend => new TranslatableString(getKey(@"show.scoreboard.no_scores.friend"), @"None of your friends have set a score on this map yet!");

        /// <summary>
        /// "No scores yet. Maybe you should try setting some?"
        /// </summary>
        public static LocalisableString ShowScoreboardNoScoresGlobal => new TranslatableString(getKey(@"show.scoreboard.no_scores.global"), @"No scores yet. Maybe you should try setting some?");

        /// <summary>
        /// "No one from your team has set a score on this map yet!"
        /// </summary>
        public static LocalisableString ShowScoreboardNoScoresTeam => new TranslatableString(getKey(@"show.scoreboard.no_scores.team"), @"No one from your team has set a score on this map yet!");

        /// <summary>
        /// "Circle Size"
        /// </summary>
        public static LocalisableString ShowStatsCs => new TranslatableString(getKey(@"show.stats.cs"), @"Circle Size");

        /// <summary>
        /// "Key Count"
        /// </summary>
        public static LocalisableString ShowStatsCsMania => new TranslatableString(getKey(@"show.stats.cs-mania"), @"Key Count");

        /// <summary>
        /// "HP Drain"
        /// </summary>
        public static LocalisableString ShowStatsDrain => new TranslatableString(getKey(@"show.stats.drain"), @"HP Drain");

        /// <summary>
        /// "Accuracy"
        /// </summary>
        public static LocalisableString ShowStatsAccuracy => new TranslatableString(getKey(@"show.stats.accuracy"), @"Accuracy");

        /// <summary>
        /// "Approach Rate"
        /// </summary>
        public static LocalisableString ShowStatsAr => new TranslatableString(getKey(@"show.stats.ar"), @"Approach Rate");

        /// <summary>
        /// "Star Rating"
        /// </summary>
        public static LocalisableString ShowStatsStars => new TranslatableString(getKey(@"show.stats.stars"), @"Star Rating");

        /// <summary>
        /// "Length (Drain length: {0})"
        /// </summary>
        public static LocalisableString ShowStatsTotalLength(LocalisableString hitLength) => new TranslatableString(getKey(@"show.stats.total_length"), @"Length (Drain length: {0})", hitLength);

        /// <summary>
        /// "BPM"
        /// </summary>
        public static LocalisableString ShowStatsBpm => new TranslatableString(getKey(@"show.stats.bpm"), @"BPM");

        /// <summary>
        /// "Circle Count"
        /// </summary>
        public static LocalisableString ShowStatsCountCircles => new TranslatableString(getKey(@"show.stats.count_circles"), @"Circle Count");

        /// <summary>
        /// "Slider Count"
        /// </summary>
        public static LocalisableString ShowStatsCountSliders => new TranslatableString(getKey(@"show.stats.count_sliders"), @"Slider Count");

        /// <summary>
        /// "Online offset: {0}"
        /// </summary>
        public static LocalisableString ShowStatsOffset(LocalisableString offset) => new TranslatableString(getKey(@"show.stats.offset"), @"Online offset: {0}", offset);

        /// <summary>
        /// "User Rating"
        /// </summary>
        public static LocalisableString ShowStatsUserRating => new TranslatableString(getKey(@"show.stats.user-rating"), @"User Rating");

        /// <summary>
        /// "Rating Spread"
        /// </summary>
        public static LocalisableString ShowStatsRatingSpread => new TranslatableString(getKey(@"show.stats.rating-spread"), @"Rating Spread");

        /// <summary>
        /// "Nominations"
        /// </summary>
        public static LocalisableString ShowStatsNominations => new TranslatableString(getKey(@"show.stats.nominations"), @"Nominations");

        /// <summary>
        /// "Playcount"
        /// </summary>
        public static LocalisableString ShowStatsPlaycount => new TranslatableString(getKey(@"show.stats.playcount"), @"Playcount");

        /// <summary>
        /// "Favourites"
        /// </summary>
        public static LocalisableString ShowStatsFavourites => new TranslatableString(getKey(@"show.stats.favourites"), @"Favourites");

        /// <summary>
        /// "No favourites yet"
        /// </summary>
        public static LocalisableString ShowStatsNoFavourites => new TranslatableString(getKey(@"show.stats.no_favourites"), @"No favourites yet");

        /// <summary>
        /// "Ranked"
        /// </summary>
        public static LocalisableString ShowStatusRanked => new TranslatableString(getKey(@"show.status.ranked"), @"Ranked");

        /// <summary>
        /// "Approved"
        /// </summary>
        public static LocalisableString ShowStatusApproved => new TranslatableString(getKey(@"show.status.approved"), @"Approved");

        /// <summary>
        /// "Loved"
        /// </summary>
        public static LocalisableString ShowStatusLoved => new TranslatableString(getKey(@"show.status.loved"), @"Loved");

        /// <summary>
        /// "Qualified"
        /// </summary>
        public static LocalisableString ShowStatusQualified => new TranslatableString(getKey(@"show.status.qualified"), @"Qualified");

        /// <summary>
        /// "WIP"
        /// </summary>
        public static LocalisableString ShowStatusWip => new TranslatableString(getKey(@"show.status.wip"), @"WIP");

        /// <summary>
        /// "Pending"
        /// </summary>
        public static LocalisableString ShowStatusPending => new TranslatableString(getKey(@"show.status.pending"), @"Pending");

        /// <summary>
        /// "Graveyard"
        /// </summary>
        public static LocalisableString ShowStatusGraveyard => new TranslatableString(getKey(@"show.status.graveyard"), @"Graveyard");

        /// <summary>
        /// "Spotlight"
        /// </summary>
        public static LocalisableString SpotlightBadgeLabel => new TranslatableString(getKey(@"spotlight_badge.label"), @"Spotlight");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}