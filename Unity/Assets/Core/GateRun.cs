using System;
using System.Collections.Generic;

namespace Westward
{
    // Coordinates are pixels on the original 640 x 360 backdrops, measured from the top left.
    public enum Phase { Title, Meet, Escort, Winch, Defend, Escape, Won, Lost }

    public struct Controls
    {
        public float X, Y, AimX, AimY;
        public bool Point, Fire, Use, Roll, Pause, Interrupt;
    }

    public sealed class Raider
    {
        public float X, Y, Windup, Cooldown, Hit, TargetY;
        public int Hp, Facing;
        public bool Gun;
    }

    public sealed class GateRun
    {
        public const int Magazine = 5, Duration = 45;
        public const float Child = 154, StreetExit = 587, Crank = 323, Cache = 444, Door = 516;
        public readonly List<Raider> Enemies = new List<Raider>();
        public Phase Stage { get; private set; }
        public bool Paused { get; private set; }
        public int Life = 100, Ammo = Magazine, Kills, Facing = 1;
        public float X = 253, Y = 306, Time, Remaining, Reload, Roll, Rest, Flash, Hurt, Impact;
        public float ShotX, ShotY, StrikeX, Blast;
        public const float Warning = 1.4f, Radius = 62;
        public float StrikeIn { get; private set; }
        public bool Warn => Stage == Phase.Defend && StrikeIn <= Warning;
        public bool Moving, Supplied;
        public Action<string> Sound;
        float nextWave, shotDelay, rollDirection;
        int wave;

        public bool Menu => Stage == Phase.Title || Stage == Phase.Won || Stage == Phase.Lost;
        public bool Street => Stage == Phase.Meet || Stage == Phase.Escort;
        public bool Near(float x) => Math.Abs(X - x) <= 42;
        public float Goal => Stage == Phase.Meet ? Child : Stage == Phase.Escort ? StreetExit :
                             Stage == Phase.Winch ? Crank : Stage == Phase.Escape ? Door : -1;
        public bool CanUse => Goal > 0 && Near(Goal) && (Stage != Phase.Escort || Enemies.Count == 0);
        public bool CanSupply => Stage == Phase.Defend && !Supplied && Near(Cache);

        public void Read(float[] controls, bool interrupted, float delta)
        {
            Step(new Controls {
                X = controls[0], Y = controls[1], AimX = controls[2], AimY = controls[3],
                Point = controls[4] > 0, Fire = controls[5] > 0, Use = controls[6] > 0,
                Roll = controls[7] > 0, Pause = controls[8] > 0,
                Interrupt = interrupted || controls[9] > 0
            }, delta);
        }

        public void Hud(Action<int, int, int, int, int, int, int> show)
        {
            int flags = (Paused ? 1 : 0) | (CanUse ? 2 : 0) | (CanSupply ? 4 : 0)
                | (Reload > 0 ? 8 : 0) | (Rest > 0 ? 16 : 0) | (Supplied ? 32 : 0) | (Warn ? 64 : 0);
            show((int)Stage, flags, Life, Ammo, (int)Math.Ceiling(Remaining),
                Kills, Enemies.Count);
        }

        void Start()
        {
            Stage = Phase.Meet;
            X = 55;
            Y = 306;
            Life = 100;
            Ammo = Magazine;
            Facing = 1;
            Time = Remaining = Reload = Roll = Rest = Flash = Hurt = Impact = shotDelay = 0;
            wave = Kills = 0;
            Moving = Supplied = false;
            Enemies.Clear();
        }

        void Interact()
        {
            if (CanSupply)
            {
                Supplied = true;
                Life = Math.Min(100, Life + 35);
                Reload = 0;
                Ammo = Magazine;
                Sound?.Invoke("reload_solved");
            }
            else if (CanUse)
            {
                switch (Stage)
                {
                    case Phase.Meet:
                        Stage = Phase.Escort;
                        Spawn(510, 300, true);
                        Spawn(376, 312, false);
                        break;
                    case Phase.Escort:
                        Stage = Phase.Winch;
                        X = 77;
                        Flash = Impact = Roll = 0;
                        break;
                    case Phase.Winch:
                        Stage = Phase.Defend;
                        Remaining = Duration;
                        nextWave = Blast = 0;
                        StrikeIn = 6;
                        Facing = -1;
                        Sound?.Invoke("gate_winch_start");
                        break;
                    case Phase.Escape:
                        Stage = Phase.Won;
                        Sound?.Invoke("segment_clear");
                        break;
                }
            }
            else if (Ammo < Magazine && Reload <= 0) Reload = 1.15f;
        }

        void Spawn(float x, float y, bool gun)
        {
            Enemies.Add(new Raider { X = x, Y = y, Gun = gun, Hp = gun ? 2 : 3,
                Facing = x > X ? -1 : 1, Cooldown = .5f });
        }

