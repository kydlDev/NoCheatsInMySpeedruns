using System.Collections.Generic;

namespace NoCheatsInMySpeedruns.Ui
{
    /// <summary>
    /// Player-facing text of the mod, English only (user rule: no other languages). Shared by the game (registered in Plugin.Awake through KydlCore.Common.Loc)
    /// and the Unity preview (English). Every key starts with "nocheatsinmyspeedruns_" so it never clashes with another mod.
    /// </summary>
    internal static class UiText
    {
        internal static readonly Dictionary<string, string> En = new Dictionary<string, string>
        {
            { "nocheatsinmyspeedruns_menu_title", "NoCheatsInMySpeedruns" },
            { "nocheatsinmyspeedruns_menu_footer", "Esc to close" },
            { "nocheatsinmyspeedruns_tab_example", "Example" },
            { "nocheatsinmyspeedruns_tab_settings", "Settings" },
            { "nocheatsinmyspeedruns_tab_example_section", "Example" },
            { "nocheatsinmyspeedruns_tab_example_note", "This is the starting tab of the mod in the KY hub (F6). Replace its content in ExampleTabView." },
            { "nocheatsinmyspeedruns_tab_example_slider", "Example value" },
        };


        /// English text (the Unity preview; the game reads the same table through KydlCore.Common.Loc).
        internal static string English(string key)
        {
            string s;
            return En.TryGetValue(key, out s) ? s : key;
        }
    }
}
