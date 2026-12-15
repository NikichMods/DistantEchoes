// SPDX-License-Identifier: MPL-2.0
using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;

namespace DistantEchoes
{
    // Configuration Manager resolves this optional tag by simple type and field names.
    internal sealed class ConfigurationManagerAttributes
    {
        public string Category, DispName;
        public int Order;
        public bool? Browsable, ShowRangeAsPercent;
        public bool HideSettingName, HideDefaultButton;
        public Action<ConfigEntryBase> CustomDrawer;
    }

    internal sealed class Profile
    {
        internal readonly ConfigEntry<int> Frequency, Duration, Sound, Shake, Image, Vibration;
        private readonly List<ConfigurationManagerAttributes> rows = new List<ConfigurationManagerAttributes>();
        private readonly ConfigEntry<bool> expanded;

        internal Profile(ConfigFile file, Region region, Action refresh)
        {
            var defaults = Preset.For(region);
            int order = defaults.Order;
            if (refresh != null)
            {
                var button = new ConfigurationManagerAttributes
                {
                    Category = "Regions", Order = order, HideSettingName = true,
                    HideDefaultButton = true, CustomDrawer = DrawHeader
                };
                expanded = file.Bind("Layout", defaults.Name, region == Region.World,
                    new ConfigDescription("Show settings for " + defaults.Name, null, button));
                expanded.SettingChanged += (_, __) =>
                {
                    foreach (var row in rows) row.Browsable = expanded.Value;
                    refresh();
                };
            }

            ConfigEntry<int> Percent(string key, int value, string help, int min = 0)
            {
                var row = new ConfigurationManagerAttributes
                {
                    Category = expanded == null ? defaults.Name : "Regions",
                    DispName = key + " (%)", ShowRangeAsPercent = false,
                    Order = --order, Browsable = expanded?.Value ?? true
                };
                rows.Add(row);
                return file.Bind(defaults.Name, key, value, new ConfigDescription(
                    defaults.Name + " — " + help, new AcceptableValueRange<int>(min, 100), row));
            }

            Frequency = Percent("Frequency", defaults.Frequency, "Rate at the next wait or room entry.", 1);
            Duration = Percent("Duration", defaults.Duration, "Fade by this point in the next cry. 100 keeps the original tail.", 1);
            Sound = Percent("Sound", defaults.Sound, "Combined cry and rumble volume.");
            Shake = Percent("Shake", defaults.Shake, "Camera movement.");
            Image = Percent("Image", defaults.Image, "Transient contrast and desaturation where present.");
            Vibration = Percent("Vibration", defaults.Vibration, "Controller strength for scheduled cries.");
        }

        private static void DrawHeader(ConfigEntryBase entry)
        {
            var open = (ConfigEntry<bool>)entry;
            if (GUILayout.Button((open.Value ? "[-]  " : "[+]  ") + entry.Definition.Key))
                open.Value = !open.Value;
        }
    }
}
