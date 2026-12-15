// SPDX-License-Identifier: MPL-2.0
namespace DistantEchoes
{
    internal sealed class Scope
    {
        internal const string Host = "0f04ab70-e438-45ea-a360-a5dc129ea0d7";
        internal bool Enabled;
        private object pending, active;
        private object activeShake;
        private float end, envelope = 1f;

        internal static bool Matches(bool local, string signal, string start, string stop) =>
            !local && signal == "BLACK THREAD WORLD SHAKING" &&
            start == "ABYSS ROAR START" && stop == "ABYSS ROAR STOP";

        internal void Schedule(object owner) => pending = owner;

        internal Region Current { get; private set; }
        internal bool Scheduled(object owner) => Enabled && ReferenceEquals(pending, owner);

        internal void Begin(object owner, Region region)
        {
            bool scheduled = Scheduled(owner) && region != Region.Unknown;
            pending = null;
            if (!scheduled && !ReferenceEquals(active, owner)) return;
            active = scheduled ? owner : null;
            Current = scheduled ? region : Region.Unknown;
            activeShake = null;
            envelope = 1f;
        }

        internal bool Applies(object owner) => Enabled && owner != null && ReferenceEquals(active, owner);
        private bool Tracks(object instance) =>
            Enabled && instance != null && ReferenceEquals(activeShake, instance);

        internal void Bind(object owner, object instance, float length, int duration)
        {
            if (!Applies(owner)) return;
            activeShake = instance;
            // Zero means no extra fade. Preserve the native tail at 100%.
            end = duration >= 1 && duration < 100 && length > 0 && !float.IsInfinity(length)
                ? length * duration / 100f : 0f;
        }

        private float Envelope(float elapsed)
        {
            if (end <= 0 || elapsed <= end * .65f || float.IsNaN(elapsed)) return 1f;
            if (elapsed >= end) return 0f;
            float t = (end - elapsed) / (end * .35f);
            return t * t * (3f - 2f * t);
        }

        internal bool Advance(object instance, float elapsed)
        {
            if (!Tracks(instance)) return false;
            bool wasVisible = envelope > 0;
            envelope = Envelope(elapsed);
            return wasVisible && envelope == 0;
        }

        internal float Vibration(object instance, float elapsed, float value, int percent) =>
            Tracks(instance) ? value * (percent / 100f) * Envelope(elapsed) : value;

        internal bool CanAdjustGap(object owner, bool initial, bool target) =>
            Enabled && target && (initial || Applies(owner));

        internal float Gap(object owner, bool initial, bool target, float seconds, int rate, bool quick = false)
        {
            if (!CanAdjustGap(owner, initial, target)) return seconds;
            if (quick) return 5f;
            return rate >= 1 && rate < 100 ? seconds * (100f / rate) : seconds;
        }
        internal float Gain(object owner, float value, int percent) =>
            Applies(owner) && percent >= 0 && percent <= 100 ? value * (percent / 100f) * envelope : value;
    }
}
