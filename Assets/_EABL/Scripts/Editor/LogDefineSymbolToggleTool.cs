using UnityEditor;

namespace _EABL.Scripts.Editor
{
    public static class LogDefineSymbolToggleTool
    {
        private const string DEFINE_SYMBOL = "LOGS_ENABLE";
        private const string MENU_ITEM_PATH = "Tools/EABL/Enable Logs";

        [MenuItem(MENU_ITEM_PATH)]
        public static void ToggleLogs()
        {
            var symbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
            if (symbols.Contains(DEFINE_SYMBOL))
            {
                symbols = symbols.Replace(DEFINE_SYMBOL, "").Trim(';');
                SetScriptingDefineSymbols(symbols);
            }
            else
            {
                symbols = string.IsNullOrEmpty(symbols) ? DEFINE_SYMBOL : $"{symbols};{DEFINE_SYMBOL}";
                SetScriptingDefineSymbols(symbols);
            }
        }

        [MenuItem(MENU_ITEM_PATH, true)]
        public static bool ToggleLogsValidate()
        {
            var symbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
            UnityEditor.Menu.SetChecked(MENU_ITEM_PATH, symbols.Contains(DEFINE_SYMBOL));
            return true;
        }

        private static void SetScriptingDefineSymbols(string symbols)
        {
            PlayerSettings.SetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup, symbols);
        }
    }
}
