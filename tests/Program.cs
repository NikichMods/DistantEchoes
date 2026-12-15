// SPDX-License-Identifier: MPL-2.0
using System;
using DistantEchoes;

static void Check(bool ok, string description)
{
    if (!ok) throw new Exception(description);
}

var a = new object();
var b = new object();
var s = new Scope();
const string register = "BLACK THREAD WORLD SHAKING";
const string start = "ABYSS ROAR START", stop = "ABYSS ROAR STOP";
Check(Scope.Matches(false, register, start, stop), "target");
Check(!Scope.Matches(true, register, start, stop) && !Scope.Matches(false, "", start, stop)
    && !Scope.Matches(false, register, "", stop) && !Scope.Matches(false, register, start, ""), "exclusions");
Check(s.Gap(a, true, true, 45, 20) == 45, "inert during setup");
s.Enabled = true;
Check(s.Gap(a, true, true, 45, 20) == 225 && s.Gap(a, true, true, 280, 20) == 1400, "native gap");
Check(s.Gap(a, false, true, 45, 20) == 45 && s.Gap(a, true, false, 45, 20) == 45, "unrelated");
s.Schedule(a);
s.Begin(a, true);
Check(s.Gap(a, false, true, 45, 20) == 225 && s.Gap(a, false, true, 45, 100) == 45, "repeat");
Check(Math.Abs(s.Gain(a, .2f, 30) - .06f) < .00001f && s.Gain(a, .4f, 25) == .1f &&
      s.Gain(a, .8f, 50) == .4f && s.Gain(a, 1, 0) == 0 && s.Gain(a, 1, 100) == 1, "gains");
s.Begin(b, false);
Check(s.Applies(a) && !s.Applies(b), "separate manager");
s.Begin(a, true);
Check(!s.Applies(a) && s.Gain(a, 1, 30) == 1, "forced after scheduled");
s.Schedule(a);
s.Begin(a, false);
Check(!s.Applies(a), "non-target group");
s.Schedule(a);
s.Begin(a, true);
s.Enabled = false;
Check(!s.Applies(a) && s.Gap(a, true, true, 45, 20) == 45, "failure containment");
Console.WriteLine("Scope, timing and gain checks passed.");
