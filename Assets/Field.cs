using System;
using UnityEngine;
using Game.Core;
using System.Collections.Generic;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Game.Presentation
{
    public class Field
    {
        public Camera cam;
        public Material skin;
        public GameObject world, lines, cover, studio;
        public Vector3 focus = new Vector3(0, 0, .1f);
        public float yaw, pitch = 54, distance = 20;
        public bool grid;
        public static Vector3 Pos(int p) => new Vector3(p % 11 - 5, .055f, p / 11 - 5.5f);
        public Material Paint(Color color)
        {
            Material m = new Material(Resources.Load<Material>("Field"));
            m.color = color;
            m.SetFloat("_Smoothness", .18f);
            return m;
        }
        Dictionary<string, Material> paints = new Dictionary<string, Material>();
        Material Paint(string hex)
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
            world = new GameObject("Delta");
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
            Box(world, 0, -.48f, 0, 55, .78f, 50, "28737c");
            for (int q = -1; q <= 1; q += 2)
            {
                Box(world, 7, -.38f, q * 9.2f, 20, .76f, 17.69f, "849558");
                Box(world, 7, -.17f, q * 9.16f, 20.3f, .28f, 17.79f, "b8a576");
                for (int i = 0; i < 95; i++)
                {
                    float z = q * (.46f + i * .102f), x = -3 + Random.Range(-.1f, .12f);
                    Box(world, x, -.073f, z, .38f, .139f, .17f, i % 3 == 0 ? "bdad77" : "aba36b", i * 28);
                }
                for (int i = 0; i < 13; i++)
                    Box(world, -2.9f + i * .72f, -.066f, q * .318f, .89f, .091f, .22f, "d1b383", Random.Range(-6, 6));
                for (int i = 0; i < 2; i++)
                {
                    float x = 2 * i;
                    Box(world, x, .005f, q * 7, .44f, .012f, 13.2f, "b6a576");
                    for (int j = -1; j <= 1; j += 2)
                        Box(world, x + j * .132f, .014f, q * 7, .039f, .008f, 13.2f, "c9b283");
                    for (int j = 0; j < 7; j++)
                        Box(world, x, .023f, q * (.035f + j * .075f), .79f, .043f, .067f, j % 2 == 0 ? "936740" : "ad8156");
                    for (int j = -1; j <= 1; j += 2)
                    {
                        Box(world, x + j * .37f, .104f, q * .25f, .044f, .058f, .5f, "67442e");
                        Box(world, x + j * .37f, .08f, q * .34f, .073f, .29f, .081f, "523e2a");
                    }
                }
            }
            for (int i = 0; i < 340; i++)
            {
                float x = Random.Range(-12f, 11f), z = Random.Range(-10f, 10f);
                if (x < -3.35f || Mathf.Abs(z) < .245f)
                    Box(world, x, -.084f, z, Random.Range(.09f, .72f), .012f, .017f, i % 4 == 0 ? "73b2a7" : "448e92");
            }
            for (int i = 0; i < 1350; i++)
            {
                float x = Random.Range(-2.9f, 10f), z = Random.Range(-11f, 11f);
                if (Mathf.Abs(z) < .53f || Mathf.Abs(x) < .28f || Mathf.Abs(x - 2) < .28f)
                    continue;
                bool edge = x > 5.8f || Mathf.Abs(z) > 6.2f;
                if (edge && i % 3 == 0)
                {
                    float h = Random.Range(.39f, 1.32f);
                    Box(world, x, h * .45f, z, .085f, h, .085f, "56452f");
                    for (int j = 0; j < 7; j++)
                    {
                        var f = Part(world.transform, PrimitiveType.Cube, new Vector3(x, h, z), new Vector3(.128f, .048f, .7f * h), j % 3 == 0 ? "668038" : "315b3e");
                        f.transform.rotation = Quaternion.Euler(Random.Range(7, 46), 51 * j, 0);
                        f.transform.position += f.transform.forward * .29f * h;
                    }
                }
                else
                {
                    float w = Random.Range(.024f, .13f);
                    Box(world, x, .007f, z, w, Random.Range(.016f, .042f), w * .52f, i % 3 == 0 ? "9ea95b" : "6b8544", i * 55);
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
            Batch(world);
            Batch(lines);
            Batch(cover);
            Part(studio.transform, PrimitiveType.Cylinder, new Vector3(0, -.21f, 0), new Vector3(3, .19f, 3), "19303a");
            Part(studio.transform, PrimitiveType.Cylinder, new Vector3(0, -.021f, 0), new Vector3(2.95f, .008f, 2.95f), "c7a458");
            Part(studio.transform, PrimitiveType.Cylinder, new Vector3(0, -.012f, 0), new Vector3(2.9f, .012f, 2.9f), "27424a");
        }
        public void Aim(Vector3 target, float angle, float tilt, float dist)
        {
            cam.transform.rotation = Quaternion.Euler(tilt, angle, 0);
            cam.transform.position = target - cam.transform.forward * dist;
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
