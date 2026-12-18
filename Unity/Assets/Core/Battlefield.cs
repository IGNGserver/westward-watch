using System;

namespace Westward
{
    // Positions refer to the centre of each sprite, before rotation.
    public delegate void Draw(string sprite, float x, float y, float width, float height,
        bool flip = false, uint rgba = 0xffffffff, float degrees = 0);

    public static class Battlefield
    {
        const uint Gold = 0xffd079ff, Red = 0xff613dff, Dark = 0x170f13ee;

        static void Marker(Draw draw, float x, float y, uint color)
        {
            draw("-", x, y, 9, 3, false, color, 45);
            draw("-", x + 5, y, 9, 3, false, color, -45);
        }

        public static void Paint(GateRun run, Draw draw)
        {
            draw(run.Street ? "street" : "gate", 320, 180, 640, 360);
            int frame = (int)(run.Time * 9);
            if (!run.Street)
            {
                draw("winch", GateRun.Crank, 283, 49, 41);
                if (run.Stage == Phase.Winch || run.Stage == Phase.Defend)
                    draw("cover_wood", GateRun.Door, 277, 100, 40);
                if (run.Stage == Phase.Defend && !run.Supplied)
                {
                    draw("pickup_ammo", GateRun.Cache, 300, 32, 30);
                    Marker(draw, GateRun.Cache - 2, 275, Gold);
                }
            }
            if (run.Stage == Phase.Meet)
                draw("child_idle", GateRun.Child, 282, 18, 48);
            else if (run.Stage == Phase.Escort || run.Stage == Phase.Won)
                draw(!run.Moving ? "child_idle" : frame % 2 == 0 ? "child_run" : "child_step",
                    run.X - run.Facing * 26, run.Y - 23, run.Moving ? 34 : 18, 46, run.Facing < 0);
            else
                draw("child_idle", GateRun.Door + 17, 270, 18, 48, true);

            if (run.Goal > 0 && (run.Stage != Phase.Escort || run.Enemies.Count == 0))
                Marker(draw, run.Goal - 2, 210 + 4 * (float)Math.Sin(run.Time * 4), Gold);

            if (run.Warn)
            {
                float width = GateRun.Radius * 2;
                float progress = 1 - run.StrikeIn / GateRun.Warning;
                draw("-", run.StrikeX, 303, width, 34, false, 0xee351450);
                draw("-", run.StrikeX, 318, width, 3, false, Red);
                draw("-", run.StrikeX, 318, width * progress, 3, false, Gold);
                draw("flame_" + frame % 4, run.StrikeX, 20 + 268 * progress * progress, 25, 40);
            }
            if (run.Stage == Phase.Defend && run.Blast > 0)
            {
                draw("debris_0", run.StrikeX, 285, 116, 87);
                draw("flame_" + frame % 4, run.StrikeX, 268, 48, 80);
            }

            foreach (var e in run.Enemies)
            {
                bool warning = e.Windup > 0;
                string prefix = e.Gun ? "en_gun_" : "en_brk_";
                string pose = e.Hit > 0 ? "hit" : warning ? (e.Gun ? "aim" : "windup") :
                    e.Cooldown > (e.Gun ? 1.8f : .8f) ? (e.Gun ? "fire" : "cleave") :
                    "walk_" + frame % 4;
                draw("dp_shadow_contact", e.X, e.Y, 66, 14);
                draw(prefix + pose, e.X, e.Y - 32, e.Gun ? 60 : 70, 65, e.Facing < 0);
                draw("-", e.X, e.Y - 72, 26, 4, false, Dark);
                float hp = 24f * e.Hp / (e.Gun ? 2 : 3);
                draw("-", e.X - 12 + hp / 2, e.Y - 72, hp, 2, false, Red);
                if (!warning) continue;
                Marker(draw, e.X - 2, e.Y - 83, Red);
                if (e.Gun)
                    draw("-", e.X + e.Facing * 320, e.TargetY - 34, 640, 1.6f, false, 0xff522dbb);
                else
                    draw("-", e.X, e.Y, 106, 3, false, 0xff522dbb);
            }

            float x = run.X, y = run.Y;
            bool left = run.Facing < 0;
            draw("dp_shadow_contact", x, y, 60, 13);
            if (run.Roll > 0)
                draw("soldier_roll", x, y - 19, 42, 37, left);
            else if (run.Flash > 0)
            {
                draw("soldier_fire", x + run.Facing * 13, y - 32, 69, 64, left);
                float muzzle = x + run.Facing * 47;
                float dx = run.ShotX - muzzle, dy = run.ShotY - (y - 51);
                draw("-", muzzle + dx / 2, y - 51 + dy / 2, (float)Math.Sqrt(dx * dx + dy * dy),
                    1, false, 0xffda9699, (float)(Math.Atan2(dy, dx) * 180 / Math.PI));
                draw("muzzle_0", muzzle + run.Facing * 14, y - 51, 35, 25, left);
                if (run.Impact > 0) draw("hit_spark_0", run.ShotX, run.ShotY, 24, 25);
            }
            else if (run.Hurt > .32f)
                draw("soldier_hit", x, y - 32, 40, 63, left);
            else if (run.Moving)
                draw(frame % 2 == 0 ? "soldier_run" : "soldier_step", x, y - 31, 50, 61, left);
            else
                draw("soldier_idle", x, y - 33, 24, 66, left);
            if (!run.Menu)
                draw("-", x, y + 1, 24, 2, false, Gold);
        }
    }
}