        public void Step(Controls input, float dt)
        {
            if (Menu)
            {
                if (input.Use && !input.Interrupt) Start();
                return;
            }
            if (input.Interrupt || input.Pause || (Paused && input.Use))
            {
                Paused = input.Interrupt || !Paused;
                return;
            }
            if (Paused) return;

            dt = Math.Min(dt, .05f);
            Time += dt;
            Flash -= dt;
            Hurt -= dt;
            Impact -= dt;
            Rest -= dt;
            shotDelay -= dt;
            Roll -= dt;
            if (Reload > 0 && (Reload -= dt) <= 0)
            {
                Ammo = Magazine;
                Sound?.Invoke("reload_solved");
            }
            if (input.Roll && Rest <= 0)
            {
                Roll = .26f;
                Rest = 1.35f;
                rollDirection = Math.Abs(input.X) > .1f ? Math.Sign(input.X) : Facing;
            }
            Moving = Math.Abs(input.X) + Math.Abs(input.Y) > .05f;
            if (Math.Abs(input.X) > .1f && Flash <= 0) Facing = Math.Sign(input.X);
            X = Math.Clamp(X + dt * (Roll > 0 ? rollDirection * 345 : input.X * 125), 25, 615);
            Y = Math.Clamp(Y + input.Y * dt * 58, 293, 318);

            if (input.Use) Interact();
            if (Stage != Phase.Defend && Stage != Phase.Escort) return;
            if (Stage == Phase.Defend)
            {
                Remaining -= dt;
                if (Remaining <= 0)
                {
                    Stage = Phase.Escape;
                    Remaining = 0;
                    Enemies.Clear();
                    Sound?.Invoke("gate_slam");
                    return;
                }
                Blast -= dt;
                if (StrikeIn > Warning && StrikeIn - dt <= Warning)
                {
                    StrikeX = X;
                    Sound?.Invoke("enemy_warn");
                }
                if ((StrikeIn -= dt) <= 0)
                {
                    StrikeIn = 6.5f;
                    Blast = .36f;
                    Sound?.Invoke("prop_break");
                    if (Math.Abs(X - StrikeX) < Radius) Damage(24);
                }
                if ((nextWave -= dt) <= 0)
                {
                    wave++;
                    Spawn(0, 294 + (wave * 7 % 24), wave % 3 == 2);
                    if (wave % 4 == 0) Spawn(640, 315, false);
                    nextWave = Remaining > 20 ? 2.85f : 2.05f;
                }
            }
            if (input.Fire && shotDelay <= 0 && Reload <= 0 && Roll <= 0 && Ammo > 0)
                Fire(input);
            foreach (var enemy in Enemies)
                Advance(enemy, dt);
            if (Life <= 0)
            {
                Stage = Phase.Lost;
                Sound?.Invoke("campaign_failed");
            }
        }

        void Fire(Controls input)
        {
            Raider target = null;
            float best = float.MaxValue;
            foreach (var enemy in Enemies)
            {
                float dx = enemy.X - X;
                if (!input.Point && Math.Abs(input.AimX) > .2f && dx * input.AimX < 0) continue;
                float cost = Math.Abs(dx);
                if (input.Point)
                {
                    float horizontal = Math.Abs(enemy.X - input.AimX);
                    float vertical = Math.Abs(enemy.Y - 30 - input.AimY);
                    if (horizontal > 43 || vertical > 54) continue;
                    cost = horizontal + vertical;
                }
                if (cost < best) { best = cost; target = enemy; }
            }
            float direction = target != null ? target.X - X : input.Point ? input.AimX - X : input.AimX;
            if (direction != 0) Facing = Math.Sign(direction);
            ShotX = target?.X ?? (input.Point ? input.AimX : X + Facing * 470);
            ShotY = target != null ? target.Y - 32 : input.Point ? input.AimY : Y - 45;
            Flash = .15f;
            shotDelay = .32f;
            if (--Ammo == 0) Reload = 1.65f;
            Sound?.Invoke("shot");
            if (target == null) return;
            Impact = .14f;
            target.Hit = .12f;
            if (--target.Hp == 0)
            {
                Enemies.Remove(target);
                Kills++;
            }
        }

        void Damage(int amount)
        {
            if (Roll > 0 || Hurt > 0) return;
            Life = Math.Max(0, Life - amount);
            Hurt = .55f;
            Sound?.Invoke("actor_hit");
        }

        void Advance(Raider enemy, float dt)
        {
            enemy.Hit -= dt;
            enemy.Cooldown -= dt;
            float distance = Math.Abs(X - enemy.X);
            if (enemy.Windup > 0)
            {
                enemy.Windup -= dt;
                if (enemy.Windup > 0) return;
                enemy.Cooldown = enemy.Gun ? 2 : 1;
                bool connects = enemy.Gun
                    ? Math.Abs(Y - enemy.TargetY) < 10 && (X - enemy.X) * enemy.Facing >= 0
                    : distance < 54;
                if (connects) Damage(enemy.Gun ? 15 : 21);
                return;
            }

            enemy.Facing = X < enemy.X ? -1 : 1;
            if (distance > (enemy.Gun ? 260 : 37))
                enemy.X += enemy.Facing * (enemy.Gun ? 48 : 67) * dt;
            else if (enemy.Cooldown <= 0)
            {
                enemy.Windup = enemy.Gun ? 1.1f : .65f;
                enemy.TargetY = Y;
            }
        }
    }
}
