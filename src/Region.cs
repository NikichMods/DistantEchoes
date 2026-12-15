// SPDX-License-Identifier: MPL-2.0
namespace DistantEchoes
{
    internal enum Region { Unknown, Abyss, World, Sea }

    internal static class Preset
    {
        // GlobalEnums.MapZone on the inspected build. Respect the scene's own zone.
        internal static Region FromZone(int zone)
        {
            switch (zone)
            {
                case 37: return Region.Abyss;
                case 14:
                case 42:
                case 43:
                case 44: return Region.Sea;
                default: return zone >= 1 && zone <= 44 ? Region.World : Region.Unknown;
            }
        }

        internal static (string Name, int Order, int Frequency, int Duration, int Sound,
            int Shake, int Image, int Vibration) For(Region region)
        {
            switch (region)
            {
                case Region.Abyss: return ("Abyss", 300, 100, 100, 100, 100, 100, 100);
                case Region.World: return ("Main world", 200, 60, 85, 65, 60, 75, 65);
                case Region.Sea: return ("Sea of Sorrow", 100, 20, 70, 30, 25, 50, 35);
                default: throw new System.ArgumentOutOfRangeException(nameof(region));
            }
        }
    }
}
