using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tidewhirl
{
    public sealed class UnityPort : MonoBehaviour, IPort
    {
        [Serializable]
        sealed class PublicLinks
        {
            public string support = null;
            public string privacy = null;
        }

        const int NoPointer = -1, Mouse = -2;
        const string PrefPrefix = "Tidewhirl.";
        readonly Dictionary<string, Texture2D> art = new Dictionary<string, Texture2D>();
        readonly Dictionary<string, AudioClip> sounds = new Dictionary<string, AudioClip>();
        readonly Dictionary<string, int> session = new Dictionary<string, int>();

        Game game;
        AudioSource effects;
        Rect viewport;
        Vector2 start;
        int pointer = NoPointer;
        bool paused, unfocused, dirty, warned;
        double lastPaint;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var root = new GameObject("Tidewhirl");
            var camera = root.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(79, 196, 214, 255);
            camera.cullingMask = 0;
            camera.orthographic = true;
            root.AddComponent<AudioListener>();
            root.AddComponent<UnityPort>();
        }

        void Awake()
        {
            useGUILayout = false;
            Application.targetFrameRate = 60;
            Input.simulateMouseWithTouches = false;
            effects = gameObject.AddComponent<AudioSource>();
            effects.playOnAwake = false;
            effects.spatialBlend = 0;
            foreach (var texture in Resources.LoadAll<Texture2D>("Art")) art.Add(texture.name, texture);
            foreach (var clip in Resources.LoadAll<AudioClip>("Audio")) sounds.Add(clip.name, clip);

            var config = Resources.Load<TextAsset>("PublicLinks");
            var links = config ? JsonUtility.FromJson<PublicLinks>(config.text) : null;
            game = new Game(this, Https(links?.privacy), Https(links?.support));
        }

        // Unity reports safe areas and pointer positions from the bottom left.
        // Both the shared game and IMGUI use pixels from the top left.
        static Rect PlayArea()
        {
            var safe = Screen.safeArea;
            if (safe.width <= 0 || safe.height <= 0)
                safe = new Rect(0, 0, Screen.width, Screen.height);
            float width = Mathf.Min(safe.width, safe.height * (390f / 655f));
            return new Rect(safe.center.x - width / 2, Screen.height - safe.yMax, width, safe.height);
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || game == null) return;
            Rect area = PlayArea();
            if (area != viewport) pointer = NoPointer;
            viewport = area;
            double now = Time.realtimeSinceStartupAsDouble;
            float dt = paused || unfocused || lastPaint == 0 ? 0f : (float)(now - lastPaint);
            lastPaint = now;

            Color old = GUI.color;
            try { game.Frame(dt, area.width, area.height); }
            finally { GUI.color = old; }
        }

        public void Draw(string id, float x, float y, float w, float h, uint rgba, float rotation)
        {
            if (w <= 0 || h <= 0) return;
            Texture2D texture;
            if (id.Length == 0) texture = Texture2D.whiteTexture;
            else if (!art.TryGetValue(id, out texture))
            {
                Debug.LogError("Missing art in Resources/Art: " + id);
                art[id] = null;
                return;
            }
            if (!texture) return;

            // Background and modal shade extend under cutouts. Controls stay in the safe area.
            bool backdrop = id == "bay";
            Rect rect = backdrop || id.Length == 0
                ? new Rect(0, 0, Screen.width, Screen.height)
                : new Rect(viewport.x + x, viewport.y + y, w, h);
            GUI.color = new Color32((byte)(rgba >> 24), (byte)(rgba >> 16), (byte)(rgba >> 8), (byte)rgba);
            if (rotation == 0)
            {
                GUI.DrawTexture(rect, texture, backdrop ? ScaleMode.ScaleAndCrop : ScaleMode.StretchToFill, true);
                return;
            }

            Matrix4x4 old = GUI.matrix;
            GUIUtility.RotateAroundPivot(rotation, rect.center);
            try { GUI.DrawTexture(rect, texture, ScaleMode.StretchToFill, true); }
            finally { GUI.matrix = old; }
        }

        void Update()
        {
            if (paused || unfocused || game == null) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                pointer = NoPointer;
                game.Back();
                return;
            }
            if (viewport != PlayArea())
            {
                pointer = NoPointer;
                return;
            }

            int count = Input.touchCount;
            if (count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (pointer == NoPointer && touch.phase == TouchPhase.Began)
                        Begin(touch.fingerId, touch.position);
                    if (pointer != touch.fingerId) continue;
                    if (touch.phase == TouchPhase.Ended) Release(touch.position);
                    else if (touch.phase == TouchPhase.Canceled) pointer = NoPointer;
                    return;
                }
                pointer = NoPointer;
                return;
            }

            if (pointer != Mouse) pointer = NoPointer;
            if (Input.GetMouseButtonDown(0)) Begin(Mouse, Input.mousePosition);
            if (pointer == Mouse && Input.GetMouseButtonUp(0)) Release(Input.mousePosition);
        }

        void Begin(int id, Vector2 position)
        {
            position.y = Screen.height - position.y;
            if (!viewport.Contains(position)) return;
            pointer = id;
            start = position - viewport.position;
        }

        void Release(Vector2 position)
        {
            pointer = NoPointer;
            position.y = Screen.height - position.y;
            Vector2 end = position - viewport.position;
            if (Vector2.Distance(start, end) > .03f * viewport.width)
                game.Swipe(start.x, start.y, end.x, end.y);
            else game.Tap(end.x, end.y);
        }

        public void Sound(string id)
        {
            if (!paused && !unfocused && sounds.TryGetValue(id, out var clip)) effects.PlayOneShot(clip);
        }

        static string Https(string value)
        {
            return Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
                   uri.Scheme == Uri.UriSchemeHttps && uri.Host.Length > 0 && uri.UserInfo.Length == 0
                ? uri.AbsoluteUri : null;
        }

        public void Link(string url)
        {
            string safe = Https(url);
            if (safe != null) Application.OpenURL(safe);
        }

        public int Read(string key, int fallback)
        {
            if (session.TryGetValue(key, out int value)) return value;
            try { return PlayerPrefs.GetInt(PrefPrefix + key, fallback); }
            catch (PlayerPrefsException) { WarnStorage(); return fallback; }
        }

        public void Save(string key, int value)
        {
            session[key] = value;
            try
            {
                PlayerPrefs.SetInt(PrefPrefix + key, value);
                dirty = true;
            }
            catch (PlayerPrefsException) { WarnStorage(); }
        }

        void WarnStorage()
        {
            if (warned) return;
            warned = true;
            Debug.LogWarning("Device storage is unavailable. Progress may only last for this session.");
        }

        // Flush a turn's related keys together before its animation finishes.
        void LateUpdate() => Flush();
        void OnApplicationQuit() => Flush();

        void Flush()
        {
            if (!dirty) return;
            dirty = false;
            try { PlayerPrefs.Save(); }
            catch (PlayerPrefsException) { WarnStorage(); }
        }

        void OnApplicationPause(bool value) { paused = value; ResetInteraction(); }
        void OnApplicationFocus(bool value) { unfocused = !value; ResetInteraction(); }

        void ResetInteraction()
        {
            pointer = NoPointer;
            lastPaint = 0;
            if (!paused && !unfocused) return;
            if (effects) effects.Stop();
            Flush();
        }
    }
}
