// SPDX-License-Identifier: MPL-2.0
using BepInEx.Configuration;

namespace DistantEchoes
{
    // Use the raw number, since normalizing a 1–100 range displays 20 as 19%.
    internal sealed class ConfigurationManagerAttributes
    {
        public string DispName;
        public int Order;
        public bool? ShowRangeAsPercent = false;
    }

    internal sealed class SeaSettings
    {
        internal readonly ConfigEntry<int> Frequency, Duration, Sound, Shake, Image, Vibration;

        internal SeaSettings(ConfigFile file)
        {
            int order = 6;
            ConfigEntry<int> Percent(string key, int value, string help, int min = 0)
            {
                var row = new ConfigurationManagerAttributes { DispName = key + " (%)", Order = order-- };
                return file.Bind("Sea of Sorrow", key, value, new ConfigDescription(
                    help, new AcceptableValueRange<int>(min, 100), row));
            }

            Frequency = Percent("Frequency", 20, "Rate at the next wait or room entry. 100 keeps native gaps.", 1);
            Duration = Percent("Duration", 70, "Fade by this point in the next cry. 100 keeps the original tail.", 1);
            Sound = Percent("Sound", 30, "Combined cry and rumble volume relative to this area.");
            Shake = Percent("Shake", 25, "Camera movement.");
            Image = Percent("Image", 50, "Transient contrast and desaturation where present.");
            Vibration = Percent("Vibration", 35, "Controller strength for scheduled cries.");
        }
    }
}
