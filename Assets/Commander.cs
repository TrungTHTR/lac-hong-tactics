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
    public partial class Commander : MonoBehaviour
    {
#if UNITY_WEBGL && !UNITY_EDITOR
 [DllImport("__Internal")]static extern void Dispatch(string s);
 [DllImport("__Internal")]static extern int HudUnit([Out] float[] rect);
 [DllImport("__Internal")]static extern void ProjectBoard(float[] coords);
#else
        static int HudUnit(float[] rect) => 0;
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
            public string type, reason; public State state; public Record data; public Move[] moves; public int[] damage, loss, checks, promotions, area, returnDamage, reach, stride, sightRadius;
            public int frame, sel, goal, goalOrder, source, sourceId, k, eventId; public bool ai, canUndo, undone;
        }
        [Serializable]
        class Options
        {
            public bool cinema = true, shake = true, grid = true, shadows = true, water = true, fx = true; public int fps = 60; public float resolution = 1, sensitivity = 1; public int quality = 2; public float speed = 1;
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
        ActionFX effects, atmosphere;
        struct Engine
        {
            public Transform body, left, right;
            public float size;
            public Kind kind;
        }
        readonly Transform[] carryFx = new Transform[39], castFx = new Transform[39];
        readonly Engine[] engines = new Engine[39];
        float bankTime = -1;
        float vaporClock;
        void LateUpdate()
        {
            if (atmosphere == null) return;
            UpdateFace();
            Shader.SetGlobalFloat("_Breeze",options.fx?vaporClock:0);
            if(!options.fx || loading || mode==0) effects.Hide();
            field.ShiftSky(vaporClock,pause ? 0 : Time.deltaTime,options.fx,options.quality);
            if (!options.fx || loading || mode == 0) { atmosphere.Hide(); return; }
            if (!pause) vaporClock += Time.deltaTime;
            atmosphere.StartFrame(options.quality);
            if(mode!=2) {
                field.SkyFX(atmosphere,vaporClock,options.quality);
                if(options.water && field.detail>0) atmosphere.Rapids(vaporClock,field.detail);
            }
            for (int i=0; i<engines.Length; i++)
            {
                var unit=engines[i];
                if (aboard[i] || !unit.body || !unit.body.gameObject.activeInHierarchy || !unit.left) continue;
                if (mode!=2 && !busy && options.quality==0 && field.distance>15 && selected!=i) continue;
                var aft=-unit.body.forward;
                atmosphere.Vapor(unit.left,aft,unit.kind,unit.size,vaporClock+i*.31f,i==0);
                if (unit.right) atmosphere.Vapor(unit.right,aft,unit.kind,unit.size,vaporClock+i*.31f+.134f,i==0);
            }
            atmosphere.Show();
        }
        int frame, epoch, selected, mode; // menu, play, gallery, playback
        Move goal; List<Move> choices = new List<Move>();
        GameObject[] views = new GameObject[39];
        Renderer[][] lods = new Renderer[39][];
        readonly int[] visibleLod = new int[39];
        static readonly string[] suffix = {"LOD0", "LOD1", "LOD2"};
        List<GameObject> markers = new List<GameObject>();
        State S => game.frames[frame];
        int replaySide=-1;
        int Viewer => mode==3 ? replaySide : game.data.lesson>=Study.FieldStart ? 0 : remote || !game.data.local ? game.data.human : S.side;
        bool Hidden(State s, Unit u) => Viewer>=0 && s.HiddenFrom(Viewer,u);
        [Serializable] class Seat { public Record record; public State view; public int count; public Move order; }
        bool remote;
        int serverFrame;
        void SetSeat(Seat seat) {
            remote=seat!=null;
            if(!remote) return;
            game.data=seat.record;
            game.frames.Clear(); game.frames.Add(seat.view);
            serverFrame=seat.count;
            frame=selected=0;
        }
        bool pause, busy, skip, loading;
        bool Cpu => mode == 1 && !game.data.local && S.side != game.data.human && S.result == 0;
        float[] xy = new float[264];
        GameObject model;
        float spin, studioDistance, studioPitch;
        bool revolving;
        Vector3 lastPos; Quaternion lastRot;
        void Start()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
  WebGLInput.captureAllKeyboardInput=false;
#endif
            field = new Field();
            field.Detail(0);
            effects = new ActionFX(field.cam);
            atmosphere = new ActionFX(field.cam);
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
            field.Landscape(null);
            Emit("ready");
        }
        readonly Dictionary<int,Material[]> fabrics = new Dictionary<int,Material[]>();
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
                    {
                        if(n==0) packs[n]=pack;
                        else
                        {
                            var atlas=pack.LoadAsset<Texture2D>("Livery");
                            var rain=pack.LoadAsset<Texture2D>("RainLivery");
                            if(atlas && rain)
                            {
                                var paint=new Material(field.vietnam){mainTexture=rain};
                                paint.SetFloat("_Mountain",1);
                                var cloth=new Material(paint);
                                cloth.SetFloat("_Vehicle",0);
                                fabrics[n]=new[] {
                                    new Material(field.vietnam){mainTexture=atlas},
                                    new Material(field.uniform){mainTexture=atlas},
                                    paint,cloth
                                };
                                packs[n]=pack;
                            }
                            else pack.Unload(true);
                        }
                    }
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
                if(fabrics.TryGetValue(key,out var mats))
                {
                    foreach(var mat in mats) Destroy(mat);
                    fabrics.Remove(key);
                }
                packs[key].Unload(true);
                packs.Remove(key);
            }
        }
        IEnumerator Begin(Record record, bool replay, Seat seat=null)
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
            replaySide=-1;
            mode = replay ? 3 : 1;
            frame = replay ? 0 : game.frames.Count - 1;
            SetSeat(seat);
            field.world.SetActive(true);
            field.studio.SetActive(false);
            field.cover.SetActive(S.tactical && !S.advanced);
            field.Landscape(S.View(Viewer));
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
            bool highland=field.detail>0;
            var prefab = packs[n].LoadAsset<GameObject>((highland?"Rain":"")+k.ToString());
            var root = new GameObject(k.ToString());
            root.transform.SetParent(parent, false);
            var obj = Instantiate(prefab, root.transform, false);
            foreach (var group in obj.GetComponentsInChildren<LODGroup>())
                group.enabled = false;
            var renderers = obj.GetComponentsInChildren<Renderer>(true);
            var ext = renderers[0].bounds;
            foreach (var r in renderers)
            {
                if(n==0)
                    r.sharedMaterial = highland ? (Person(k)?field.cloth13:field.paint13) : (Person(k)?field.uniform:field.vietnam);
                else
                    r.sharedMaterial = fabrics[n][(highland?2:0)+(Person(k)?1:0)];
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
            engines[id]=(k==Kind.Engineer || k==Kind.Base) ? new Engine{body=root.transform,kind=k,size=size} : default;
            carryFx[id]=castFx[id]=null;
            if (Person(k))
            {
                foreach (var joint in obj.GetComponentsInChildren<Transform>(true))
                {
                    if (joint.name=="CarryFx") carryFx[id]=joint;
                    if (joint.name=="CastFx") castFx[id]=joint;
                }
            }
            if ((int)k>=5 || (k==Kind.Base && highland))
            {
                var engine=new Engine {body=root.transform,size=size,kind=k};
                foreach (var joint in obj.GetComponentsInChildren<Transform>(true))
                {
                    if (joint.name=="Vapor0") engine.left=joint;
                    if (joint.name=="Vapor1") engine.right=joint;
                }
                engines[id]=engine;
                Run(root,"Scene",id*.381966f % 1);
            }
            lods[id] = renderers;
            visibleLod[id] = -1;
            Level(id, id == 0 ? 0 : 2);
            return root;
        }
        void Level(int id, int level)
        {
            if (visibleLod[id] == level) return;
            visibleLod[id] = level;
            foreach (var r in lods[id])
            {
                bool active = r.name.EndsWith(suffix[level], StringComparison.Ordinal);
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
            galleryKind = (Kind)k;
            galleryNation = n;
            busy = false;
            field.lines.SetActive(false);
            field.cover.SetActive(false);
            field.world.SetActive(false);
            field.studio.SetActive(true);
            model = Piece(n, (Kind)k, null, 2, 0);
            ResetStudio();
            if (Person(galleryKind) || !engines[0].body) Run(model, Person(galleryKind) ? "Idle" : "Travel");
            Emit("gallery");
        }
        void ResetStudio()
        {
            bankTime = -1;
            if (model) model.transform.position = Vector3.zero;
            handFocus = null;
            spin = 148;
            studioPitch = Person(galleryKind) ? 11 : 29;
            studioDistance = Person(galleryKind) ? 4.05f : 3.83f;
            revolving = true;
        }
        // The HTML dock leaves a square opening for this camera. Render the
        // selected nation's mesh directly on the GPU, without a pixel readback.
        Camera faceCamera;
        GameObject faceModel;
        int faceId;
        readonly float[] faceRect = new float[4];
        void RemoveFace()
        {
            faceId = 0;
            if (faceCamera) faceCamera.enabled = false;
            if (faceModel) {
                faceModel.SetActive(false);
                Destroy(faceModel);
                engines[0] = default;
                lods[0] = null;
            }
        }
        void UpdateFace()
        {
            const int layer = 30;
            int id = !busy && !loading && options.quality > 0 && (mode == 1 || mode == 3)
                ? HudUnit(faceRect) : 0;
            if (id <= 0 || id >= S.units.Length || !S.units[id].Alive || Hidden(S,S.units[id])) {
                if (faceId != 0) RemoveFace();
                return;
            }
            var u = S.units[id];
            bool human = Person(u.k);
            if (!faceCamera) {
                faceCamera = new GameObject("HUD portrait").AddComponent<Camera>();
                faceCamera.clearFlags = CameraClearFlags.SolidColor;
                faceCamera.backgroundColor = new Color(.05f,.12f,.15f);
                faceCamera.cullingMask = 1 << layer;
                field.cam.cullingMask &= ~(1 << layer);
                faceCamera.depth = field.cam.depth + 1;
                faceCamera.nearClipPlane = .05f;
                faceCamera.farClipPlane = 6;
                faceCamera.allowHDR = false;
                faceCamera.allowMSAA = false;
                faceCamera.useOcclusionCulling = false;
                var data = faceCamera.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                data.renderShadows = false;
                data.renderPostProcessing = false;
            }
            if (id != faceId) {
                RemoveFace();
                faceId = id;
                // Slot zero is reserved for previews and never holds a board piece.
                faceModel = Piece(u.side == 0 ? game.data.red : game.data.blue, u.k, null, 2, 0);
                foreach (var part in faceModel.GetComponentsInChildren<Transform>(true))
                    part.gameObject.layer = layer;
                foreach (var r in lods[0]) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                engines[0] = default;
                if (human) Run(faceModel,"Idle");
                faceModel.transform.position = new Vector3(90,0,0);
                faceCamera.fieldOfView = 43;
                var focus = faceModel.transform.position + Vector3.up * (human ? 1.54f :
                    u.k == Kind.Plane ? .3f : u.k == Kind.Base ? .88f : .48f);
                faceCamera.transform.rotation = Quaternion.Euler(human ? 6 : 26,0,0);
                faceCamera.transform.position = focus - faceCamera.transform.forward * (human ? 1.38f : 3.05f);
            }
            faceCamera.rect = new Rect(faceRect[0],faceRect[1],faceRect[2],faceRect[3]);
            faceCamera.enabled = true;
            float drift = options.fx ? Mathf.Sin(vaporClock*.76f)*(human ? 3 : 12) : 0;
            faceModel.transform.rotation = Quaternion.Euler(0, (human ? 153 : 138) + drift, 0);
        }
        void Clear()
        {
            RemoveFace();
            effects.Hide();
            atmosphere.Hide();
            UnloadModels();
            Array.Clear(engines,0,engines.Length);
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
        // Rank 1 is Red. Field.Pos maps increasing ranks to world +Z, independent of camera yaw.
        static Quaternion BoardFacing(int side) => side == 0 ? Quaternion.identity : Quaternion.Euler(0,180,0);
        void Draw()
        {
            field.Refresh(S.View(Viewer));
            UnloadModels();
            if(remote) for(int id=1;id<views.Length;id++) if(views[id] && !S.units[id].Alive) {
                Destroy(views[id]);views[id]=null;
            }
            foreach (var u in S.units)
            {
                if (!u.Alive || u.carrier != 0 || Hidden(S,u))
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
                    if(field.detail>0) field.Ring(g.transform,Vector3.up*.006f,u.side==0?"ff5138":"369fff",.367f);
                    else {
                    field.Part(g.transform, PrimitiveType.Cylinder, new Vector3(0, .018f, 0), new Vector3(.724f, .021f, .724f), u.side == 0 ? "e3513f" : "4599dd");
                    field.Part(g.transform, PrimitiveType.Cylinder, new Vector3(0, .041f, 0), new Vector3(.62f, .01f, .62f), "263039");
                    }
                }
                g.transform.position = Pos(u.pos);
                g.transform.rotation = BoardFacing(u.side);
                Decorate(g,u.k,TokenSize(u.k),u.hero,u.checking);
                if (Person(u.k)) Run(g, "Idle", field.detail>0 && busy ? 0 : u.id * .381966f % 1);
            }
            DrawRiders();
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
                if(m.skill!=0 || m.op>=Order.Sandbags) continue;
                string col = m.op == Order.Move ? "9afce0" : m.op == Order.Join ? "efca5a" : "ff643b";
                markers.Add(field.Part(null, PrimitiveType.Cylinder, Pos(m.to) + Vector3.up * .009f, new Vector3(m.op == Order.Move ? .265f : .895f, .011f, m.op == Order.Move ? .265f : .895f), col));
            }
            if(field.detail>0)markers.Add(field.Ring(null,Pos(S.units[selected].pos)+Vector3.up*.011f,"ffce32",.445f));
            else markers.Add(field.Part(null, PrimitiveType.Cylinder, Pos(S.units[selected].pos), new Vector3(.875f, .011f, .875f), "ffce32"));
        }
        void Undo()
        {
            if (mode != 1 || remote || busy || Cpu || !game.TryUndo()) return;
            frame = game.frames.Count - 1;
            selected = 0;
            pause = false;
            if (Study.IsCombination(game.data.lesson))
                goal = Study.Guide(S, game.data.lesson, game.rules);
            Draw();
            if (game.data.lesson < 0)
                Dispatch(JsonUtility.ToJson(new Info { type = "save", data = game.data }));
            Notify(true);
        }
        void Notify(bool undone = false)
        {
            var observed=S.View(Viewer);
            int[] d = new int[choices.Count], l = new int[d.Length], reaction=new int[d.Length];
            int[] radius=null, stride=null, reach=null, area=null;
            if(observed.monsoon) {
                radius=new int[39];stride=new int[39];reach=new int[39];
                foreach(var u in observed.units) if(u.Alive) {
                    radius[u.id]=observed.Radius(u);
                    reach[u.id]=observed.Reach(u);
                    int distance=u.k==Kind.Plane ? observed.Flight : Game.Rules.BoardRules.Ranges[(int)u.k];
                    stride[u.id]=distance==0 ? 0 : Math.Max(1,distance-State.Penalty(observed.Cost(u,u.pos,true)));
                }
                area=observed.WatchArea(observed.units[selected]);
            }
            for (int j = 0; j < d.Length; j++)
            {
                var m = choices[j];
                var t = observed.board[m.to];
                var n = game.rules.Preview(observed, m);
                reaction[j]=n.reactionDamage;
                d[j] = m.op==Order.Watch ? 0 : m.op>=Order.Sandbags ? n.durability[m.to] : observed.units[t].hp - n.units[t].hp;
                l[j] = n.units[m.id].Alive ? 0 : 1;
            }
            Dispatch(JsonUtility.ToJson(new Info { type = mode == 3 ? "replay" : "board", state = observed, data = game.data, moves = choices.ToArray(), damage = d, loss = l, area=area, returnDamage=reaction, reach=reach, stride=stride, sightRadius=radius,
                checks = game.frames.Take(frame+1).Select((s,i)=>s.check ? i : -1).Where(i=>i>=1).ToArray(),
                promotions = observed.units.Where(u=>u.hero && frame>0 && !game.frames[frame-1].units[u.id].hero).Select(u=>u.id).ToArray(),
                frame = remote ? serverFrame : frame, sel = selected, ai = Cpu,
                canUndo = mode == 1 && !remote && !Cpu && game.CanUndo, undone = undone,
                goal = goal.to, goalOrder=(int)goal.op, sourceId=goal.id, source = S.units[goal.id].pos }));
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
        static bool Run(GameObject o, string clip, float phase = 0)
        {
            var anim = o.GetComponentInChildren<Animation>();
            if (!anim) return false;
            foreach (AnimationState track in anim)
                if (track.name.EndsWith(clip, StringComparison.OrdinalIgnoreCase))
                {
                    if (anim.IsPlaying(track.name)) return true;
                    track.wrapMode = WrapMode.Loop;
                    if (anim.isPlaying) anim.CrossFade(track.name, .19f);
                    else anim.Play(track.name);
                    track.normalizedTime = phase;
                    return true;
                }
            if (clip == "Travel") { anim.wrapMode = WrapMode.Loop; anim.Play(); }
            return false;
        }
        static bool Person(Kind k) => k == Kind.Commander || k == Kind.Militia || k == Kind.Engineer || k == Kind.Infantry;
        static void Pose(GameObject obj, string clip, float progress, string blendFrom=null, float mix=1, float sourceTime=0)
        {
            var anim = obj.GetComponentInChildren<Animation>();
            if (anim)
            foreach (AnimationState track in anim)
            if (track.name.EndsWith(clip, StringComparison.OrdinalIgnoreCase) ||
                (clip == "Travel" && anim.GetClipCount() == 1))
            {
                AnimationState source=null;
                if(blendFrom!=null && mix<1)
                foreach(AnimationState previous in anim)
                if(previous.name.EndsWith(blendFrom,StringComparison.OrdinalIgnoreCase))
                {
                    source=previous;
                    source.enabled=true;
                    source.normalizedTime=sourceTime;
                    source.weight=1-mix;
                    break;
                }
                track.enabled = true;
                track.weight = source==null ? 1 : mix;
                track.normalizedTime = Mathf.Clamp01(progress);
                anim.Sample();
                track.enabled = false;
                track.weight=1;
                if(source!=null) { source.enabled=false; source.weight=1; }
                return;
            }
            // A fallback for first-generation bundles with Travel only.
            if (clip == "Fall")
            {
                var body = obj.transform.GetChild(0);
                body.localRotation = Quaternion.Euler(-85 * progress, 0, 9 * progress);
                body.localPosition = new Vector3(0,.13f,-.25f) * progress;
            }
        }

        Transform handFocus;
        int galleryNation;
        Kind galleryKind;
        IEnumerator Demonstrate(string choice)
        {
            int token = epoch;
            busy = true;
            pause = skip = false;
            Emit("animate");
            UnloadModels();
            model.SetActive(false);
            field.studio.SetActive(false);
            field.world.SetActive(true);
            bool firing = galleryKind == Kind.Plane || galleryKind == Kind.Missile || galleryKind == Kind.Guard;
            Kind actor = firing ? galleryKind : Kind.Plane;
            Kind target = firing ? (actor == Kind.Guard ? Kind.Plane : Kind.Tank) : galleryKind;
            if (galleryKind!=Kind.Base)
            {
                if(choice=="fall") { actor=Kind.Plane; target=galleryKind; }
                else
                {
                    actor=galleryKind;
                    target=choice=="person" ? (actor==Kind.Infantry ? Kind.Militia : Kind.Infantry)
                        : choice=="air" ? Kind.Plane : actor==Kind.Tank ? Kind.Artillery : Kind.Tank;
                }
            }
            Vector3 a = Pos(Stats.Cell(actor==Kind.Navy ? "a4" : target == Kind.Navy ? "b4" : "d5"));
            Vector3 b = Pos(Stats.Cell(actor==Kind.Navy ? "d5" : target == Kind.Navy ? "b7" : "g5"));
            views[1] = Piece(galleryNation, actor, null, .95f, 1);
            views[2] = Piece(galleryNation, target, null, .91f, 2);
            views[2].transform.position = b;
            views[2].transform.rotation = Quaternion.LookRotation(a-b);
            yield return Sequence(1, actor, a, b, false, 2, target, true, 0, true,
                actor==Kind.Plane && choice!="air");
            if (token != epoch) yield break;
            Destroy(views[1]);
            Destroy(views[2]);
            field.world.SetActive(false);
            field.studio.SetActive(true);
            model.SetActive(true);
            busy = false;
            Emit("gallery");
        }

        IEnumerator Sequence(int id, Kind actor, Vector3 from, Vector3 to, bool advance,
                             int victim, Kind target, bool removed, int counter, bool demo,
                             bool sortie=false, bool lostAfterDrop=false)
        {
            int token = epoch;
            bool hit = victim != 0;
            bool zoom = demo || (options.cinema && (removed || counter != 0 || lostAfterDrop));
            bool human = Person(target), jet = actor == Kind.Plane;
            bool projectile = jet || actor == Kind.Guard || actor == Kind.Missile;
            var g = views[id];
            var other = views[victim];
            if(jet && !demo) FlightTrim(g,false);
            bool stride = Person(actor) && Run(g, "Idle");
            bool acting = hit && stride && carryFx[id] && castFx[id];
            bool fleet = hit && !stride && engines[id].body;
            bool toss = acting && !human;
            Vector3 release=Vector3.zero;
            bool released=false;
            if (stride) g.GetComponentInChildren<Animation>().Stop();
            if (hit && human && removed) other.GetComponentInChildren<Animation>()?.Stop();
            Vector3 dir = (to - from).normalized;
            bool soaring=jet && !demo && S.monsoon && advance;
            Vector3 rise = Vector3.up * (soaring ? 1.45f : jet ? .65f : 0);
            Vector3 launch = from + rise + dir * .19f;
            Vector3 end = to + Vector3.up * (human ? .44f : .25f);
            var orientation = Quaternion.LookRotation(dir);
            var rest = hit ? other.transform.rotation : Quaternion.identity;
            Level(id, 0);
            if (hit) Level(victim, 0);
            bool swim=!demo && advance && actor==Kind.Infantry && S.modern && S.tactical &&
                (from.x<=-3 || to.x<=-3 || from.z*to.z<0 || Stats.Water(S.units[id].pos));
            bool river=!demo && advance && !jet && (swim || from.z*to.z<0);
            bool bridge=river && Mathf.Abs(from.x-to.x)<.02f && (Mathf.Abs(from.x)<.02f || Mathf.Abs(from.x-2)<.02f);
            float time = 0;
            float duration = demo ? 3.55f : zoom ? 2.92f : hit ? 1.18f : stride ? .98f : .64f;
            if(sortie && !demo) duration=zoom ? 3.12f : 2.05f;
            if(river) duration+=.59f;
            float span=Vector3.Distance(from,to);
            bool natural=field.detail>0 && !hit && !jet && actor!=Kind.Navy;
            if(natural) duration+=Mathf.Min(1.05f,Mathf.Max(0,span-1)*(stride?.48f:.31f));
            var initial = demo ? orientation : g.transform.rotation;
            bool cinematic=zoom && (acting || fleet);
            float clock=0;
            bool fired = false, struck = false, answered = false;
            Vector3 bombStart=sortie ? Sortie(from,to,DropTime)-Vector3.up*.03f : Vector3.zero;
            Vector3 counterHit=sortie ? Sortie(from,to,CounterTime) : launch;
            if(sortie) Sound(actor,1);
            while (time < 1 && !skip)
            {
                if (epoch != token) yield break;
                if (pause) { yield return null; continue; }
                clock = Mathf.Min(1, clock + Time.deltaTime * (demo ? 1 : options.speed) / duration);
                // Ease through the reaction without shifting the initial sound or impact cues.
                float x=Mathf.Clamp01((clock-.43f)/.57f);
                time=cinematic ? clock-.044f*Mathf.Pow(Mathf.Sin(x*Mathf.PI),2)*Mathf.Sin(x*Mathf.PI*2) : clock;
                float progress = Mathf.SmoothStep(0,1,time);
                float travel = Mathf.SmoothStep(0,1,(time-.77f)/.23f);
                float lift = Mathf.SmoothStep(0,1,time/.21f);
                float age = (time-ImpactTime)/.54f;
                var held = Vector3.Lerp(from,launch,lift);
                if (hit)
                    g.transform.position = Vector3.Lerp(held, advance ? to : from,travel);
                else
                    g.transform.position = Vector3.Lerp(from,to,progress) + rise * Mathf.Sin(progress * Mathf.PI);
                g.transform.rotation = Quaternion.Slerp(initial,orientation,Ease(time,0,.175f)) * Quaternion.Euler(0,0,jet ? Mathf.Sin(time * 6.28f)*14 : 0);
                if(natural) {
                    float arc=Mathf.Sin(progress*Mathf.PI);
                    float phase=progress*span*(stride?1.94f:1.17f)*Mathf.PI*2;
                    var at=g.transform.position;
                    if(!river && !demo) {
                        int col=Mathf.Clamp(Mathf.RoundToInt(at.x+5),0,10);
                        int row=Mathf.Clamp(Mathf.RoundToInt(at.z+5.5f),0,11);
                        var cell=Pos(col+11*row);
                        float d=new Vector2(at.x-cell.x,at.z-cell.z).magnitude;
                        at.y=Mathf.Lerp(cell.y,.055f,Mathf.SmoothStep(0,1,(d-.29f)/.31f));
                    }
                    if(!stride) at.y+=arc*.014f*(.5f+.5f*Mathf.Sin(phase));
                    g.transform.position=at;
                    float incline=Mathf.Atan2(to.y-from.y,Mathf.Max(.01f,span))*Mathf.Rad2Deg;
                    g.transform.rotation*=Quaternion.Euler(arc*(-incline+(stride?2.2f:1.7f*Mathf.Cos(phase))),0,
                        arc*(stride?.8f:1.36f)*Mathf.Sin(phase));
                }
                if(soaring && hit && time>.77f)
                    g.transform.position+=Vector3.up*(.64f*Mathf.Sin(travel*Mathf.PI));
                if(river)
                {
                    float dip=swim && !bridge ? 3.7f*Mathf.Sin(Mathf.PI*progress) : Mathf.Clamp01(1-Mathf.Abs(g.transform.position.z)*1.8f);
                    g.transform.position+=Vector3.up*(dip*(bridge?.11f:-.088f));
                    g.transform.rotation*=Quaternion.Euler(dip*6*Mathf.Sin(time*9),0,dip*4*Mathf.Cos(time*11));
                }
                if (fleet)
                {
                    float pulse=Mathf.Clamp01((time-.21f)*7);
                    float bounce=Mathf.Sin(Mathf.PI*pulse)*(1-pulse);
                    if (actor==Kind.Tank || actor==Kind.Artillery)
                    {
                        g.transform.position-=dir*bounce*(actor==Kind.Artillery ? .19f : .128f);
                        g.transform.rotation*=Quaternion.Euler(-bounce*(actor==Kind.Artillery ? 15 : 8),0,0);
                    }
                    if (actor==Kind.Navy)
                        g.transform.rotation*=Quaternion.Euler(0,0,Mathf.Sin(24*time)*6*Mathf.Sin(time*Mathf.PI));
                    if (jet && !sortie)
                        g.transform.position+=Vector3.up*(.26f*Mathf.Sin(time*Mathf.PI))+dir*(.29f*Mathf.Sin(time*2*Mathf.PI));
                }
                if(sortie) FlySortie(g.transform,from,to,initial,time);
                if (acting && (!advance || time < .77f))
                    Pose(g,toss ? "Lob" : "Burst",Mathf.Clamp01(time/.77f));
                else if (stride && hit && (!advance || time < .77f))
                    Pose(g, "Idle", time*.25f);
                else if (stride)
                    Pose(g, "Travel", (Vector3.Distance(from,to)*(hit ? travel : progress)*1.94f) % 1,
                        "Idle",Mathf.Min(Ease(time,hit?.77f:0,hit?.835f:.15f),1-Ease(time,.91f,1)));
                else if (!engines[id].body)
                    Pose(g, "Travel", (time * duration * 1.7f) % 1);
                if (zoom)
                {
                    float w = demo ? 1 : Mathf.SmoothStep(0,1,Mathf.Min(time,1-time)*6);
                    float approach = Mathf.SmoothStep(0,1,(time-.29f)/.31f);
                    if (acting || fleet) approach=Mathf.SmoothStep(0,1,(time-.36f)/.28f);
                    if (counter != 0) approach *= .21f;
                    float dist = Mathf.Lerp(2.38f+Vector3.Distance(from,to)*.91f,2.41f,approach);
                    Vector3 frameTarget = Vector3.Lerp((to+from)*.5f,to,approach)+Vector3.up*(.53f-.2f*approach);
                    if (acting && (demo || Vector3.Distance(from,to)>1.5f))
                    {
                        float reveal=Mathf.SmoothStep(0,1,(time-.165f)/.155f);
                        frameTarget=Vector3.Lerp(from+dir*.24f+Vector3.up*.59f,frameTarget,reveal);
                        dist=Mathf.Lerp(2.14f,dist,reveal);
                    }
                    if(sortie) {
                        float follow=lostAfterDrop ? 0 : Ease(time,.56f,.97f);
                        frameTarget=Vector3.Lerp((from+to)*.5f,to,approach*.6f*(1-follow))
                            +Vector3.up*.78f;
                        dist=Mathf.Max(3.6f,span*1.04f+2.17f)-approach*(1-follow)*.58f;
                    }
                    var focus = Vector3.Lerp(field.focus,frameTarget,w);
                    if (options.shake && age>0 && age<.19f && !human && removed)
                        focus += UnityEngine.Random.insideUnitSphere*.031f*(1-age/.19f);
                    float yaw = Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg-68+time*21;
                    if(cinematic)
                    {
                        float look=Ease(time,.24f,.63f);
                        yaw+=-9+13*look;
                        float dolly=Ease(time,.02f,.29f)*(1-Ease(time,.38f,.62f));
                        dist*=1-.105f*dolly;
                        frameTarget+=dir*(.082f*dolly);
                    }
                    field.Aim(focus, Mathf.LerpAngle(field.yaw,yaw,w), Mathf.Lerp(field.pitch,(cinematic ? 16+14*approach : 26+4*approach),w), Mathf.Lerp(field.distance,dist,w));
                }
                effects.StartFrame(options.quality);
                if(options.fx && natural && stride && !river && !demo) effects.Footfall(g.transform.position,dir,span*progress*1.94f,progress,field.detail,S.weather==2||S.weather==3);
                if(soaring) effects.Flight(g.transform.position,-dir,Mathf.Sin(time*Mathf.PI));
                if (river) effects.Crossing(g.transform.position,dir,time,bridge);
                if (!fired && (!hit || time >= (sortie ? DropTime : acting ? (toss ? .278f : .255f) : .18f)))
                {
                    Sound(actor, hit ? 2 : 1);
                    fired = true;
                }
                if (!hit)
                    effects.Wake(g.transform.position,dir,actor,time);
                else
                {
                    if (sortie)
                    {
                        if(g.activeSelf) effects.Flight(g.transform.position,-g.transform.forward,Mathf.Sin(time*Mathf.PI));
                        effects.Bomb(bombStart,end,(time-DropTime)/(ImpactTime-DropTime));
                    }
                    else if (acting)
                    {
                        if (toss)
                        {
                            if (!released)
                            {
                                release=castFx[id].position;
                                if (time>=.278f) released=true;
                                else if (time>.102f) effects.Toss(release,end,0);
                            }
                            if (released) effects.Toss(release,end,(time-.278f)/.152f);
                        }
                        else effects.Burst(carryFx[id].position,to+Vector3.up*.58f,time);
                    }
                    else if (Person(actor)) effects.Burst(g.transform.position+Vector3.up*.54f+dir*.18f,end,time);
                    else if (fleet || actor==Kind.Tank || actor==Kind.Artillery)
                    {
                        float h=actor==Kind.Artillery?.51f:actor==Kind.Guard||actor==Kind.Missile?.45f:.28f;
                        if (!released)
                        {
                            release=g.transform.position+Vector3.up*h+dir*(actor==Kind.Tank?.44f:.21f);
                            if (time>=.18f) released=true;
                        }
                        effects.VehicleAction(release,end,actor,time);
                    }
                    else if (projectile) effects.Launch(launch+Vector3.up*.28f,end,actor,(time-.18f)/.25f);
                    if (counter != 0)
                    {
                        var guard = game.frames[frame-1].units[counter];
                        effects.Launch(Pos(guard.pos)+Vector3.up*.27f,counterHit+Vector3.up*.2f,guard.k,(time-.31f)/.24f);
                    }
                    if (counter!=0 || lostAfterDrop)
                    {
                        if (time >= CounterTime)
                        {
                            if (!answered) Sound(actor,4);
                            answered = true;
                            g.SetActive(false);
                            effects.Impact(counterHit,(time-CounterTime)/.45f,true,false,false);
                            effects.Debris(counterHit,actor,(time-CounterTime)/.45f);
                        }
                    }
                    if (age >= 0)
                    {
                        if (!struck) Sound(target,removed ? 4 : 3);
                        struck = true;
                        if (!removed)
                            other.transform.rotation = Quaternion.AngleAxis(11*Mathf.Sin(age*14)*Mathf.Exp(-age*5),Vector3.Cross(Vector3.up,dir))*rest;
                        else if (human)
                        {
                            Pose(other,"Fall",age*1.4f);
                            // The demo has terrain but no raised playing base.
                            if (demo) other.transform.position = to - Vector3.up * (.049f * Mathf.SmoothStep(0,1,age*2));
                        }
                        else if (age > .08f)
                            other.SetActive(false);
                        if (removed && engines[victim].body) effects.Debris(to,target,age);
                        effects.Impact(to,age,removed && !human,human,target==Kind.Navy);
                    }
                }
                if(options.fx) effects.Show(); else effects.Hide();
                yield return null;
            }
            effects.Hide();
            if(jet && !demo && g.activeSelf) FlightTrim(g,true);
            if (!demo && !skip && g.activeSelf && field.detail>0) {
                var beforeTurn=g.transform.rotation;
                var restTurn=BoardFacing(S.units[id].side);
                float durationTurn=Mathf.Lerp(.075f,.285f,Quaternion.Angle(beforeTurn,restTurn)/180);
                for(float t=0;t<1 && !skip;) {
                    if(epoch!=token)yield break;
                    if(pause){yield return null;continue;}
                    t=Mathf.Min(1,t+Time.deltaTime*options.speed/durationTurn);
                    g.transform.rotation=Quaternion.Slerp(beforeTurn,restTurn,t*t*(3-2*t));
                    if(stride) Pose(g,"Idle",Mathf.Repeat(t*.051f,1));
                    yield return null;
                }
            }
            if (g.activeSelf && !engines[id].body) Pose(g,stride?"Idle":"Travel",0);
        }

        IEnumerator Rally(Move move,Unit actor,int nation)
        {
            int token=epoch;
            var model=views[move.id];
            var origin=Pos(actor.pos);
            var facing=actor.side==0?Vector3.forward:Vector3.back;
            var heading=Pos(move.to)-origin;
            heading.y=0;
            if(heading.sqrMagnitude>.01f) facing=heading.normalized;
            // A rider still belongs to its carrier until disembarkation begins.
            bool animate=model && actor.carrier==0;
            var start=animate?model.transform.localPosition:Vector3.zero;
            var rot=animate?model.transform.localRotation:Quaternion.identity;
            for(float t=0;t<1 && !skip;) {
                if(epoch!=token)yield break;
                if(pause){yield return null;continue;}
                t=Mathf.Min(1,t+Time.deltaTime*options.speed/.88f);
                float phase=Mathf.Sin(t*Mathf.PI);
                if(animate) {
                    if(Person(actor.k)) {
                        if(nation==6 || nation==9) {
                            Pose(model,"Travel",t);
                            model.transform.localPosition=start+facing*(.074f*phase);
                            model.transform.localRotation=rot*Quaternion.Euler(phase*(nation==9?16:9),0,0);
                        } else Pose(model,"Signal",t);
                    }
                    else if(actor.k==Kind.Navy) {
                        model.transform.localPosition=start+Vector3.up*(.026f*phase);
                        model.transform.localRotation=rot*Quaternion.Euler(-3*phase,0,4*phase*Mathf.Sin(6*t));
                    }
                    else if(actor.k==Kind.Missile || actor.k==Kind.Guard && nation==3) {
                        float sweep=actor.k==Kind.Guard?20:8;
                        model.transform.localRotation=rot*Quaternion.Euler(-phase*(nation==10?8:4),sweep*phase*Mathf.Sin(6*t),0);
                    }
                    else if(actor.k==Kind.Artillery || nation==9) {
                        float recoil=Mathf.Exp(-Mathf.Pow((t-.58f)*11,2));
                        model.transform.localPosition=start+Vector3.up*(.025f*recoil);
                        model.transform.localRotation=rot*Quaternion.Euler(4*recoil-3*phase,0,0);
                    }
                    else {
                        bool jet=actor.k==Kind.Plane;
                        model.transform.localPosition=start+Vector3.up*(jet?.19f:.015f)*phase;
                        model.transform.localRotation=rot*Quaternion.Euler(-phase*(jet?12:4),0,jet?phase*15:0);
                    }
                }
                if(options.fx) {
                    effects.StartFrame(options.quality);
                    effects.Rally(origin,facing,nation,move.skill,t);
                    effects.Show();
                }
                yield return null;
            }
            if(animate && model) {
                model.transform.localPosition=start;
                model.transform.localRotation=rot;
                if(Person(actor.k)) Pose(model,"Idle",0);
            }
            effects.Hide();
        }
        IEnumerator SiteWork(Move m)
        {
            int token=epoch;
            var actor=views[m.id];
            var site=Pos(m.to);
            bool breaking=m.op==Order.Demolish;
            if(!actor) yield break;
            var start=actor.transform.rotation;
            var direction=site-actor.transform.position;
            direction.y=0;
            Sound(S.units[m.id].k,breaking?2:1);
            bool changed=false;
            for(float t=0;t<1&&!skip;) {
                if(token!=epoch) yield break;
                if(pause) {yield return null;continue;}
                t=Mathf.Min(1,t+Time.deltaTime*options.speed/1.12f);
                float work=Mathf.Sin(t*Mathf.PI);
                actor.transform.rotation=Quaternion.Slerp(start,Quaternion.LookRotation(direction),Mathf.Clamp01(work*4))*
                    Quaternion.Euler(work*(9+6*Mathf.Sin(15*t)),0,0);
                if(Person(S.units[m.id].k)) Pose(actor,"Signal",t);
                if(!changed && t>.52f) { changed=true;field.Refresh(S.View(Viewer)); }
                effects.StartFrame(options.quality);
                if(t>.24f) {
                    effects.Impact(site,(t-.24f)/.76f,false,false,State.Span(m.to));
                    if(breaking) effects.Debris(site,Kind.Base,(t-.24f)/.76f);
                }
                if(options.fx) effects.Show();
                yield return null;
            }
            effects.Hide();
            if(actor) actor.transform.rotation=start;
        }
        IEnumerator Act(Move m, Seat seat=null)
        {
            busy = true;
            skip = false;
            int token = epoch;
            int lesson=game.data.lesson;
            if (lesson >= 0 && !Study.IsCombination(lesson) && !m.Same(goal) &&
                !(lesson >= 8 && lesson<Study.FieldStart && game.rules.Preview(S, m).result == Result.Red))
            {
                Emit("retry");
                busy = false;
                yield break;
            }
            ClearMarks();
            selected = 0;
            choices.Clear();
            var before = S;
            int observer=Viewer;
            if(seat==null) game.Play(m);
            else { game.frames.Add(seat.view); serverFrame=seat.count; }
            frame++;
            if (Study.IsCombination(lesson)) {
                if(S.side!=0 && S.result==Result.Playing) S.result=Result.Blue;
                goal=Study.Guide(S,lesson,game.rules);
            } else if (lesson >= 0) S.result = Result.Red;
            Emit("animate");
            if (seat==null && game.data.lesson < 0)
                Dispatch(JsonUtility.ToJson(new Info { type = "save", data = game.data }));
            m=Game.Rules.BoardRules.Resolve(before,m);
            bool shown=m.op!=Order.End && !before.HiddenFrom(observer,before.units[m.id]) &&
                !S.HiddenFrom(observer,S.units[m.id]);
            if(m.skill!=0) {
                int nation=before.Nation(before.side);
                Emit("doctrine",nation+","+m.skill+","+before.side);
                if(shown) {
                    yield return Rally(m,before.units[m.id],nation);
                    if(epoch!=token) yield break;
                } else yield return new WaitForSeconds(.7f/options.speed);
            }
            if(shown && m.op==Order.Watch) {
                Sound(before.units[m.id].k,0);
            }
            else if(shown && m.op>=Order.Sandbags && before.Visible(observer,m.to)) {
                yield return SiteWork(m);
                if(epoch!=token) yield break;
            }
            else if (shown && m.op<Order.Sandbags && !(S.advanced && m.op==Order.Move && before.board[m.to]!=0) &&
                !(S.frontier && m.op==Order.Move && S.units[m.id].pos!=m.to) &&
                !(S.frontier && before.side!=observer && !before.Visible(observer,m.to)))
            {
                var a = before.units[m.id];
                int victim = before.board[m.to];
                bool hit = m.op == Order.Capture || m.op == Order.Stay;
                var g = views[m.id];
                if (!g)
                {
                    g = views[m.id] = Piece(a.side == 0 ? game.data.red : game.data.blue, a.k, null, .82f, m.id);
                }
                bool join=m.op==Order.Join && engines[victim].body && Transport(before.units[victim].k);
                bool leave=aboard[a.id];
                var start=Pos(a.pos);
                if(join)
                {
                    yield return Transfer(victim,a.id,a.k,start,false,false);
                    if(epoch!=token) yield break;
                }
                else
                {
                    if(leave)
                    {
                        yield return Transfer(a.carrier,a.id,a.k,Pos(m.to),true,false);
                        if(epoch!=token) yield break;
                        start=g.transform.position;
                    }
                    if (m.op == Order.Intercept)
                        yield return Downed(before,m,start);
                    else
                    {
                        bool sortie=a.k==Kind.Plane && m.op==Order.Stay;
                        bool lost=hit && a.k==Kind.Plane && !S.units[a.id].Alive && S.reacted!=a.id;
                        int counter=lost ? Game.Rules.BoardRules.Protector(before,m.to,a.side) : 0;
                        if(counter>0 && before.HiddenFrom(observer,before.units[counter])) counter=0;
                        yield return Sequence(a.id, a.k, start, Pos(m.to), S.units[a.id].pos == m.to,
                            hit ? victim : 0, before.units[victim].k, hit && !S.units[victim].Alive, counter, false,
                            sortie, sortie && lost);
                    }
                    if (epoch != token) yield break;
                    if(leave) { Destroy(g); views[m.id]=null; }
                }
            }
            if(S.monsoon && S.reacted!=0 && S.reaction!=0 && !skip) {
                var v=S.View(observer);
                int w=v.reaction, j=v.reacted;
                if(w!=0 && j!=0 && before.units[w].Alive && views[w] && views[j] &&
                    !before.HiddenFrom(observer,before.units[w]) && shown) {
                    yield return Sequence(w,v.units[w].k,Pos(v.units[w].pos),Pos(S.units[j].pos),false,
                        j,before.units[j].k,!S.units[j].Alive,0,false);
                    if(epoch!=token) yield break;
                }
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
                if(S.frontier) search.Routes.Add(f.View(S.side).PositionKey()); else search.Seen.Add(f.View(S.side).Key());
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
                    Application.targetFrameRate=options.fps==30 ? 30 : 60;
                    Shader.SetGlobalFloat("_QuietWater",options.water ? 0 : 1);
                    if(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset urp)
                    {
                        urp.renderScale=Mathf.Clamp(options.resolution,.6f,1);
                        urp.msaaSampleCount=options.quality==0 ? 1 : options.quality==1 ? 2 : 4;
                        urp.shadowDistance=options.quality==2 ? 37 : 25;
                        urp.shadowCascadeCount=options.quality==2 ? 2 : 1;
                        urp.cascade2Split=.5f;
                    }
                    RenderSettings.sun.shadows = !options.shadows || options.quality == 0 ? LightShadows.None : options.quality == 1 ? LightShadows.Hard : LightShadows.Soft;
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
                if(cmd=="seat") {
                    var seat=JsonUtility.FromJson<Seat>(arg);
                    if(!remote || mode!=1 || game.data.seed!=seat.record.seed)
                        StartCoroutine(Begin(seat.record,false,seat));
                    else if(seat.count==serverFrame+1 && seat.order.id>0 && S.units[seat.order.id].Alive) {
                        var lastVisible=S; game.frames.Clear(); game.frames.Add(lastVisible);
                        frame=0;
                        StartCoroutine(Act(seat.order,seat));
                    }
                    else { SetSeat(seat); Draw(); Notify(); }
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
                if (cmd == "demo" && mode == 2 && !busy)
                {
                    if((arg=="pontoon" && galleryKind==Kind.Engineer) || (arg=="shelter" && galleryKind==Kind.Base) ||
                       (Transport(galleryKind) &&
                       (arg=="troop" || galleryKind!=Kind.Tank && arg=="armor" ||
                        galleryKind==Kind.Plane && arg=="lift" ||
                        galleryKind==Kind.Navy && (arg=="wing" || arg=="wingtank" || arg=="wingtroop"))))
                        StartCoroutine(ExhibitCargo(arg));
                    else StartCoroutine(Demonstrate(arg));
                    return;
                }
                if (cmd == "undo")
                {
                    Undo();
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
                if (mode == 2 && !busy)
                {
                    if (bankTime>=0 && (cmd=="drag" || cmd=="inspect" || cmd=="zoom")) ResetStudio();
                    if (cmd=="fly" && galleryKind==Kind.Plane)
                    {
                        ResetStudio();
                        revolving=false;
                        spin=62;
                        bankTime=0;
                    }
                    if (cmd == "reset") ResetStudio();
                    if (cmd == "hero") Decorate(model,galleryKind,2,arg=="1",false);
                    if (cmd == "spin") revolving = !revolving;
                    bool portrait = Person(galleryKind);
                    if (portrait && cmd == "idle")
                    {
                        if (handFocus) ResetStudio();
                        Run(model,"Idle");
                    }
                    if (portrait && cmd == "signal")
                    {
                        handFocus = null;
                        spin = 166;
                        revolving = false;
                        studioDistance = 2.06f;
                        studioPitch = 7;
                        Run(model, "Signal");
                    }
                    if (portrait && cmd == "hands")
                    {
                        spin = 112;
                        studioPitch = 14;
                        studioDistance = .91f;
                        revolving = false;
                        model.transform.rotation = Quaternion.Euler(0, spin, 0);
                        handFocus = null;
                        foreach (var joint in model.GetComponentsInChildren<Transform>(true))
                            if ((joint.name == "WristL" || joint.name == "WristR") &&
                                (!handFocus || joint.position.z < handFocus.position.z))
                                handFocus = joint;
                        Run(model, "Idle");
                    }
                    if (portrait && cmd == "walk")
                    {
                        handFocus = null;
                        studioDistance = 4.05f;
                        studioPitch = 9;
                        revolving = false;
                        Run(model,"Travel");
                    }
                    if (cmd == "zoom") studioDistance = Mathf.Clamp(studioDistance + F(0) * .32f,portrait ? .69f : 1.65f,6);
                    if (cmd == "inspect")
                    {
                        revolving = false;
                        handFocus = null;
                        if (portrait) Run(model,"Idle");
                        else if (!engines[0].body)
                        {
                            model.GetComponentInChildren<Animation>()?.Stop();
                            Pose(model,"Travel",0);
                        }
                        spin = F(0);
                        studioPitch = F(1);
                        studioDistance = Mathf.Clamp(F(2),portrait ? .69f : 1.65f,6);
                    }
                }
                if (cmd == "drag")
                {
                    if (mode == 2)
                    {
                        revolving = false;
                        spin += F(0);
                        studioPitch = Mathf.Clamp(studioPitch + F(1), 3, 82);
                    }
                    else
                    {
                        field.yaw += F(0)*options.sensitivity;
                        field.pitch = Mathf.Clamp(field.pitch + F(1)*options.sensitivity, 27, 86);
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
                    float speed = Mathf.Clamp(field.distance*.52f, 3, 9);
                    field.Pan(Quaternion.Euler(0,field.yaw,0) * new Vector3(F(0),0,F(1)) * speed);
                    return;
                }
                if (cmd == "gesture")
                {
                    field.Gesture(F(0),F(1),F(2),F(3),F(4));
                    return;
                }
                if (cmd == "zoom")
                {
                    field.distance = Mathf.Clamp(field.distance + F(0), 4, 28);
                    return;
                }
                if(cmd=="pov" && mode==3 && S.frontier) {
                    replaySide=Mathf.Clamp(int.Parse(arg),-1,1);
                    Draw(); Notify(); return;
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
                        if (cell >= 0 && choices.Exists(m => m.skill==0 && m.to == cell))
                            Emit("target", cell.ToString());
                        else if(cell>=0 && S.View(Viewer).board[cell]!=0) Emit("pick",S.board[cell].ToString());
                        else Choose(0);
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
            if (!loading && !busy && field.detail!=options.quality) {
                bool switchSet=(field.detail==0)!=(options.quality==0);
                field.Detail(options.quality);
                if(mode==1 || mode==3) {
                    field.Landscape(S.View(Viewer));
                    if(switchSet) {
                        Clear();
                        Draw();
                    } else Marks();
                } else {
                    field.Landscape(null);
                    if(mode==2 && switchSet) {
                        StartCoroutine(Gallery(galleryNation,(int)galleryKind));
                        return;
                    }
                }
            }
            if (loading)
                return;
            if (mode == 0)
            {
                field.Aim(new Vector3(.3f, 0, -1), 27 + Mathf.Sin(Time.time * .063f) * 5, 35, 12);
                return;
            }
            if (mode == 2)
            {
                if (busy) return;
                if (bankTime >= 0 && model)
                {
                    // A single banked circuit confined to the gallery, never a board move.
                    bankTime+=Time.deltaTime;
                    float u=Mathf.Clamp01(bankTime/6.4f);
                    float theta=Mathf.SmoothStep(0,1,u)*Mathf.PI*2;
                    float arc=Mathf.Sin(u*Mathf.PI);
                    var yaw=Quaternion.Euler(0,spin,0);
                    var offset=yaw*new Vector3(1.62f*(1-Mathf.Cos(theta)),.59f*arc,1.62f*Mathf.Sin(theta));
                    model.transform.position=offset;
                    model.transform.rotation=yaw*Quaternion.Euler(-9*Mathf.Sin(theta),theta*Mathf.Rad2Deg,-37*arc);
                    float distance=studioDistance+2.65f*arc;
                    field.Aim(offset*.58f+new Vector3(-.15f*distance,.29f+.25f*arc,0),0,studioPitch-11*arc,distance);
                    if (u>=1) { bankTime=-1; model.transform.position=Vector3.zero; }
                    return;
                }
                if (revolving) spin += Time.deltaTime * 9;
                if (model)
                    model.transform.rotation = Quaternion.Euler(0, spin, 0);
                if (handFocus)
                {
                    field.Aim(handFocus.position + new Vector3(-studioDistance*.15f,-.058f,0),
                        0, studioPitch, studioDistance);
                    return;
                }
                float portrait = Mathf.Lerp(1.73f, 1.46f, Mathf.InverseLerp(.78f, 1.7f, studioDistance));
                float center = Person(galleryKind) ? Mathf.Lerp(portrait, .93f, Mathf.InverseLerp(1.7f, 3.8f, studioDistance)) :
                    galleryKind == Kind.Plane ? .29f : galleryKind == Kind.Base ? .88f : .46f;
                if(decks[0]) center=galleryKind==Kind.Plane ?  .66f : .54f;
                field.Aim(new Vector3(-studioDistance*.15f, center, 0), 0, studioPitch, studioDistance);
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
                // Keep full meshes near the focus or selected piece. Do not skin an
                // entire formation at portrait resolution when the camera zooms.
                float zoom = field.distance;
                bool picked = selected == u.id;
                int level = zoom < 8 ? 0 : zoom < 15 || picked ? 1 : 2;
                if (field.detail > 0)
                {
                    bool high = field.detail == 2;
                    Vector3 offset = views[u.id].transform.position - field.focus;
                    float radius2 = offset.x * offset.x + offset.z * offset.z;
                    // The outer band avoids visible switches at the focus boundary.
                    float inner = high ? 1.58f : 1.18f;
                    if (visibleLod[u.id] == 0) inner += .18f;
                    float outer = Mathf.Clamp(zoom * .73f, 2.65f, 8f);
                    if (picked || radius2 < inner * inner)
                        level = zoom < (high ? 8.3f : 5f) ? 0 : zoom < (high ? 15 : 12) || picked ? 1 : 2;
                    else
                        level = zoom < (high ? 15 : 12) && radius2 < outer * outer ? 1 : 2;
                }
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