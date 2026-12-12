// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Resources.Localisation.Web
{
    public static class BeatmapDiscussionsStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.Web.BeatmapDiscussions";

        /// <summary>
        /// "Beatmap Status"
        /// </summary>
        public static LocalisableString IndexFormBeatmapsetStatusDefault => new TranslatableString(getKey(@"index.form.beatmapset_status._"), @"Beatmap Status");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}