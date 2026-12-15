// SPDX-License-Identifier: MPL-2.0
using System;
using DistantEchoes;

static void Check(bool ok, string description)
{
    if (!ok) throw new Exception(description);
}

var a = new object();
var b = new object();
const int sea = 44;
var s = new Scope();
const string register = "BLACK THREAD WORLD SHAKING";
const string start = "ABYSS ROAR START", stop = "ABYSS ROAR STOP";
Check(Scope.Matches(false, register, start, stop), "target");
Check(!Scope.Matches(true, register, start, stop) && !Scope.Matches(false, "", start, stop)
    && !Scope.Matches(false, register, "", stop) && !Scope.Matches(false, register, start, ""), "exclusions");
Check(s.Gap(a, true, sea, 45, 20) == 45, "inert during setup");
Check(s.Gap(a, true, sea, 45, 20, true) == 45, "test inert during setup");
s.Enabled = true;
var tracker = new object();
for (int zone = -1; zone <= 45; zone++)
{
    bool eligible = zone == 14 || (zone >= 42 && zone <= 44);
    foreach (bool quick in new[] { false, true })
    {
        float expected = eligible ? (quick ? 5 : 225) : 45;
        Check(s.Gap(a, true, zone, 45, 20, quick) == expected, "initial zone " + zone);
        s.Schedule(a);
        s.Begin(a, zone);
        s.Bind(a, tracker, 10, 70);
        s.Advance(tracker, 8);
        Check(s.Applies(a) == eligible, "scheduled zone " + zone);
        Check(s.Gain(a, 1, 25) == (eligible ? 0 : 1), "tail zone " + zone);
        Check(s.Vibration(tracker, 8, 1, 35) == (eligible ? 0 : 1), "controller zone " + zone);
        Check(s.Gap(a, false, zone, 45, 20, quick) == expected, "repeat zone " + zone);
    }
}
s.Schedule(a);
s.Begin(a, sea);
s.Bind(a, tracker, 10, 70);
Check(s.Gap(a, false, 37, 45, 20, true) == 45, "no new quick gap outside sea");
s.Schedule(a);
s.Begin(a, 37);
Check(!s.Applies(a) && s.Vibration(tracker, 8, 1, 0) == 1, "Abyss clears sea binding");
s.Schedule(a);
s.Begin(a, 14);
Check(s.Applies(a), "sea after base game");
s.Begin(a, 14);
Check(!s.Applies(a), "forced clears sea binding");
foreach (int rate in new[] { 1, 20, 100 })
{
    Check(s.Gap(a, true, sea, 280, rate, true) == 5, "quick first or resumed wait");
    Check(s.Gap(a, true, 0, 280, rate, true) == 280, "unrelated group");
    Check(s.Gap(a, false, sea, 45, rate, true) == 45, "unscheduled call");
}
Check(s.Gap(a, true, sea, 45, 20) == 225 && s.Gap(a, true, sea, 280, 20) == 1400, "native gap");
Check(s.Gap(a, false, sea, 45, 20) == 45 && s.Gap(a, true, 0, 45, 20) == 45, "unrelated");
s.Schedule(a);
s.Begin(a, sea);
Check(s.Gap(a, false, sea, 45, 20) == 225 && s.Gap(a, false, sea, 45, 100) == 45, "repeat");
Check(s.Gap(a, false, sea, 45, 20, true) == 5, "quick repeat");
Check(s.Gap(b, false, sea, 45, 20, true) == 45, "other manager");
Check(s.Gap(a, false, sea, 45, 20, false) == 225, "restore saved rate");
Check(Math.Abs(s.Gain(a, .2f, 30) - .06f) < .00001f && s.Gain(a, .4f, 25) == .1f &&
      s.Gain(a, .8f, 50) == .4f && s.Gain(a, 1, 0) == 0 && s.Gain(a, 1, 100) == 1, "gains");
s.Begin(b, 0);
Check(s.Applies(a) && !s.Applies(b), "separate manager");
s.Begin(a, sea);
Check(!s.Applies(a) && s.Gain(a, 1, 30) == 1, "forced after scheduled");
Check(s.Gap(a, false, sea, 280, 100, true) == 280, "forced wait stays native");
s.Schedule(a);
s.Begin(a, 0);
Check(!s.Applies(a), "non-target group");
s.Schedule(a);
s.Begin(a, sea);
s.Enabled = false;
Check(!s.Applies(a) && s.Gap(a, true, sea, 45, 20) == 45, "failure containment");

var effect = new object();
var other = new object();
s.Enabled = true;
foreach (float length in new[] { 9.4f, 11.76f, 12.2f, 15.52f })
{
    s.Schedule(a);
    s.Begin(a, sea);
    s.Bind(a, effect, length, 60);
    s.Bind(b, other, length, 10);
    s.Advance(other, length);
    Check(s.Gain(a, 1, 100) == 1 && s.Vibration(other, length, .35f, 0) == .35f, "other shake");
    Check(s.Vibration(effect, 0, .35f, 0) == 0, "mute");
    float previous = 1;
    for (int i = 0; i <= 100; ++i)
    {
        float elapsed = length * i / 100f;
        // Tracker requests motor strength before it evaluates the camera.
        float motor = s.Vibration(effect, elapsed, .35f, 15);
        Check(s.Advance(effect, elapsed) == (i == 60), "single fade completion");
        float gain = s.Gain(a, 1, 100);
        Check(gain >= 0 && gain <= previous, "monotone envelope");
        Check(Math.Abs(motor - .35f * .15f * gain) < .00001f, "synchronized motor");
        if (i <= 38) Check(gain == 1, "preserve onset");
        if (i == 50) Check(gain > 0 && gain < 1, "fade");
        if (i >= 60) Check(gain == 0 && s.Gain(a, 1, 30) == 0, "silent tail");
        previous = gain;
    }
    Check(s.Gap(a, false, sea, 45, 20) == 225, "timing independent");
    s.Begin(a, sea);
    s.Bind(a, effect, length, 60);
    Check(s.Vibration(effect, length, 1, 0) == 1 && s.Gain(a, 1, 30) == 1, "forced reuse");
}
s.Schedule(a);
s.Begin(a, sea);
s.Bind(a, effect, 10, 100);
s.Advance(effect, 9);
Check(s.Gain(a, 1, 30) == .3f && s.Vibration(effect, 9, .35f, 100) == .35f, "original tail");
s.Enabled = false;
Check(s.Vibration(effect, 9, .35f, 0) == .35f, "disabled motor hook");
Console.WriteLine("DLC boundary, scope, timing, envelope and controller checks passed.");
