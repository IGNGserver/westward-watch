using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Westward
{
    public sealed class WatchPlayer : MonoBehaviour
    {
        [DllImport("__Internal")] static extern void WatchRead([Out] float[] values);
        [DllImport("__Internal")] static extern void WatchHud(int phase, int flags, int life,
            int ammo, int seconds, int kills, int enemies);

        readonly GateRun run = new GateRun();
        readonly float[] controls = new float[10];
        readonly Dictionary<string, Sprite> art = new Dictionary<string, Sprite>();
        readonly Dictionary<string, AudioClip> sounds = new Dictionary<string, AudioClip>();
        readonly List<SpriteRenderer> layers = new List<SpriteRenderer>();
        AudioSource music;
        Draw draw;
        int layer;
        bool interrupted;

        void Awake()
        {
            Application.targetFrameRate = 60;
            var camera = gameObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 180;
            camera.transform.position = new Vector3(320, -180, -10);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            gameObject.AddComponent<AudioListener>();
            var fx = gameObject.AddComponent<AudioSource>();
            music = gameObject.AddComponent<AudioSource>();
            music.clip = Resources.Load<AudioClip>("gate_siege_45s");
            music.volume = .35f;
            foreach (var clip in Resources.LoadAll<AudioClip>("Combat")) sounds.Add(clip.name, clip);
            run.Sound = name => fx.PlayOneShot(sounds[name], .65f);
            draw = Place;

            var textures = new Dictionary<string, Texture2D>();
            foreach (string line in Resources.Load<TextAsset>("frames").text.Split('\n'))
            {
                if (line.Length == 0) continue;
                var fields = line.Split(' ');
                if (!textures.TryGetValue(fields[0], out var texture))
                    textures.Add(fields[0], texture = Resources.Load<Texture2D>(fields[0]));
                int w = int.Parse(fields[4]), h = int.Parse(fields[5]);
                var region = new Rect(int.Parse(fields[2]), texture.height - int.Parse(fields[3]) - h, w, h);
                art.Add(fields[1], MakeSprite(texture, region));
            }
            art.Add("-", MakeSprite(Texture2D.whiteTexture, new Rect(0, 0, 1, 1)));
        }

        static Sprite MakeSprite(Texture2D texture, Rect rect) =>
            Sprite.Create(texture, rect, new Vector2(.5f, .5f), 1, 0, SpriteMeshType.FullRect);

        void Place(string name, float x, float y, float w, float h, bool flip, uint color, float angle)
        {
            if (layers.Count == layer)
            {
                var renderer = new GameObject("Layer").AddComponent<SpriteRenderer>();
                renderer.sortingOrder = layer;
                layers.Add(renderer);
            }
            var item = layers[layer++];
            item.enabled = true;
            item.sprite = art[name];
            item.flipX = flip;
            item.color = new Color32((byte)(color >> 24), (byte)(color >> 16), (byte)(color >> 8), (byte)color);
            item.transform.SetPositionAndRotation(new Vector3(x, -y, 0), Quaternion.Euler(0, 0, -angle));
            item.transform.localScale = new Vector3(w / item.sprite.rect.width, h / item.sprite.rect.height, 1);
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused) interrupted = true;
        }

        void Update()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            WatchRead(controls);
            Phase before = run.Stage;
            run.Read(controls, interrupted, Time.unscaledDeltaTime);
            interrupted = false;
            AudioListener.pause = run.Paused;
            if (before != run.Stage)
            {
                if (run.Stage == Phase.Defend) music.Play();
                else music.Stop();
            }
            run.Hud(WatchHud);
#endif
            layer = 0;
            Battlefield.Paint(run, draw);
            for (int i = layer; i < layers.Count; i++) layers[i].enabled = false;
        }
    }
}
