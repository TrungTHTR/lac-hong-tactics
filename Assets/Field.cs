using System;
using UnityEngine;
using Game.Core;
using System.Collections.Generic;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Game.Presentation
{
    public partial class Field
    {
        public Camera cam;
        public Material skin, vietnam, uniform;
        public GameObject world, lines, cover, studio;
        public Vector3 focus = new Vector3(0, 0, .1f);
        public float yaw, pitch = 54, distance = 20;
        public bool grid;
        public static Vector3 Pos(int p) => new Vector3(p % 11 - 5, .055f + (p>=0 && p<132 ? rise[p] : 0), p / 11 - 5.5f);
        public Material Paint(Color color)
        {
            Material m = new Material(Resources.Load<Material>("Field"));
            m.color = color;
            m.SetFloat("_Smoothness", .18f);
            return m;
        }
        Dictionary<string, Material> paints = new Dictionary<string, Material>();
        public Material Paint(string hex)
        {
            if (!paints.TryGetValue(hex, out var m))
            {
                ColorUtility.TryParseHtmlString("#" + hex, out var c);
                paints[hex] = m = Paint(c);
            }
            return m;
        }
        public GameObject Part(Transform parent, PrimitiveType type, Vector3 position, Vector3 size, string color)
        {
            var o = GameObject.CreatePrimitive(type);
            o.transform.SetParent(parent, false);
            o.transform.localPosition = position;
            o.transform.localScale = size;
            UnityEngine.Object.Destroy(o.GetComponent<Collider>());
            o.GetComponent<Renderer>().sharedMaterial = Paint(color);
            return o;
        }
        void Box(GameObject parent, float x, float y, float z, float w, float h, float l, string color, float angle = 0)
        {
            Part(parent.transform, PrimitiveType.Cube, new Vector3(x, y, z), new Vector3(w, h, l), color).transform.localRotation = Quaternion.Euler(0, angle, 0);
        }
        void Batch(GameObject obj)
        {
            var parts = new Dictionary<Material, List<CombineInstance>>();
            foreach (var f in obj.GetComponentsInChildren<MeshFilter>())
            {
                var m = f.GetComponent<Renderer>().sharedMaterial;
                if (!parts.ContainsKey(m))
                    parts[m] = new List<CombineInstance>();
                parts[m].Add(new CombineInstance { mesh = f.sharedMesh, transform = f.transform.localToWorldMatrix });
                f.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(f.gameObject);
            }
            foreach (var entry in parts)
            {
                var g = new GameObject(entry.Key.name);
                g.transform.SetParent(obj.transform);
                Mesh mesh = new Mesh { indexFormat = IndexFormat.UInt32 };
                mesh.CombineMeshes(entry.Value.ToArray());
                g.AddComponent<MeshFilter>().sharedMesh = mesh;
                g.AddComponent<MeshRenderer>().sharedMaterial = entry.Key;
            }
        }
        public Field()
        {
            Random.InitState(1076);
            skin = Paint(Color.white);
            skin.mainTexture = Resources.Load<Texture2D>("Patina");
            skin.SetFloat("_Smoothness", .24f);
            vietnam = new Material(Resources.Load<Shader>("Brocade"));
            vietnam.mainTexture = Resources.Load<Texture2D>("DongSon");
            vietnam.SetTexture("_Weather", Resources.Load<Texture2D>("Weathering"));
            uniform = new Material(vietnam);
            uniform.SetFloat("_Vehicle", 0);
            world = new GameObject("Delta");
            for(int i=0;i<2;i++) {
                bridges[i]=new GameObject("Crossing");
                bridges[i].transform.SetParent(world.transform,false);
            }
            lines = new GameObject("Grid");
            cover = new GameObject("Cover");
            studio = new GameObject("Studio");
            cam = new GameObject("Eye").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(.045f, .091f, .112f);
            cam.fieldOfView = 43;
            cam.nearClipPlane = .045f;
            cam.farClipPlane = 70;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.72f, .81f, .89f);
            RenderSettings.ambientEquatorColor = new Color(.52f, .54f, .51f);
            RenderSettings.ambientGroundColor = new Color(.28f, .30f, .32f);
            var sun = new GameObject("Monsoon").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1, .9f, .72f);
            sun.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(47, 128, 0);
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .65f;
            sun.shadowBias = .05f;
            RenderSettings.sun = sun;
            var road=DeltaLandscape.Grain(this,"755135","bba679",1,4);
            road.SetTextureScale("_BaseMap",new Vector2(.5f,12));
            paints["b6a576"]=road;
            roadBed=new GameObject("Legacy cart tracks");
            for (int q = -1; q <= 1; q += 2)
            {

                Box(world, 7, -.17f, q * 9.16f, 20.3f, .28f, 17.79f, "938357");
                for (int i = 0; i < 95; i++)
                {
                    float z = q * (.46f + i * .102f), x = -3 + Random.Range(-.1f, .12f);
                    Box(world, x, -.073f, z, .38f, .139f, .17f, i % 3 == 0 ? "988859" : "807048", i * 28);
                }

                for (int i = 0; i < 2; i++)
                {
                    float x = 2 * i;
                    Box(roadBed, x, .005f, q * 7, .44f, .012f, 13.2f, "b6a576");
                    for (int j = -1; j <= 1; j += 2)
                        Box(roadBed, x + j * .132f, .014f, q * 7, .039f, .008f, 13.2f, "ad9565");
                    for (int j = 0; j < 7; j++)
                        Box(bridges[i], x, .023f, q * (.035f + j * .075f), .79f, .043f, .067f, j % 2 == 0 ? "936740" : "ad8156");
                    for (int j = -1; j <= 1; j += 2)
                    {
                        Box(bridges[i], x + j * .37f, .104f, q * .25f, .044f, .058f, .5f, "67442e");
                        Box(bridges[i], x + j * .37f, .08f, q * .34f, .073f, .29f, .081f, "523e2a");
                    }
                }
            }
            for (int x = -5; x <= 5; x++)
                Box(lines, x, .047f, 0, .012f, .003f, 11, "ded6a2");
            for (int y = 0; y < 12; y++)
                Box(lines, 0, .047f, y - 5.5f, 10, .003f, .012f, "ded6a2");
            for (int p = 0; p < 132; p++)
            {
                var v = Pos(p);
                int c = Stats.Cover(p);
                if (c > 0)
                for (int j = 0; j < c; j++)
                    Box(cover, v.x + .33f, .093f + j * .083f, v.z, .125f, .09f, .56f, "675e41", 2);
            }
            foreach(var bridge in bridges) bridge.transform.SetParent(null);
            Batch(world);
            Batch(roadBed);
            roadBed.transform.SetParent(world.transform,false);
            foreach(var bridge in bridges) { Batch(bridge); bridge.transform.SetParent(world.transform,false); }
            new DeltaLandscape(this);
            Batch(lines);
            Batch(cover);
            Part(studio.transform, PrimitiveType.Cylinder, new Vector3(0, -.21f, 0), new Vector3(3, .19f, 3), "19303a");
            Part(studio.transform, PrimitiveType.Cylinder, new Vector3(0, -.021f, 0), new Vector3(2.95f, .008f, 2.95f), "c7a458");
            Part(studio.transform, PrimitiveType.Cylinder, new Vector3(0, -.012f, 0), new Vector3(2.9f, .012f, 2.9f), "27424a");
        }
        public void Aim(Vector3 target, float angle, float tilt, float dist)
        {
            cam.backgroundColor = studio.activeSelf ? new Color(.045f,.091f,.112f) : new Color(.69f,.81f,.85f);
            cam.transform.rotation = Quaternion.Euler(tilt, angle, 0);
            cam.transform.position = target - cam.transform.forward * dist;
        }
        // Intersect the gesture with the board plane, even between rendered frames.
        Vector3 PlaneOffset(float x, float y)
        {
            float span = 2 * Mathf.Tan(cam.fieldOfView * Mathf.Deg2Rad * .5f);
            var ray = Quaternion.Euler(pitch, yaw, 0) *
                new Vector3((x-.5f)*span*cam.aspect, (.5f-y)*span, 1);
            var offset = ray * (Mathf.Sin(pitch*Mathf.Deg2Rad)*distance/Mathf.Max(.05f,-ray.y))
                         - Quaternion.Euler(pitch,yaw,0)*Vector3.forward*distance;
            offset.y = 0;
            return offset;
        }
        public void Pan(Vector3 offset)
        {
            focus += offset;
            focus.x = Mathf.Clamp(focus.x,-5,5);
            focus.z = Mathf.Clamp(focus.z,-5.5f,5.5f);
        }
        public void Gesture(float x, float y, float nextX, float nextY, float ratio)
        {
            var anchor = PlaneOffset(x,y);
            distance = Mathf.Clamp(distance*ratio,4,28);
            Pan(anchor - PlaneOffset(nextX,nextY));
        }
        public int Pick(float x, float y)
        {
            var ray = cam.ViewportPointToRay(new Vector3(x, y, 0));
            if (!new Plane(Vector3.up, -.055f).Raycast(ray, out float d))
                return -1;
            var v = ray.GetPoint(d);
            int a = Mathf.RoundToInt(v.x + 5), b = Mathf.RoundToInt(v.z + 5.5f);
            return a >= 0 && a < 11 && b >= 0 && b < 12 ? a + b * 11 : -1;
        }
    }
}