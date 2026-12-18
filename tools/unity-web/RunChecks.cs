using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Westward;
using System.Text.Json;

class RunChecks
{
    static GateRun run;
    static HashSet<string> art;
    static string root;

    static void Check(bool state, string error)
    {
        if (!state) throw new Exception(error);
    }

    static void Tick(Controls input = default, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            run.Step(input, 1f / 60);
            Battlefield.Paint(run, (name,x,y,w,h,flip,color,angle) =>
                Check(name == "-" || art.Contains(name), "Missing sprite " + name));
        }
    }

    static void Walk(float target)
    {
        for (int i = 0; i < 350 && Math.Abs(target - run.X) > 2; i++)
            Tick(new Controls { X = Math.Sign(target - run.X) });
        Check(run.Near(target), "Walk failed");
    }

    static void Use() => Tick(new Controls { Use = true });

    static void EnterBattle()
    {
        Use();
        Check(run.Stage == Phase.Meet && run.Life == 100 && run.Kills == 0 && !run.Supplied, "Reset");
        Use();
        Check(run.Stage == Phase.Meet, "Remote interaction");
        Walk(GateRun.Child);
        Use();
        Check(run.Stage == Phase.Escort && run.Enemies.Count == 2, "Escort");
        Tick(new Controls { Fire = true, Point = true, AimX = 510, AimY = 270 });
        Check(run.Enemies[0].Hp == 1 && run.Enemies[1].Hp == 3, "Mouse target");
        Tick(new Controls { Fire = true }, 85);
        Check(run.Kills == 2 && run.Reload > 0 && run.Ammo == 0, "Empty magazine");
        Walk(GateRun.StreetExit);
        Use();
        Check(run.Stage == Phase.Winch && run.Ammo == GateRun.Magazine, "Street exit / reload");
        Walk(GateRun.Crank);
        Use();
        Check(run.Stage == Phase.Defend && run.Enemies.Count == 1, "Winch");
    }

    static void Main(string[] args)
    {
        root = args[0];
        var names = File.ReadAllLines(Path.Combine(root,"frames.txt")).Select(x => x.Split(' ')[1]).ToList();
        art = new HashSet<string>(names);
        Check(art.Count == names.Count, "Duplicate sprite names");
        run = new GateRun { Sound = s => Check(File.Exists(Path.Combine(root,"Combat",s+".ogg")), s) };
        // Browser test driver only. One line exchanges one input sample for a HUD update.
        if (args.Length > 1)
        {
            string line;
            while ((line = Console.ReadLine()) != null)
            {
                var values = JsonSerializer.Deserialize<float[]>(line);
                run.Read(values, false, 1f / 60);
                run.Hud((phase,flags,hp,ammo,seconds,kills,enemies) =>
                    Console.WriteLine(JsonSerializer.Serialize(new[]{phase,flags,hp,ammo,seconds,kills,enemies})));
            }
            return;
        }
        EnterBattle();
        var remaining = run.Remaining;
        Tick(new Controls { Interrupt = true });
        Tick(new Controls { Fire = true, X = 1 }, 120);
        Check(run.Paused && run.Remaining == remaining && run.Ammo == 5 && run.Near(GateRun.Crank), "Pause");
        Use();
        Tick(default, 2700);
        Check(run.Stage == Phase.Lost && run.Life == 0, "Idle must lose");
        EnterBattle();
        Tick(new Controls { Fire = true }, 2700);
        Check(run.Stage == Phase.Lost, "Standing still and shooting must lose");
        EnterBattle();
        Tick(new Controls { Fire = true, AimX = 1 });
        Check(run.Enemies[0].Hp == 3, "Wrong direction must miss");
        Use();
        Check(run.Reload > 0, "Manual reload");
        Tick(default, 70);
        Tick(new Controls { Roll = true, X = 1 });
        Check(run.Roll > 0 && run.Rest > run.Roll, "Roll");
        Walk(GateRun.Cache);
        run.Life = 49;
        Use();
        Use();
        Check(run.Supplied && run.Life == 84, "Single-use cache");
        for (int i = 0; i < 2700 && run.Stage == Phase.Defend; i++)
        {
            bool danger = run.Enemies.Any(e => e.Windup > 0 && e.Windup < .15f);
            int move = run.Warn ? (run.StrikeX > 320 ? -1 : 1) : 0;
            Tick(new Controls { Fire = run.Enemies.Count > 0, Roll = danger, X = move });
        }
        Check(run.Stage == Phase.Escape && run.Kills > 15 && run.Remaining == 0 && run.Enemies.Count == 0,
            "Survival failed: " + run.Stage + " after " + run.Kills);
        Walk(GateRun.Door);
        Use();
        Check(run.Stage == Phase.Won, "No victory");
        Console.WriteLine($"PASS: {run.Kills} kills, {run.Life} life, {art.Count} atlas entries, win/loss/retry");
        Use();
        Check(run.Stage == Phase.Meet && run.Kills == 0 && run.Ammo == 5, "Replay");
    }
}
