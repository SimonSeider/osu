// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Framework.Allocation;
using osu.Framework.Graphics.Sprites;
using osu.Game.Localisation;

namespace osu.Game.Overlays.Dialog
{
    /// <summary>
    /// A startup dialog shown on every launch of this unofficial fork.
    /// Informs the user that only custom servers are supported and provides
    /// a quick path to the API connection settings.
    /// </summary>
    public partial class UnofficialForkDialog : PopupDialog
    {
        public UnofficialForkDialog(Action showSettings)
        {
            HeaderText = DialogStrings.UnofficialForkHeaderText;
            BodyText = DialogStrings.UnofficialForkBodyText;
            Icon = FontAwesome.Solid.ExclamationTriangle;

            Buttons = new PopupDialogButton[]
            {
                new PopupDialogOkButton
                {
                    Text = DialogStrings.UnofficialForkOkayButton,
                    // HideDialogOnAction is true by default, so this just dismisses the dialog.
                    Action = null
                },
                new PopupDialogButton
                {
                    Text = DialogStrings.UnofficialForkSettingsButton,
                    Action = () =>
                    {
                        // Slight delay to let the dialog finish hiding before showing settings.
                        // The dialog hide is animated, so we schedule on the next frame.
                        showSettings?.Invoke();
                    }
                }
            };
        }
    }
}
