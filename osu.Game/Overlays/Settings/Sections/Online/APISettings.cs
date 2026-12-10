// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Net.Http;
using System.Threading.Tasks;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Localisation;
using osu.Game.Configuration;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Localisation;

namespace osu.Game.Overlays.Settings.Sections.Online
{
    public partial class APISettings : SettingsSubsection
    {
        protected override LocalisableString Header => OnlineSettingsStrings.APIConnectionHeader;

        private SettingsItemV2 apiHostItem = null!;
        private readonly Bindable<string> apiHostBindable = new Bindable<string>();
        private OsuConfigManager config = null!;

        [BackgroundDependencyLoader]
        private void load(OsuConfigManager cfg)
        {
            config = cfg;
            apiHostBindable.BindTo(config.GetBindable<string>(OsuSetting.CustomAPIConnectionHost));

            var textBox = new FormTextBox
            {
                Caption = OnlineSettingsStrings.CustomAPIConnectionHost,
                HintText = OnlineSettingsStrings.CustomAPIConnectionHostHint,
                PlaceholderText = OnlineSettingsStrings.CustomAPIConnectionHostPlaceholder,
                Current = apiHostBindable,
            };

            // Only validate when the user finishes editing (commits/loses focus),
            // not on every keystroke.
            textBox.OnCommit += (_, _) => validateApiConnection();

            apiHostItem = new SettingsItemV2(textBox);

            // Show the restart-required note whenever a host is entered.
            apiHostItem.Note.Value = updateRestartNote();

            apiHostBindable.ValueChanged += _ =>
            {
                // Persist the config change to disk immediately.
                config.SetValue(OsuSetting.CustomAPIConnectionHost, apiHostBindable.Value);

                // Update the restart note on the update thread.
                Scheduler.Add(() => apiHostItem.Note.Value = updateRestartNote());
            };

            Children = new Drawable[]
            {
                apiHostItem,
            };
        }

        private SettingsNote.Data? updateRestartNote()
        {
            if (string.IsNullOrWhiteSpace(apiHostBindable.Value))
                return null;

            return new SettingsNote.Data(
                OnlineSettingsStrings.CustomAPIConnectionHostRestartRequired,
                SettingsNote.Type.Warning);
        }

        private async void validateApiConnection()
        {
            string host = apiHostBindable.Value.TrimEnd('/');
            if (!host.Contains(@"://"))
                host = @"https://" + host;

            string testUrl = $@"{host}/api/v2";

            LocalisableString text;
            SettingsNote.Type type;

            try
            {
                using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
                var response = await httpClient.GetAsync(testUrl).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    text = OnlineSettingsStrings.CustomAPIConnectionHostValid;
                    type = SettingsNote.Type.Informational;
                }
                else
                {
                    text = OnlineSettingsStrings.CustomAPIConnectionHostReachableButUnexpected;
                    type = SettingsNote.Type.Warning;
                }
            }
            catch (Exception)
            {
                text = OnlineSettingsStrings.CustomAPIConnectionHostUnreachable;
                type = SettingsNote.Type.Critical;
            }

            // Marshal UI update back to the game's update thread.
            Scheduler.Add(() => apiHostItem.Note.Value = new SettingsNote.Data(text, type));
        }
    }
}
