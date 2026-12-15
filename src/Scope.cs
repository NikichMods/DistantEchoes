// SPDX-License-Identifier: MPL-2.0
namespace DistantEchoes
{
    internal sealed class Scope
    {
        internal const string Host = "0f04ab70-e438-45ea-a360-a5dc129ea0d7";
        internal bool Enabled;
        private object pending, active;

        internal static bool Matches(bool local, string signal, string start, string stop) =>
            !local && signal == "BLACK THREAD WORLD SHAKING" &&
            start == "ABYSS ROAR START" && stop == "ABYSS ROAR STOP";

        internal void Schedule(object owner) => pending = owner;

        internal void Begin(object owner, bool target)
        {
            if (Enabled && target && ReferenceEquals(pending, owner))
                active = owner;
            else if (ReferenceEquals(active, owner))
                active = null;
            pending = null;
        }

        internal bool Applies(object owner) => Enabled && owner != null && ReferenceEquals(active, owner);
        internal float Gap(object owner, bool initial, bool target, float seconds, int rate) =>
            Enabled && target && (initial || Applies(owner)) && rate >= 1 && rate < 100
                ? seconds * (100f / rate) : seconds;
        internal float Gain(object owner, float value, int percent) =>
            Applies(owner) && percent >= 0 && percent < 100 ? value * (percent / 100f) : value;
    }
}
