// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class UsersStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.Users";

        /// <summary>
        /// "Block"
        /// </summary>
        public static LocalisableString BlocksButtonBlock => new TranslatableString(getKey(@"blocks.button.block"), @"Block");

        /// <summary>
        /// "Unblock"
        /// </summary>
        public static LocalisableString BlocksButtonUnblock => new TranslatableString(getKey(@"blocks.button.unblock"), @"Unblock");

        /// <summary>
        /// "Send message"
        /// </summary>
        public static LocalisableString CardSendMessage => new TranslatableString(getKey(@"card.send_message"), @"Send message");

        /// <summary>
        /// "Sign in"
        /// </summary>
        public static LocalisableString LoginButton => new TranslatableString(getKey(@"login.button"), @"Sign in");

        /// <summary>
        /// "Password"
        /// </summary>
        public static LocalisableString LoginPassword => new TranslatableString(getKey(@"login.password"), @"Password");

        /// <summary>
        /// "Username"
        /// </summary>
        public static LocalisableString LoginUsername => new TranslatableString(getKey(@"login.username"), @"Username");

        /// <summary>
        /// "Report"
        /// </summary>
        public static LocalisableString ReportButtonText => new TranslatableString(getKey(@"report.button_text"), @"Report");

        /// <summary>
        /// "Comments"
        /// </summary>
        public static LocalisableString ReportComments => new TranslatableString(getKey(@"report.comments"), @"Comments");

        /// <summary>
        /// "Please provide any information you believe could be useful."
        /// </summary>
        public static LocalisableString ReportPlaceholder => new TranslatableString(getKey(@"report.placeholder"), @"Please provide any information you believe could be useful.");

        /// <summary>
        /// "Reason"
        /// </summary>
        public static LocalisableString ReportReason => new TranslatableString(getKey(@"report.reason"), @"Reason");

        /// <summary>
        /// "Thanks for your report!"
        /// </summary>
        public static LocalisableString ReportThanks => new TranslatableString(getKey(@"report.thanks"), @"Thanks for your report!");

        /// <summary>
        /// "Send Report"
        /// </summary>
        public static LocalisableString ReportActionsSend => new TranslatableString(getKey(@"report.actions.send"), @"Send Report");

        /// <summary>
        /// "Cheating"
        /// </summary>
        public static LocalisableString ReportOptionsCheating => new TranslatableString(getKey(@"report.options.cheating"), @"Cheating");

        /// <summary>
        /// "Inappropriate chat behaviour"
        /// </summary>
        public static LocalisableString ReportOptionsInappropriateChat => new TranslatableString(getKey(@"report.options.inappropriate_chat"), @"Inappropriate chat behaviour");

        /// <summary>
        /// "Insulting me / others"
        /// </summary>
        public static LocalisableString ReportOptionsInsults => new TranslatableString(getKey(@"report.options.insults"), @"Insulting me / others");

        /// <summary>
        /// "Using multiple accounts"
        /// </summary>
        public static LocalisableString ReportOptionsMultipleAccounts => new TranslatableString(getKey(@"report.options.multiple_accounts"), @"Using multiple accounts");

        /// <summary>
        /// "Nonsense"
        /// </summary>
        public static LocalisableString ReportOptionsNonsense => new TranslatableString(getKey(@"report.options.nonsense"), @"Nonsense");

        /// <summary>
        /// "Other (type below)"
        /// </summary>
        public static LocalisableString ReportOptionsOther => new TranslatableString(getKey(@"report.options.other"), @"Other (type below)");

        /// <summary>
        /// "Spamming"
        /// </summary>
        public static LocalisableString ReportOptionsSpam => new TranslatableString(getKey(@"report.options.spam"), @"Spamming");

        /// <summary>
        /// "Inappropriate content"
        /// </summary>
        public static LocalisableString ReportOptionsUnwantedContent => new TranslatableString(getKey(@"report.options.unwanted_content"), @"Inappropriate content");

        /// <summary>
        /// "Here since the beginning"
        /// </summary>
        public static LocalisableString ShowFirstMembers => new TranslatableString(getKey(@"show.first_members"), @"Here since the beginning");

        /// <summary>
        /// "Currently online"
        /// </summary>
        public static LocalisableString ShowLastvisitOnline => new TranslatableString(getKey(@"show.lastvisit_online"), @"Currently online");

        /// <summary>
        /// "formerly known as"
        /// </summary>
        public static LocalisableString ShowPreviousUsernames => new TranslatableString(getKey(@"show.previous_usernames"), @"formerly known as");

        /// <summary>
        /// "Hide cover"
        /// </summary>
        public static LocalisableString ShowCoverTo0 => new TranslatableString(getKey(@"show.cover.to_0"), @"Hide cover");

        /// <summary>
        /// "Show cover"
        /// </summary>
        public static LocalisableString ShowCoverTo1 => new TranslatableString(getKey(@"show.cover.to_1"), @"Show cover");

        /// <summary>
        /// "Best Daily Streak"
        /// </summary>
        public static LocalisableString ShowDailyChallengeDailyStreakBest => new TranslatableString(getKey(@"show.daily_challenge.daily_streak_best"), @"Best Daily Streak");

        /// <summary>
        /// "Current Daily Streak"
        /// </summary>
        public static LocalisableString ShowDailyChallengeDailyStreakCurrent => new TranslatableString(getKey(@"show.daily_challenge.daily_streak_current"), @"Current Daily Streak");

        /// <summary>
        /// "Total Participation"
        /// </summary>
        public static LocalisableString ShowDailyChallengePlaycount => new TranslatableString(getKey(@"show.daily_challenge.playcount"), @"Total Participation");

        /// <summary>
        /// "Daily\nChallenge"
        /// </summary>
        public static LocalisableString ShowDailyChallengeTitle => new TranslatableString(getKey(@"show.daily_challenge.title"), @"Daily\nChallenge");

        /// <summary>
        /// "Top 10% Placements"
        /// </summary>
        public static LocalisableString ShowDailyChallengeTop10pPlacements => new TranslatableString(getKey(@"show.daily_challenge.top_10p_placements"), @"Top 10% Placements");

        /// <summary>
        /// "Top 50% Placements"
        /// </summary>
        public static LocalisableString ShowDailyChallengeTop50pPlacements => new TranslatableString(getKey(@"show.daily_challenge.top_50p_placements"), @"Top 50% Placements");

        /// <summary>
        /// "Best Weekly Streak"
        /// </summary>
        public static LocalisableString ShowDailyChallengeWeeklyStreakBest => new TranslatableString(getKey(@"show.daily_challenge.weekly_streak_best"), @"Best Weekly Streak");

        /// <summary>
        /// "Current Weekly Streak"
        /// </summary>
        public static LocalisableString ShowDailyChallengeWeeklyStreakCurrent => new TranslatableString(getKey(@"show.daily_challenge.weekly_streak_current"), @"Current Weekly Streak");

        /// <summary>
        /// "default game mode"
        /// </summary>
        public static LocalisableString ShowEditDefaultPlaymodeIsDefaultTooltip => new TranslatableString(getKey(@"show.edit.default_playmode.is_default_tooltip"), @"default game mode");

        /// <summary>
        /// "No recent plays"
        /// </summary>
        public static LocalisableString ShowExtraUnranked => new TranslatableString(getKey(@"show.extra.unranked"), @"No recent plays");

        /// <summary>
        /// "Beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsTitle => new TranslatableString(getKey(@"show.extra.beatmaps.title"), @"Beatmaps");

        /// <summary>
        /// "Favourite Beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsFavouriteTitle => new TranslatableString(getKey(@"show.extra.beatmaps.favourite.title"), @"Favourite Beatmaps");

        /// <summary>
        /// "Graveyarded Beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsGraveyardTitle => new TranslatableString(getKey(@"show.extra.beatmaps.graveyard.title"), @"Graveyarded Beatmaps");

        /// <summary>
        /// "Guest Participation Beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsGuestTitle => new TranslatableString(getKey(@"show.extra.beatmaps.guest.title"), @"Guest Participation Beatmaps");

        /// <summary>
        /// "Loved Beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsLovedTitle => new TranslatableString(getKey(@"show.extra.beatmaps.loved.title"), @"Loved Beatmaps");

        /// <summary>
        /// "Nominated Ranked Beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsNominatedTitle => new TranslatableString(getKey(@"show.extra.beatmaps.nominated.title"), @"Nominated Ranked Beatmaps");

        /// <summary>
        /// "Pending Beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsPendingTitle => new TranslatableString(getKey(@"show.extra.beatmaps.pending.title"), @"Pending Beatmaps");

        /// <summary>
        /// "Ranked Beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsRankedTitle => new TranslatableString(getKey(@"show.extra.beatmaps.ranked.title"), @"Ranked Beatmaps");

        /// <summary>
        /// "Historical"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalTitle => new TranslatableString(getKey(@"show.extra.historical.title"), @"Historical");

        /// <summary>
        /// "Play History"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalMonthlyPlaycountsTitle => new TranslatableString(getKey(@"show.extra.historical.monthly_playcounts.title"), @"Play History");

        /// <summary>
        /// "Plays"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalMonthlyPlaycountsCountLabel => new TranslatableString(getKey(@"show.extra.historical.monthly_playcounts.count_label"), @"Plays");

        /// <summary>
        /// "times played"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalMostPlayedCount => new TranslatableString(getKey(@"show.extra.historical.most_played.count"), @"times played");

        /// <summary>
        /// "Most Played Beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalMostPlayedTitle => new TranslatableString(getKey(@"show.extra.historical.most_played.title"), @"Most Played Beatmaps");

        /// <summary>
        /// "Recent Plays (24h)"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalRecentPlaysTitle => new TranslatableString(getKey(@"show.extra.historical.recent_plays.title"), @"Recent Plays (24h)");

        /// <summary>
        /// "Replays Watched History"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalReplaysWatchedCountsTitle => new TranslatableString(getKey(@"show.extra.historical.replays_watched_counts.title"), @"Replays Watched History");

        /// <summary>
        /// "Replays Watched"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalReplaysWatchedCountsCountLabel => new TranslatableString(getKey(@"show.extra.historical.replays_watched_counts.count_label"), @"Replays Watched");

        /// <summary>
        /// "Kudosu!"
        /// </summary>
        public static LocalisableString ShowExtraKudosuTitle => new TranslatableString(getKey(@"show.extra.kudosu.title"), @"Kudosu!");

        /// <summary>
        /// "Total Kudosu Earned"
        /// </summary>
        public static LocalisableString ShowExtraKudosuTotal => new TranslatableString(getKey(@"show.extra.kudosu.total"), @"Total Kudosu Earned");

        /// <summary>
        /// "This user hasn&#39;t received any kudosu!"
        /// </summary>
        public static LocalisableString ShowExtraKudosuEntryEmpty => new TranslatableString(getKey(@"show.extra.kudosu.entry.empty"), @"This user hasn't received any kudosu!");

        /// <summary>
        /// "me!"
        /// </summary>
        public static LocalisableString ShowExtraMeTitle => new TranslatableString(getKey(@"show.extra.me.title"), @"me!");

        /// <summary>
        /// "Medals"
        /// </summary>
        public static LocalisableString ShowExtraMedalsTitle => new TranslatableString(getKey(@"show.extra.medals.title"), @"Medals");

        /// <summary>
        /// "Recent"
        /// </summary>
        public static LocalisableString ShowExtraRecentActivityTitle => new TranslatableString(getKey(@"show.extra.recent_activity.title"), @"Recent");

        /// <summary>
        /// "Only ranked beatmaps award pp"
        /// </summary>
        public static LocalisableString ShowExtraTopRanksNotRanked => new TranslatableString(getKey(@"show.extra.top_ranks.not_ranked"), @"Only ranked beatmaps award pp");

        /// <summary>
        /// "weighted {0}"
        /// </summary>
        public static LocalisableString ShowExtraTopRanksPpWeight(LocalisableString percentage) => new TranslatableString(getKey(@"show.extra.top_ranks.pp_weight"), @"weighted {0}", percentage);

        /// <summary>
        /// "Scores"
        /// </summary>
        public static LocalisableString ShowExtraTopRanksTitle => new TranslatableString(getKey(@"show.extra.top_ranks.title"), @"Scores");

        /// <summary>
        /// "Best Performance"
        /// </summary>
        public static LocalisableString ShowExtraTopRanksBestTitle => new TranslatableString(getKey(@"show.extra.top_ranks.best.title"), @"Best Performance");

        /// <summary>
        /// "First Place Scores"
        /// </summary>
        public static LocalisableString ShowExtraTopRanksFirstTitle => new TranslatableString(getKey(@"show.extra.top_ranks.first.title"), @"First Place Scores");

        /// <summary>
        /// "Pinned Scores"
        /// </summary>
        public static LocalisableString ShowExtraTopRanksPinnedTitle => new TranslatableString(getKey(@"show.extra.top_ranks.pinned.title"), @"Pinned Scores");

        /// <summary>
        /// "Ranked Play"
        /// </summary>
        public static LocalisableString ShowMatchmakingTitle => new TranslatableString(getKey(@"show.matchmaking.title"), @"Ranked Play");

        /// <summary>
        /// "Country Ranking"
        /// </summary>
        public static LocalisableString ShowRankCountrySimple => new TranslatableString(getKey(@"show.rank.country_simple"), @"Country Ranking");

        /// <summary>
        /// "Global Ranking"
        /// </summary>
        public static LocalisableString ShowRankGlobalSimple => new TranslatableString(getKey(@"show.rank.global_simple"), @"Global Ranking");

        /// <summary>
        /// "Highest rank: {0} on {1}"
        /// </summary>
        public static LocalisableString ShowRankHighest(LocalisableString rank, LocalisableString date) => new TranslatableString(getKey(@"show.rank.highest"), @"Highest rank: {0} on {1}", rank, date);

        /// <summary>
        /// "A new Star Rating / PP algorithm is {0}."
        /// </summary>
        public static LocalisableString ShowScoreProcessingTitle(LocalisableString link) => new TranslatableString(getKey(@"show.score_processing.title"), @"A new Star Rating / PP algorithm is {0}.", link);

        /// <summary>
        /// "being deployed"
        /// </summary>
        public static LocalisableString ShowScoreProcessingTitleLink => new TranslatableString(getKey(@"show.score_processing.title_link"), @"being deployed");

        /// <summary>
        /// "Recent scores may not be immediately reflected in user profiles."
        /// </summary>
        public static LocalisableString ShowScoreProcessingMessage => new TranslatableString(getKey(@"show.score_processing.message"), @"Recent scores may not be immediately reflected in user profiles.");

        /// <summary>
        /// "Top {0}"
        /// </summary>
        public static LocalisableString ShowSeasonStatsDivisionTopPercentage(LocalisableString value) => new TranslatableString(getKey(@"show.season_stats.division_top_percentage"), @"Top {0}", value);

        /// <summary>
        /// "Spotlights"
        /// </summary>
        public static LocalisableString ShowSeasonStatsLabel => new TranslatableString(getKey(@"show.season_stats.label"), @"Spotlights");

        /// <summary>
        /// "Total score"
        /// </summary>
        public static LocalisableString ShowSeasonStatsTotalScore => new TranslatableString(getKey(@"show.season_stats.total_score"), @"Total score");

        /// <summary>
        /// "Solo Play"
        /// </summary>
        public static LocalisableString ShowSoloTitle => new TranslatableString(getKey(@"show.solo.title"), @"Solo Play");

        /// <summary>
        /// "Hit Accuracy"
        /// </summary>
        public static LocalisableString ShowStatsHitAccuracy => new TranslatableString(getKey(@"show.stats.hit_accuracy"), @"Hit Accuracy");

        /// <summary>
        /// "Hits Per Play"
        /// </summary>
        public static LocalisableString ShowStatsHitsPerPlay => new TranslatableString(getKey(@"show.stats.hits_per_play"), @"Hits Per Play");

        /// <summary>
        /// "Level {0}"
        /// </summary>
        public static LocalisableString ShowStatsLevel(LocalisableString level) => new TranslatableString(getKey(@"show.stats.level"), @"Level {0}", level);

        /// <summary>
        /// "progress to next level"
        /// </summary>
        public static LocalisableString ShowStatsLevelProgress => new TranslatableString(getKey(@"show.stats.level_progress"), @"progress to next level");

        /// <summary>
        /// "Maximum Combo"
        /// </summary>
        public static LocalisableString ShowStatsMaximumCombo => new TranslatableString(getKey(@"show.stats.maximum_combo"), @"Maximum Combo");

        /// <summary>
        /// "Medals"
        /// </summary>
        public static LocalisableString ShowStatsMedals => new TranslatableString(getKey(@"show.stats.medals"), @"Medals");

        /// <summary>
        /// "Play Count"
        /// </summary>
        public static LocalisableString ShowStatsPlayCount => new TranslatableString(getKey(@"show.stats.play_count"), @"Play Count");

        /// <summary>
        /// "Total Play Time"
        /// </summary>
        public static LocalisableString ShowStatsPlayTime => new TranslatableString(getKey(@"show.stats.play_time"), @"Total Play Time");

        /// <summary>
        /// "Ranked Score"
        /// </summary>
        public static LocalisableString ShowStatsRankedScore => new TranslatableString(getKey(@"show.stats.ranked_score"), @"Ranked Score");

        /// <summary>
        /// "Replays Watched by Others"
        /// </summary>
        public static LocalisableString ShowStatsReplaysWatchedByOthers => new TranslatableString(getKey(@"show.stats.replays_watched_by_others"), @"Replays Watched by Others");

        /// <summary>
        /// "Total Hits"
        /// </summary>
        public static LocalisableString ShowStatsTotalHits => new TranslatableString(getKey(@"show.stats.total_hits"), @"Total Hits");

        /// <summary>
        /// "Total Score"
        /// </summary>
        public static LocalisableString ShowStatsTotalScore => new TranslatableString(getKey(@"show.stats.total_score"), @"Total Score");

        /// <summary>
        /// "All"
        /// </summary>
        public static LocalisableString StatusAll => new TranslatableString(getKey(@"status.all"), @"All");

        /// <summary>
        /// "Online"
        /// </summary>
        public static LocalisableString StatusOnline => new TranslatableString(getKey(@"status.online"), @"Online");

        /// <summary>
        /// "Offline"
        /// </summary>
        public static LocalisableString StatusOffline => new TranslatableString(getKey(@"status.offline"), @"Offline");

        /// <summary>
        /// "Brick view"
        /// </summary>
        public static LocalisableString ViewModeBrick => new TranslatableString(getKey(@"view_mode.brick"), @"Brick view");

        /// <summary>
        /// "Card view"
        /// </summary>
        public static LocalisableString ViewModeCard => new TranslatableString(getKey(@"view_mode.card"), @"Card view");

        /// <summary>
        /// "List view"
        /// </summary>
        public static LocalisableString ViewModeList => new TranslatableString(getKey(@"view_mode.list"), @"List view");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}