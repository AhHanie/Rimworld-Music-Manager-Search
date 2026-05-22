using HarmonyLib;
using System;
using System.Reflection;
using UnityEngine;
using Verse;

namespace Music_Manager_Search.Patches
{
    internal static class MusicManagerSearchState
    {
        private const string SearchControlName = "MusicManagerSearch.SearchField";
        private const float SearchWidth = 280f;
        private const float SearchHeight = 30f;
        private const float ClearButtonWidth = 24f;
        private const float SettingsButtonWidth = 24f;
        private const float Gap = 6f;

        private static FieldInfo nameColumnField;
        private static MethodInfo filterQuerySetter;
        private static string query = string.Empty;

        public static void Draw(Rect canvas)
        {
            GameFont previousFont = Text.Font;
            TextAnchor previousAnchor = Text.Anchor;
            Color previousColor = GUI.color;

            try
            {
                Text.Font = GameFont.Small;
                Text.Anchor = TextAnchor.MiddleLeft;

                float searchY = canvas.yMin + ((canvas.height - SearchHeight) / 2f);
                Rect clearButtonRect = canvas.RightPartPixels(SettingsButtonWidth + Gap + ClearButtonWidth)
                    .LeftPartPixels(ClearButtonWidth)
                    .TopPartPixels(SearchHeight);
                clearButtonRect.y = searchY;
                Rect searchRect = new Rect(
                    clearButtonRect.xMin - Gap - SearchWidth,
                    searchY,
                    SearchWidth,
                    SearchHeight);

                GUI.SetNextControlName(SearchControlName);
                string newQuery = Widgets.TextField(searchRect, query);
                if (newQuery != query)
                {
                    SetQuery(newQuery);
                }

                DrawPlaceholder(searchRect);
                DrawClearButton(clearButtonRect);
            }
            finally
            {
                Text.Font = previousFont;
                Text.Anchor = previousAnchor;
                GUI.color = previousColor;
            }
        }

        private static void DrawPlaceholder(Rect searchRect)
        {
            if (!query.NullOrEmpty() || GUI.GetNameOfFocusedControl() == SearchControlName)
            {
                return;
            }

            Color previousColor = GUI.color;
            GUI.color = Color.gray;
            Widgets.Label(searchRect.ContractedBy(4f), "MusicManagerSearch.Placeholder".Translate());
            GUI.color = previousColor;
        }

        private static void DrawClearButton(Rect clearButtonRect)
        {
            if (query.NullOrEmpty())
            {
                return;
            }

            TextAnchor previousAnchor = Text.Anchor;
            Text.Anchor = TextAnchor.MiddleCenter;
            if (Widgets.ButtonText(clearButtonRect, "X"))
            {
                SetQuery(string.Empty);
                GUI.FocusControl(null);
            }
            Text.Anchor = previousAnchor;
            TooltipHandler.TipRegion(clearButtonRect, "MusicManagerSearch.Clear".Translate());
        }

        private static void SetQuery(string value)
        {
            query = value ?? string.Empty;
            ApplyFilterQuery(query.Trim());
        }

        private static void ApplyFilterQuery(string value)
        {
            object nameColumn = GetNameColumn();
            if (nameColumn == null)
            {
                return;
            }

            if (filterQuerySetter == null)
            {
                filterQuerySetter = AccessTools.PropertySetter(nameColumn.GetType(), "FilterQuery");
            }

            if (filterQuerySetter == null)
            {
                return;
            }

            filterQuerySetter.Invoke(nameColumn, new object[] { value });
        }

        private static object GetNameColumn()
        {
            if (nameColumnField == null)
            {
                Type windowType = AccessTools.TypeByName("MusicManager.Window_MusicManager");
                if (windowType == null)
                {
                    return null;
                }

                nameColumnField = AccessTools.Field(windowType, "NameColumn");
                if (nameColumnField == null)
                {
                    return null;
                }
            }

            return nameColumnField.GetValue(null);
        }
    }
}
