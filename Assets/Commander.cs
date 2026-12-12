using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;
using Game.AI;
using Game.Persistence;
using Game.Core;
using Game.Presentation;
using static Game.Presentation.Field;
using System.Globalization;
using System.Linq;
using Debug = UnityEngine.Debug;

namespace Game.Presentation
{
    public class Commander : MonoBehaviour
    {
#if UNITY_WEBGL && !UNITY_EDITOR
 [DllImport("__Internal")]static extern void Dispatch(string s);
 [DllImport("__Internal")]static extern void ProjectBoard(float[] coords);
#else
        static void Dispatch(string s)
        {
            Debug.Log(s);
        }
        static void ProjectBoard(float[] coords)
        {
        }
#endif
        [Serializable]
        class Info
        {
            public string type, reason; public State state; public Record data; public Move[] moves; public int[] damage, loss;
            public int frame, sel, goal, source, k, eventId; public bool ai;
        }
        [Serializable]
        class Options
        {
            public bool cinema = true, shake = true, grid = true; public int quality = 2; public float speed = 1;
        }
        Options options = new Options();
        static void Emit(string name, string reason = "")
        {
            Dispatch(JsonUtility.ToJson(new Info { type = name, reason = reason }));
        }
        static void Sound(Kind k, int e)
        {
            Dispatch(JsonUtility.ToJson(new Info { type = "sound", k = (int)k, eventId = e }));
        }
        string[] nations = "vietnam usa soviet_union united_kingdom germany france china japan south_korea india israel".Split(' ');
        Dictionary<int, AssetBundle> packs = new Dictionary<int, AssetBundle>();
        Match game;
        Field field;
        int frame, epoch, selected, mode; // menu, play, gallery, playback
        Move goal; List<Move> choices = new List<Move>();
        GameObject[] views = new GameObject[39];
        Renderer[][] lods = new Renderer[39][];
        List<GameObject> markers = new List<GameObject>();
        State S => game.frames[frame];
        bool pause, busy, skip, loading;
        bool Cpu => mode == 1 && !game.data.local && S.side != game.data.human && S.result == 0;
        float[] xy = new float[264];
        GameObject model; float spin;
        Vector3 lastPos; Quaternion lastRot;
        void Start()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
  WebGLInput.captureAllKeyboardInput=false;
#endif
            field = new Field();
            Home();
        }
        void Home()
        {
            epoch++;
            mode = 0;
            pause = busy = false;
            Clear();
            field.world.SetActive(true);
            field.studio.SetActive(false);
            field.lines.SetActive(false);
            field.cover.SetActive(false);
            Emit("ready");
        }
        IEnumerator Load(int n)
        {
            if (packs.ContainsKey(n))
                yield break;
            var url = Application.absoluteURL;
            string path = "Packs/" + nations[n] + ".bundle";
            path = string.IsNullOrEmpty(url) ? "file:///" + System.IO.Path.GetFullPath("Build/" + path) : new Uri(new Uri(url), path).AbsoluteUri;
            using (var req = UnityWebRequestAssetBundle.GetAssetBundle(path))
            {
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                {
                    var pack = DownloadHandlerAssetBundle.GetContent(req);
                    if (pack)
                        packs[n] = pack;
                }
                if (!packs.ContainsKey(n))
                    Emit("error", nations[n] + " " + req.error);
            }
        }
        void Drop(int a, int b)
        {
            foreach (var key in packs.Keys.ToArray())
            if (key != a && key != b)
            {
                packs[key].Unload(true);
                packs.Remove(key);
            }
        }
        IEnumerator Begin(Record record, bool replay)
        {
            Match next;
            try
            {
                State start = record.lesson < 0 ? null : Study.Setup(record.lesson, out goal);
                next = new Match(record, start);
            }
            catch (Exception e) { Emit("error", e.Message); yield break; }
            loading = true;
            epoch++;
            Clear();
            Drop(record.red, record.blue);
            yield return Load(record.red);
            if (packs.ContainsKey(record.red))
                yield return Load(record.blue);
            loading = false;
            if (!packs.ContainsKey(record.red) || !packs.ContainsKey(record.blue))
            {
                Home();
                yield break;
            }
            game = next;
            mode = replay ? 3 : 1;
            frame = replay ? 0 : game.frames.Count - 1;
            field.world.SetActive(true);
            field.studio.SetActive(false);
            field.cover.SetActive(S.tactical);
            pause = busy = false;
            selected = 0;
            ResetCam();
            Draw();
            Notify();
        }
        void ResetCam()
        {
            field.focus = Vector3.zero;
            field.pitch = 58;
            field.yaw = game.data.human == 1 ? 180 : 0;
            field.distance = 19.6f;
        }
        GameObject Piece(int n, Kind k, Transform parent, float size, int id)
        {
            var prefab = packs[n].LoadAsset<GameObject>(k.ToString());
            var root = new GameObject(k.ToString());
            root.transform.SetParent(parent, false);
            var obj = Instantiate(prefab, root.transform, false);
            foreach (var group in obj.GetComponentsInChildren<LODGroup>())
                group.enabled = false;
            var renderers = obj.GetComponentsInChildren<Renderer>(true);
            var ext = renderers[0].bounds;
            foreach (var r in renderers)
            {
                r.sharedMaterial = field.skin;
                ext.Encapsulate(r.bounds);
            }
            float scale = size / Mathf.Max(.001f, Mathf.Max(ext.size.x, ext.size.z, ext.size.y));
            obj.transform.localScale *= scale;
            obj.transform.localPosition -= new Vector3(ext.center.x, ext.min.y, ext.center.z) * scale;
            var animation = obj.GetComponentInChildren<Animation>();
            if (animation)
            {
                animation.playAutomatically = false;
                animation.Stop();
            }
            lods[id] = renderers;
            Level(id, id == 0 ? 0 : 2);
            return root;
        }
        void Level(int id, int level)
        {
            foreach (var r in lods[id])
            {
                bool active = r.name.EndsWith("LOD" + level, StringComparison.Ordinal);
                if (r.enabled != active)
                    r.enabled = active;
            }
        }
        IEnumerator Gallery(int n, int k)
        {
            loading = true;
            epoch++;
            Clear();
            Drop(n, n);
            yield return Load(n);
            loading = false;
            if (!packs.ContainsKey(n))
            {
                Home();
                yield break;
            }
            mode = 2;
            field.lines.SetActive(false);
            field.cover.SetActive(false);
            field.world.SetActive(false);
            field.studio.SetActive(true);
            model = Piece(n, (Kind)k, null, 2, 0);
            spin = 150;
            Run(model, true);
            Emit("gallery");
        }
        void Clear()
        {
            if (model)
                Destroy(model);
            foreach (var o in views)
            if (o)
                Destroy(o);
            views = new GameObject[39];
            ClearMarks();
        }
        void ClearMarks()
        {
            foreach (var o in markers)
                Destroy(o);
            markers.Clear();
        }
        void Draw()
        {
            foreach (var u in S.units)
            {
                if (!u.Alive || u.carrier != 0)
                {
                    if (views[u.id])
                    {
                        Destroy(views[u.id]);
                        views[u.id] = null;
                    }
                    continue;
                }
                var g = views[u.id];
                if (!g)
                {
                    g = views[u.id] = Piece(u.side == 0 ? game.data.red : game.data.blue, u.k, null, u.k == Kind.Plane || u.k == Kind.Navy ? .94f : .83f, u.id);
                    field.Part(g.transform, PrimitiveType.Cylinder, new Vector3(0, .018f, 0), new Vector3(.724f, .021f, .724f), u.side == 0 ? "e3513f" : "4599dd");
                    field.Part(g.transform, PrimitiveType.Cylinder, new Vector3(0, .041f, 0), new Vector3(.62f, .01f, .62f), "263039");
                }
                g.transform.position = Pos(u.pos);
                g.transform.rotation = Quaternion.Euler(0, u.side == 0 ? 180 : 0, 0);
                Run(g, false);
            }
            Marks();
        }
        void Marks()
        {
            ClearMarks();
            choices.Clear();
            field.lines.SetActive(options.grid || selected > 0);
            if (selected == 0)
                return;
            choices = game.rules.Legal(S).FindAll(m => m.id == selected);
            foreach (var m in choices)
            {
                string col = m.op == Order.Move ? "9afce0" : m.op == Order.Join ? "efca5a" : "ff643b";
                markers.Add(field.Part(null, PrimitiveType.Cylinder, Pos(m.to) + Vector3.up * .009f, new Vector3(m.op == Order.Move ? .265f : .895f, .011f, m.op == Order.Move ? .265f : .895f), col));
            }
            markers.Add(field.Part(null, PrimitiveType.Cylinder, Pos(S.units[selected].pos), new Vector3(.875f, .011f, .875f), "ffce32"));
        }
        void Notify()
        {
            int[] d = new int[choices.Count], l = new int[d.Length];
            for (int j = 0; j < d.Length; j++)
            {
                var m = choices[j];
                var t = S.board[m.to];
                var n = game.rules.Preview(S, m);
                d[j] = S.units[t].hp - n.units[t].hp;
                l[j] = n.units[m.id].Alive ? 0 : 1;
            }
            Dispatch(JsonUtility.ToJson(new Info { type = mode == 3 ? "replay" : "board", state = S, data = game.data, moves = choices.ToArray(), damage = d, loss = l, frame = frame, sel = selected, ai = Cpu, goal = goal.to, source = S.units[goal.id].pos }));
        }
        void Choose(int id)
        {
            if (id < 0 || id > 38)
                return;
            if (id != 0 && (S.units[id].side != S.side || S.Used(id) || !S.units[id].Alive))
                return;
            selected = selected == id ? 0 : id;
            if (selected != 0)
                Sound(S.units[id].k, 0);
            Marks();
            Notify();
        }
        void Run(GameObject o, bool active)
        {
            var anim = o.GetComponentInChildren<Animation>();
            if (!anim)
                return;
            if (active)
            {
                anim.wrapMode = WrapMode.Loop;
                anim.Play();
            }
            else
                anim.Stop();
        }
        IEnumerator Act(Move m)
        {
            busy = true;
            skip = false;
            int token = epoch;
            if (game.data.lesson >= 0 && !m.Same(goal) && !(game.data.lesson >= 8 && game.rules.Preview(S, m).result == Result.Red))
            {
                Emit("retry");
                busy = false;
                yield break;
            }
            ClearMarks();
            selected = 0;
            choices.Clear();
            var before = S;
            game.Play(m);
            frame++;
            if (game.data.lesson >= 0)
                S.result = Result.Red;
            Emit("animate");
            if (game.data.lesson < 0)
                Dispatch(JsonUtility.ToJson(new Info { type = "save", data = game.data }));
            if (m.op != Order.End)
            {
                var a = before.units[m.id];
                int victim = before.board[m.to];
                bool hit = m.op == Order.Capture || m.op == Order.Stay;
                var g = views[m.id];
                if (!g)
                {
                    g = views[m.id] = Piece(a.side == 0 ? game.data.red : game.data.blue, a.k, null, .82f, m.id);
                }
                var from = Pos(a.pos);
                var to = Pos(m.to);
                var dir = (to - from).normalized;
                g.transform.rotation = Quaternion.LookRotation(dir);
                Run(g, true);
                Level(a.id, 0);
                Sound(a.k, hit ? 2 : 1);
                bool zoom = options.cinema && hit;
                float time = 0;
                bool impact = false;
                var particles = new List<GameObject>();
                if (hit)
                    Level(victim, 0);
                while (time < 1 && !skip)
                {
                    if (epoch != token)
                        yield break;
                    if (pause)
                    {
                        yield return null;
                        continue;
                    }
                    time = Mathf.Min(1, time + Time.deltaTime * options.speed / (zoom ? 1.52f : .63f));
                    float t = Mathf.SmoothStep(0, 1, time);
                    g.transform.position = Vector3.Lerp(from, to, S.units[a.id].pos == m.to ? t : .14f * Mathf.Sin(Mathf.PI * t));
                    if (a.k == Kind.Plane)
                    {
                        g.transform.position += Vector3.up * Mathf.Sin(t * Mathf.PI) * .83f;
                        g.transform.Rotate(0, 0, Mathf.Sin(t * 6) * .6f);
                    }
                    if (zoom)
                    {
                        float w = Mathf.SmoothStep(0, 1, Mathf.Min(1, Mathf.Min(time, 1 - time) * 5));
                        var target = Vector3.Lerp(field.focus, (to + from) * .5f + Vector3.up * .34f, w);
                        if (options.shake && time > .51f && time < .63f)
                            target += UnityEngine.Random.insideUnitSphere * .033f;
                        field.Aim(target, field.yaw + 27 * w, Mathf.Lerp(field.pitch, 28, w), Mathf.Lerp(field.distance, 3.5f + Vector3.Distance(from, to), w));
                    }
                    if (time >= .51f && !impact)
                    {
                        impact = true;
                        if (hit)
                            Sound(before.units[victim].k, S.units[victim].Alive ? 3 : 4);
                        for (int j = 0; j < (options.quality == 0 ? 5 : 14); j++)
                        {
                            var p = field.Part(null, PrimitiveType.Cube, hit ? to : g.transform.position, Vector3.one * .064f, hit ? j % 2 == 0 ? "ffbd44" : "facb98" : a.k == Kind.Navy ? "baf5ea" : "cfb58b");
                            particles.Add(p);
                            Destroy(p, 1.1f);
                        }
                    }
                    if (impact)
                    for (int i = 0; i < particles.Count; i++)
                    if (particles[i])
                    {
                        var p = particles[i].transform;
                        float u = (time - .51f) * 2;
                        p.position = (hit ? to : from) + new Vector3(Mathf.Cos(i * 5) * u * .64f, Mathf.Sin(u * 3.14f) * (.2f + i * .036f), Mathf.Sin(i * 5) * u * .64f);
                        p.localScale = Vector3.one * (1 - u) * .1f;
                    }
                    yield return null;
                }
                foreach (var p in particles)
                if (p)
                    Destroy(p);
            }
            Draw();
            busy = false;
            Notify();
        }
        IEnumerator Think()
        {
            busy = true;
            int token = epoch;
            int lv = game.data.level;
            var search = new Search(game.rules, game.data.moves.Count * 17 + 83);
            foreach (var f in game.frames)
                search.Seen.Add(f.Key());
            float stamp = Time.realtimeSinceStartup;
            foreach (var _ in search.Think(S, lv, new[] { 500, 1000, 2550 }[lv]))
            {
                if (Time.realtimeSinceStartup - stamp > .005f)
                {
                    yield return null;
                    stamp = Time.realtimeSinceStartup;
                }
                if (epoch != token)
                    yield break;
            }
            yield return new WaitForSeconds(.38f);
            while (pause && epoch == token)
                yield return null;
            if (epoch == token)
                yield return Act(search.Best);
        }
        public void Command(string line)
        {
            try
            {
                int cut = line.IndexOf(' ');
                var cmd = cut < 0 ? line : line.Substring(0, cut);
                var arg = line.Substring(cut + 1);
                string[] p = arg.Split(',');
                float F(int i) => float.Parse(p[i], CultureInfo.InvariantCulture);
                if (cmd == "options")
                {
                    options = JsonUtility.FromJson<Options>(arg);
                    QualitySettings.antiAliasing = options.quality == 0 ? 0 : 2;
                    RenderSettings.sun.shadows = options.quality == 0 ? LightShadows.None : options.quality == 1 ? LightShadows.Hard : LightShadows.Soft;
                    if (mode == 1 || mode == 3)
                        Marks();
                    return;
                }
                if (loading)
                    return;
                if (cmd == "home")
                {
                    Home();
                    return;
                }
                if (cmd == "new" || cmd == "replay")
                {
                    StartCoroutine(Begin(JsonUtility.FromJson<Record>(arg), cmd == "replay"));
                    return;
                }
                if (cmd == "gallery")
                {
                    StartCoroutine(Gallery((int)F(0), (int)F(1)));
                    return;
                }
                if (cmd == "pause")
                {
                    pause = arg == "1";
                    return;
                }
                if (cmd == "skip")
                {
                    skip = true;
                    return;
                }
                if (cmd == "drag")
                {
                    if (mode == 2)
                        spin += F(0);
                    else
                    {
                        field.yaw += F(0);
                        field.pitch = Mathf.Clamp(field.pitch + F(1), 27, 86);
                    }
                    return;
                }
                if (mode != 1 && mode != 3)
                    return;
                if (cmd == "reset")
                {
                    ResetCam();
                    return;
                }
                if (cmd == "pan")
                {
                    field.focus = Vector3.ClampMagnitude(field.focus + Quaternion.Euler(0, field.yaw, 0) * new Vector3(F(0), 0, F(1)), 6);
                    return;
                }
                if (cmd == "zoom")
                {
                    field.distance = Mathf.Clamp(field.distance + F(0), 4, 28);
                    return;
                }
                if (cmd == "seek" && mode == 3)
                {
                    frame = Mathf.Clamp(int.Parse(arg), 0, game.frames.Count - 1);
                    Draw();
                    Notify();
                    return;
                }
                if (mode != 1 || pause || busy || Cpu || S.result != 0)
                    return;
                switch (cmd)
                {
                    case "pick":
                        int cell = field.Pick(F(0), F(1));
                        if (cell >= 0 && choices.Exists(m => m.to == cell))
                            Emit("target", cell.ToString());
                        else
                            Choose(cell >= 0 ? S.board[cell] : 0);
                        break;
                    case "select":
                        Choose(int.Parse(arg));
                        break;
                    case "play":
                        StartCoroutine(Act(choices[int.Parse(arg)]));
                        break;
                    case "end":
                        if (S.tactical && S.steps > 0)
                            StartCoroutine(Act(Move.Pass));
                        break;
                    case "resign":
                        game.data.resign = S.side;
                        S.result = S.side == 0 ? Result.Blue : Result.Red;
                        Notify();
                        break;
                }
            }
            catch (Exception e) { Debug.LogException(e); Emit("error", e.Message); }
        }
        void Update()
        {
            if (loading)
                return;
            if (mode == 0)
            {
                field.Aim(new Vector3(.3f, 0, -1), 27 + Mathf.Sin(Time.time * .063f) * 5, 35, 12);
                return;
            }
            if (mode == 2)
            {
                spin += Time.deltaTime * 12;
                if (model)
                    model.transform.rotation = Quaternion.Euler(0, spin, 0);
                field.Aim(new Vector3(-.46f, .78f, 0), 0, 17, 4.8f);
                return;
            }
            if (!busy)
                field.Aim(field.focus, field.yaw, field.pitch, field.distance);
            if (!busy && Cpu && !pause && !loading)
                StartCoroutine(Think());
            if (!busy)
            foreach (var u in S.units)
            if (u.Alive && views[u.id])
            {
                int level = field.distance < 8 ? 0 : field.distance < 15 || selected == u.id ? 1 : 2;
                Level(u.id, level);
            }
            var tr = field.cam.transform;
            if (lastPos != tr.position || lastRot != tr.rotation || Time.frameCount % 30 == 0)
            {
                lastPos = tr.position;
                lastRot = tr.rotation;
                for (int i = 0; i < 132; i++)
                {
                    var v = field.cam.WorldToViewportPoint(Pos(i));
                    xy[2 * i] = v.x;
                    xy[2 * i + 1] = 1 - v.y;
                }
                ProjectBoard(xy);
            }
        }
    }
}
