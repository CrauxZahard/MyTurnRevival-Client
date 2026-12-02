// REVIVAL: a small player for the login screen's Spine skeleton "KV" (Spine 4.0.22 JSON + libgdx atlas), in place of
// spine-unity's SkeletonAnimation, which the port does not ship (licence). KV is the game's only Spine use, so this plays
// exactly what KV.json contains and follows spine-csharp/spine-unity 4.0 where it matters:
//   - bones: setup pose, parent transforms, inherit modes "normal", "noScale" (and "noScaleOrReflection");
//   - slots in setup draw order, setup colour, blend "normal" and "additive" (PMA vertex colours: additive = alpha 0);
//   - default skin, region and mesh attachments (meshes weighted and unweighted), single-page atlas, regions rotated 90;
//   - one animation (the prefab's `_animationName`), looped or clamped, with timelines bone rotate/translate/scale/shear,
//     slot rgba and deform; curves linear, "stepped" and Spine 4.0 beziers (4 values per channel, sampled at 10 steps
//     like CurveTimeline.SetBezier);
//   - the mesh like spine-unity's MeshGenerator: skeleton units = JSON units * scale (KV_SkeletonData.asset: 0.01), z =
//     draw index * zSpacing, PMA vertex colours (Color32), one submesh with the atlas material ("Spine/Skeleton":
//     Blend One OneMinusSrcAlpha, texture * vertex colour);
//   - children with a KvBoneFollower get their bone's local pose each frame (SkeletonUtilityBone, follow mode).
// Not supported (KV.json has none of these; reported once as a warning if a file does): IK/transform/path constraints,
// skins other than "default", linked meshes, clipping/path/point/bounding-box attachments, inherit modes
// "onlyTranslation"/"noRotationOrReflection", blend multiply/screen, tint black ("dark"), timelines attachment,
// drawOrder, events, rgb/alpha/rgba2/rgb2, per-axis (translatex, scaley, ...), IK/transform/path; mixing between
// animations; multi-page atlases and regions rotated other than 90.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace Revival.Game
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    [DisallowMultipleComponent]
    public class KvSkeleton : MonoBehaviour
    {
        public TextAsset skeletonJson;          // Spine JSON export (KV.json)
        public TextAsset atlasText;             // libgdx atlas (KV.atlas.txt)
        public Material material;               // atlas page material (KV_Material: Spine/Skeleton, KV.png)
        public float scale = 0.01f;             // SkeletonDataAsset.scale
        public string animationName = "animation";
        public bool loop = true;
        public float timeScale = 1f;
        public float zSpacing;

        enum Inherit { Normal, NoScale, NoScaleOrReflection }

        sealed class Bone
        {
            public string name;
            public int parent = -1;
            public Inherit inherit;
            public float setupX, setupY, setupRotation, setupScaleX = 1, setupScaleY = 1, setupShearX, setupShearY;
            public float x, y, rotation, scaleX, scaleY, shearX, shearY;   // local pose: setup + animation
            public float a, b, c, d, worldX, worldY;                       // world transform (skeleton space)

            public void SetToSetupPose()
            {
                x = setupX; y = setupY; rotation = setupRotation;
                scaleX = setupScaleX; scaleY = setupScaleY; shearX = setupShearX; shearY = setupShearY;
            }
        }

        sealed class Slot
        {
            public string name;
            public Bone bone;
            public Color setupColor = Color.white, color = Color.white;
            public bool additive;
            public string setupAttachmentName;
            public Attachment attachment;
            public float[] deform = new float[0];
            public int deformLength;                                       // 0: no deform applied
        }

        abstract class Attachment
        {
            public Color color = Color.white;
        }

        sealed class RegionAttachment : Attachment
        {
            public readonly float[] offset = new float[8];                 // BL, UL, UR, BR in bone space
            public readonly Vector2[] uvs = new Vector2[4];
        }

        sealed class MeshAttachment : Attachment
        {
            public int[] bones;                                            // null: unweighted
            public float[] vertices;                                       // unweighted: x,y; weighted: x,y,weight per bone
            public int vertexCount;
            public Vector2[] uvs;
            public int[] triangles;
            public int DeformLength { get { return bones == null ? vertices.Length : vertices.Length / 3 * 2; } }
        }

        sealed class AtlasRegion
        {
            public int x, y, width, height, offsetX, offsetY, originalWidth, originalHeight;
            public bool rotate;
        }

        // Keyframes of one timeline: per frame [time, value0 .. valueN-1], a curve type and N beziers of 9 samples.
        sealed class Curves
        {
            public const byte Linear = 0, Stepped = 1, Bezier = 2;
            public readonly int channels;
            public readonly float[] frames;
            public readonly byte[] types;
            readonly float[] bezier;

            public Curves(int frameCount, int channels)
            {
                this.channels = channels;
                frames = new float[frameCount * (channels + 1)];
                types = new byte[frameCount];
                bezier = new float[frameCount * channels * 18];
            }

            public int FrameCount { get { return types.Length; } }
            public float TimeAt(int frame) { return frames[frame * (channels + 1)]; }
            public float ValueAt(int frame, int channel) { return frames[frame * (channels + 1) + 1 + channel]; }

            // the curve from (t1, v1) to (t2, v2) with control points (cx1, cy1), (cx2, cy2), sampled at t = 0.1 .. 0.9
            public void SetBezier(int frame, int channel, float t1, float v1, float cx1, float cy1, float cx2, float cy2,
                                  float t2, float v2)
            {
                types[frame] = Bezier;
                int i = (frame * channels + channel) * 18;
                for (int k = 1; k <= 9; k++)
                {
                    float t = k * 0.1f, u = 1 - t;
                    float b0 = u * u * u, b1 = 3 * u * u * t, b2 = 3 * u * t * t, b3 = t * t * t;
                    bezier[i++] = b0 * t1 + b1 * cx1 + b2 * cx2 + b3 * t2;
                    bezier[i++] = b0 * v1 + b1 * cy1 + b2 * cy2 + b3 * v2;
                }
            }

            // the last frame whose time is <= time (caller made sure time >= the first frame's time)
            public int Search(float time)
            {
                int n = FrameCount;
                for (int f = 1; f < n; f++)
                    if (TimeAt(f) > time) return f - 1;
                return n - 1;
            }

            public float Value(int frame, int channel, float time)
            {
                float v2 = frame + 1 < FrameCount ? ValueAt(frame + 1, channel) : 0;
                return Interpolate(frame, channel, time, ValueAt(frame, channel), v2);
            }

            // value between this frame (v1) and the next (v2); deform timelines interpolate a percentage (v1 0, v2 1)
            public float Interpolate(int frame, int channel, float time, float v1, float v2)
            {
                if (frame >= FrameCount - 1 || types[frame] == Stepped) return v1;
                float t1 = TimeAt(frame), t2 = TimeAt(frame + 1);
                if (types[frame] == Linear) return v1 + (time - t1) / (t2 - t1) * (v2 - v1);
                int i = (frame * channels + channel) * 18;
                if (bezier[i] > time) return v1 + (time - t1) / (bezier[i] - t1) * (bezier[i + 1] - v1);
                int n = i + 18;
                for (i += 2; i < n; i += 2)
                {
                    if (bezier[i] >= time)
                    {
                        float x = bezier[i - 2], y = bezier[i - 1];
                        return y + (time - x) / (bezier[i] - x) * (bezier[i + 1] - y);
                    }
                }
                float lx = bezier[n - 2], ly = bezier[n - 1];
                return ly + (time - lx) / (t2 - lx) * (v2 - ly);
            }
        }

        abstract class Timeline
        {
            public Curves curves;
            public abstract void Apply(float time);
        }

        sealed class BoneTimeline : Timeline
        {
            public const int Rotate = 0, Translate = 1, Scale = 2, Shear = 3;
            public Bone bone;
            public int kind;

            public override void Apply(float time)
            {
                Bone b = bone;
                if (time < curves.TimeAt(0))
                {
                    switch (kind)                                          // before the first key: setup pose
                    {
                        case Rotate: b.rotation = b.setupRotation; break;
                        case Translate: b.x = b.setupX; b.y = b.setupY; break;
                        case Scale: b.scaleX = b.setupScaleX; b.scaleY = b.setupScaleY; break;
                        default: b.shearX = b.setupShearX; b.shearY = b.setupShearY; break;
                    }
                    return;
                }
                int f = curves.Search(time);
                switch (kind)
                {
                    case Rotate:
                        b.rotation = b.setupRotation + curves.Value(f, 0, time);
                        break;
                    case Translate:
                        b.x = b.setupX + curves.Value(f, 0, time);
                        b.y = b.setupY + curves.Value(f, 1, time);
                        break;
                    case Scale:
                        b.scaleX = curves.Value(f, 0, time) * b.setupScaleX;
                        b.scaleY = curves.Value(f, 1, time) * b.setupScaleY;
                        break;
                    default:
                        b.shearX = b.setupShearX + curves.Value(f, 0, time);
                        b.shearY = b.setupShearY + curves.Value(f, 1, time);
                        break;
                }
            }
        }

        sealed class ColorTimeline : Timeline
        {
            public Slot slot;

            public override void Apply(float time)
            {
                if (time < curves.TimeAt(0))
                {
                    slot.color = slot.setupColor;
                    return;
                }
                int f = curves.Search(time);
                slot.color = new Color(Mathf.Clamp01(curves.Value(f, 0, time)), Mathf.Clamp01(curves.Value(f, 1, time)),
                                       Mathf.Clamp01(curves.Value(f, 2, time)), Mathf.Clamp01(curves.Value(f, 3, time)));
            }
        }

        sealed class DeformTimeline : Timeline
        {
            public Slot slot;
            public MeshAttachment attachment;
            public float[][] vertices;          // per frame, DeformLength values: unweighted absolute, weighted offsets

            public override void Apply(float time)
            {
                if (slot.attachment != attachment) return;
                if (time < curves.TimeAt(0))
                {
                    slot.deformLength = 0;
                    return;
                }
                int n = attachment.DeformLength;
                if (slot.deform.Length < n) slot.deform = new float[n];
                float[] d = slot.deform;
                int f = curves.Search(time);
                float[] a = vertices[f];
                if (f == curves.FrameCount - 1)
                    Array.Copy(a, d, n);
                else
                {
                    float p = curves.Interpolate(f, 0, time, 0, 1);
                    float[] b = vertices[f + 1];
                    for (int i = 0; i < n; i++) d[i] = a[i] + (b[i] - a[i]) * p;
                }
                slot.deformLength = n;
            }
        }

        sealed class Follower
        {
            public Transform transform;
            public Bone bone;
        }

        Bone[] bones;
        Slot[] slots;
        readonly List<Timeline> timelines = new List<Timeline>();
        readonly List<Follower> followers = new List<Follower>();
        float duration, trackTime;
        bool ready;
        readonly Dictionary<string, AtlasRegion> regions = new Dictionary<string, AtlasRegion>();
        float pageWidth = 1, pageHeight = 1;
        readonly SortedSet<string> unsupported = new SortedSet<string>();

        Mesh mesh;
        readonly List<Vector3> meshVertices = new List<Vector3>();
        readonly List<Color32> meshColors = new List<Color32>();
        readonly List<Vector2> meshUvs = new List<Vector2>();
        readonly List<int> meshTriangles = new List<int>();
        static readonly int[] QuadTriangles = { 0, 1, 2, 2, 3, 0 };

        void Awake()
        {
            mesh = new Mesh { name = "KvSkeleton" };
            mesh.MarkDynamic();
            GetComponent<MeshFilter>().sharedMesh = mesh;
            if (material != null) GetComponent<MeshRenderer>().sharedMaterial = material;
            if (skeletonJson == null || atlasText == null)
            {
                Debug.LogError("KvSkeleton " + name + ": skeleton JSON or atlas not set");
                return;
            }
            try
            {
                ReadAtlas(atlasText.text);
                ReadSkeleton(skeletonJson.text);
            }
            catch (Exception e)
            {
                Debug.LogError("KvSkeleton " + name + ": cannot load " + skeletonJson.name + ": " + e);
                return;
            }
            if (unsupported.Count > 0)
                Debug.LogWarning("KvSkeleton " + skeletonJson.name + ": not supported, ignored: " + string.Join(", ", unsupported));
            FindFollowers();
            ready = true;
            Pose(0);
            BuildMesh();
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        void Update()
        {
            if (!ready) return;
            trackTime += Time.deltaTime * timeScale;
            float t = trackTime;
            if (loop && duration > 0) t %= duration;
            else if (t > duration) t = duration;
            Pose(t);
        }

        void LateUpdate()
        {
            if (ready) BuildMesh();
        }

        // ---- pose ----

        void Pose(float time)
        {
            for (int i = 0; i < timelines.Count; i++) timelines[i].Apply(time);
            for (int i = 0; i < followers.Count; i++)                      // SkeletonUtilityBone, follow, local phase
            {
                Follower f = followers[i];
                if (f.transform == null) continue;
                Bone b = f.bone;
                f.transform.localPosition = new Vector3(b.x, b.y, 0);
                f.transform.localRotation = Quaternion.Euler(0, 0, b.rotation);
                f.transform.localScale = new Vector3(b.scaleX, b.scaleY, 1);
            }
            UpdateWorldTransform();
        }

        // Bone.UpdateWorldTransform (spine-csharp 4.0) for a skeleton at (0, 0) with scale 1 and no constraints; bones are
        // in JSON order, which has every parent before its children.
        void UpdateWorldTransform()
        {
            for (int i = 0; i < bones.Length; i++)
            {
                Bone bone = bones[i];
                if (bone.parent < 0)
                {
                    float rx = bone.rotation + bone.shearX, ry = bone.rotation + 90 + bone.shearY;
                    bone.a = CosDeg(rx) * bone.scaleX;
                    bone.b = CosDeg(ry) * bone.scaleY;
                    bone.c = SinDeg(rx) * bone.scaleX;
                    bone.d = SinDeg(ry) * bone.scaleY;
                    bone.worldX = bone.x;
                    bone.worldY = bone.y;
                    continue;
                }
                Bone p = bones[bone.parent];
                float pa = p.a, pb = p.b, pc = p.c, pd = p.d;
                bone.worldX = pa * bone.x + pb * bone.y + p.worldX;
                bone.worldY = pc * bone.x + pd * bone.y + p.worldY;
                if (bone.inherit == Inherit.Normal)
                {
                    float rx = bone.rotation + bone.shearX, ry = bone.rotation + 90 + bone.shearY;
                    float la = CosDeg(rx) * bone.scaleX, lb = CosDeg(ry) * bone.scaleY;
                    float lc = SinDeg(rx) * bone.scaleX, ld = SinDeg(ry) * bone.scaleY;
                    bone.a = pa * la + pb * lc;
                    bone.b = pa * lb + pb * ld;
                    bone.c = pc * la + pd * lc;
                    bone.d = pc * lb + pd * ld;
                }
                else                                                       // noScale / noScaleOrReflection
                {
                    float cos = CosDeg(bone.rotation), sin = SinDeg(bone.rotation);
                    float za = pa * cos + pb * sin, zc = pc * cos + pd * sin;
                    float s = Mathf.Sqrt(za * za + zc * zc);
                    if (s > 0.00001f) s = 1 / s;
                    za *= s;
                    zc *= s;
                    s = Mathf.Sqrt(za * za + zc * zc);
                    if (bone.inherit == Inherit.NoScale && pa * pd - pb * pc < 0) s = -s;
                    float r = Mathf.PI / 2 + Mathf.Atan2(zc, za);
                    float zb = Mathf.Cos(r) * s, zd = Mathf.Sin(r) * s;
                    float la = CosDeg(bone.shearX) * bone.scaleX, lb = CosDeg(90 + bone.shearY) * bone.scaleY;
                    float lc = SinDeg(bone.shearX) * bone.scaleX, ld = SinDeg(90 + bone.shearY) * bone.scaleY;
                    bone.a = za * la + zb * lc;
                    bone.b = za * lb + zb * ld;
                    bone.c = zc * la + zd * lc;
                    bone.d = zc * lb + zd * ld;
                }
            }
        }

        static float CosDeg(float degrees) { return Mathf.Cos(degrees * Mathf.Deg2Rad); }
        static float SinDeg(float degrees) { return Mathf.Sin(degrees * Mathf.Deg2Rad); }

        // ---- mesh ----

        void BuildMesh()
        {
            meshVertices.Clear();
            meshColors.Clear();
            meshUvs.Clear();
            meshTriangles.Clear();
            float z = 0;
            for (int s = 0; s < slots.Length; s++)
            {
                Slot slot = slots[s];
                Attachment att = slot.attachment;
                if (att == null) continue;
                int first = meshVertices.Count;
                Bone bone = slot.bone;
                if (att is RegionAttachment region)
                {
                    float[] o = region.offset;
                    for (int v = 0; v < 4; v++)
                    {
                        float x = o[v * 2], y = o[v * 2 + 1];
                        meshVertices.Add(new Vector3(bone.a * x + bone.b * y + bone.worldX, bone.c * x + bone.d * y + bone.worldY, z));
                        meshUvs.Add(region.uvs[v]);
                    }
                    for (int i = 0; i < QuadTriangles.Length; i++) meshTriangles.Add(first + QuadTriangles[i]);
                }
                else
                {
                    var m = (MeshAttachment)att;
                    AddMeshVertices(slot, m, z);
                    meshUvs.AddRange(m.uvs);
                    for (int i = 0; i < m.triangles.Length; i++) meshTriangles.Add(first + m.triangles[i]);
                }
                // premultiplied vertex colour, as MeshGenerator with pmaVertexColors (skeleton colour is white)
                Color sc = slot.color, ac = att.color;
                float alpha = Mathf.Clamp01(sc.a * ac.a);
                byte a = (byte)(alpha * 255);
                var color = new Color32((byte)(Mathf.Clamp01(sc.r * ac.r) * a), (byte)(Mathf.Clamp01(sc.g * ac.g) * a),
                                        (byte)(Mathf.Clamp01(sc.b * ac.b) * a), slot.additive ? (byte)0 : a);
                for (int v = first; v < meshVertices.Count; v++) meshColors.Add(color);
                z += zSpacing;
            }
            mesh.Clear();
            mesh.SetVertices(meshVertices);
            mesh.SetColors(meshColors);
            mesh.SetUVs(0, meshUvs);
            mesh.SetTriangles(meshTriangles, 0, true);
        }

        // VertexAttachment.ComputeWorldVertices (spine-csharp 4.0)
        void AddMeshVertices(Slot slot, MeshAttachment m, float z)
        {
            float[] deform = slot.deformLength > 0 ? slot.deform : null;
            if (m.bones == null)
            {
                Bone bone = slot.bone;
                float[] src = deform ?? m.vertices;
                for (int v = 0; v < m.vertexCount; v++)
                {
                    float x = src[v * 2], y = src[v * 2 + 1];
                    meshVertices.Add(new Vector3(bone.a * x + bone.b * y + bone.worldX, bone.c * x + bone.d * y + bone.worldY, z));
                }
                return;
            }
            int[] boneIndices = m.bones;
            float[] weights = m.vertices;
            int bi = 0, w = 0, f = 0;
            for (int v = 0; v < m.vertexCount; v++)
            {
                int n = boneIndices[bi++] + bi;
                float wx = 0, wy = 0;
                for (; bi < n; bi++, w += 3, f += 2)
                {
                    Bone bone = bones[boneIndices[bi]];
                    float vx = weights[w], vy = weights[w + 1], weight = weights[w + 2];
                    if (deform != null)
                    {
                        vx += deform[f];
                        vy += deform[f + 1];
                    }
                    wx += (vx * bone.a + vy * bone.b + bone.worldX) * weight;
                    wy += (vx * bone.c + vy * bone.d + bone.worldY) * weight;
                }
                meshVertices.Add(new Vector3(wx, wy, z));
            }
        }

        void FindFollowers()
        {
            var byName = new Dictionary<string, Bone>();
            foreach (Bone b in bones) byName[b.name] = b;
            foreach (KvBoneFollower kf in GetComponentsInChildren<KvBoneFollower>(true))
            {
                if (string.IsNullOrEmpty(kf.boneName)) continue;
                Bone b;
                if (byName.TryGetValue(kf.boneName, out b))
                    followers.Add(new Follower { transform = kf.transform, bone = b });
                else
                    Debug.LogWarning("KvSkeleton " + name + ": no bone " + kf.boneName + " for " + kf.name);
            }
        }

        // ---- loading: atlas ----

        // libgdx atlas, Spine 4.0 format (page line + "size"/..., regions with "bounds"/"offsets"/"rotate") and the older
        // xy/size/orig/offset fields. Page fields other than size (filter, pma, scale) are the material's business.
        void ReadAtlas(string text)
        {
            AtlasRegion region = null;
            bool expectPage = true, inPage = false;
            int pages = 0;
            foreach (string raw in text.Split('\n'))
            {
                string line = raw.Trim();
                if (line.Length == 0)
                {
                    expectPage = true;
                    region = null;
                    continue;
                }
                int colon = line.IndexOf(':');
                if (colon < 0)
                {
                    if (expectPage)
                    {
                        pages++;
                        inPage = true;
                        region = null;
                        expectPage = false;
                    }
                    else
                    {
                        region = new AtlasRegion();
                        regions[line] = region;
                    }
                    continue;
                }
                expectPage = false;
                if (!inPage) continue;
                string key = line.Substring(0, colon).Trim();
                string[] v = line.Substring(colon + 1).Split(',');
                for (int i = 0; i < v.Length; i++) v[i] = v[i].Trim();
                if (region == null)
                {
                    if (key == "size" && v.Length >= 2)
                    {
                        pageWidth = ParseInt(v[0]);
                        pageHeight = ParseInt(v[1]);
                    }
                    continue;
                }
                switch (key)
                {
                    case "bounds":
                        region.x = ParseInt(v[0]); region.y = ParseInt(v[1]);
                        region.width = ParseInt(v[2]); region.height = ParseInt(v[3]);
                        break;
                    case "xy": region.x = ParseInt(v[0]); region.y = ParseInt(v[1]); break;
                    case "size": region.width = ParseInt(v[0]); region.height = ParseInt(v[1]); break;
                    case "offsets":
                        region.offsetX = ParseInt(v[0]); region.offsetY = ParseInt(v[1]);
                        region.originalWidth = ParseInt(v[2]); region.originalHeight = ParseInt(v[3]);
                        break;
                    case "offset": region.offsetX = ParseInt(v[0]); region.offsetY = ParseInt(v[1]); break;
                    case "orig": region.originalWidth = ParseInt(v[0]); region.originalHeight = ParseInt(v[1]); break;
                    case "rotate":
                        if (v[0] == "true" || v[0] == "90") region.rotate = true;
                        else if (v[0] != "false" && v[0] != "0") unsupported.Add("atlas rotate " + v[0]);
                        break;
                }
            }
            if (pages > 1) unsupported.Add("atlas pages after the first");
            foreach (AtlasRegion r in regions.Values)
            {
                if (r.originalWidth == 0 && r.originalHeight == 0)
                {
                    r.originalWidth = r.width;
                    r.originalHeight = r.height;
                }
            }
        }

        // Texture coordinate of a point of a region's picture, given in atlas pixels from the trimmed picture's top-left
        // corner in its original orientation. Rotated regions are packed turned 90 degrees counter-clockwise (the
        // picture's top edge is the packed rectangle's left edge); Unity's v runs bottom-up.
        Vector2 AtlasUv(AtlasRegion r, float tx, float ty)
        {
            float px, py;
            if (r.rotate)
            {
                px = r.x + ty;
                py = r.y + (r.width - tx);
            }
            else
            {
                px = r.x + tx;
                py = r.y + ty;
            }
            return new Vector2(px / pageWidth, 1f - py / pageHeight);
        }

        // ---- loading: skeleton ----

        void ReadSkeleton(string text)
        {
            var root = (Dictionary<string, object>)Json.Parse(text);
            foreach (string key in root.Keys)
                if (key != "skeleton" && key != "bones" && key != "slots" && key != "skins" && key != "animations")
                    unsupported.Add(key);

            // bones
            List<object> boneList = GetList(root, "bones");
            bones = new Bone[boneList.Count];
            var boneIndex = new Dictionary<string, int>();
            for (int i = 0; i < bones.Length; i++)
            {
                var m = (Dictionary<string, object>)boneList[i];
                var b = new Bone
                {
                    name = Str(m, "name", ""),
                    setupX = Num(m, "x", 0) * scale,
                    setupY = Num(m, "y", 0) * scale,
                    setupRotation = Num(m, "rotation", 0),
                    setupScaleX = Num(m, "scaleX", 1),
                    setupScaleY = Num(m, "scaleY", 1),
                    setupShearX = Num(m, "shearX", 0),
                    setupShearY = Num(m, "shearY", 0),
                };
                string parent = Str(m, "parent", null);
                if (parent != null) b.parent = boneIndex[parent];
                string mode = Str(m, "transform", "normal");
                if (mode == "noScale") b.inherit = Inherit.NoScale;
                else if (mode == "noScaleOrReflection") b.inherit = Inherit.NoScaleOrReflection;
                else if (mode != "normal") unsupported.Add("bone transform " + mode);
                b.SetToSetupPose();
                boneIndex[b.name] = i;
                bones[i] = b;
            }

            // slots
            List<object> slotList = GetList(root, "slots");
            slots = new Slot[slotList.Count];
            var slotIndex = new Dictionary<string, int>();
            for (int i = 0; i < slots.Length; i++)
            {
                var m = (Dictionary<string, object>)slotList[i];
                var s = new Slot
                {
                    name = Str(m, "name", ""),
                    bone = bones[boneIndex[Str(m, "bone", "")]],
                    setupColor = HexColor(Str(m, "color", "ffffffff")),
                    setupAttachmentName = Str(m, "attachment", null),
                };
                s.color = s.setupColor;
                string blend = Str(m, "blend", "normal");
                if (blend == "additive") s.additive = true;
                else if (blend != "normal") unsupported.Add("blend " + blend);
                if (m.ContainsKey("dark")) unsupported.Add("tint black");
                slotIndex[s.name] = i;
                slots[i] = s;
            }

            // default skin
            var skin = new Dictionary<string, Attachment>[slots.Length];   // slot -> attachment name -> attachment
            for (int i = 0; i < skin.Length; i++) skin[i] = new Dictionary<string, Attachment>();
            foreach (object so in GetList(root, "skins"))
            {
                var skinMap = (Dictionary<string, object>)so;
                if (Str(skinMap, "name", "") != "default")
                {
                    unsupported.Add("skin " + Str(skinMap, "name", ""));
                    continue;
                }
                foreach (KeyValuePair<string, object> slotEntry in GetMap(skinMap, "attachments"))
                {
                    int si = slotIndex[slotEntry.Key];
                    foreach (KeyValuePair<string, object> attEntry in (Dictionary<string, object>)slotEntry.Value)
                    {
                        Attachment att = ReadAttachment(attEntry.Key, (Dictionary<string, object>)attEntry.Value);
                        if (att != null) skin[si][attEntry.Key] = att;
                    }
                }
            }
            for (int i = 0; i < slots.Length; i++)
            {
                Slot s = slots[i];
                Attachment att;
                if (s.setupAttachmentName != null && skin[i].TryGetValue(s.setupAttachmentName, out att))
                    s.attachment = att;
            }

            // animation
            Dictionary<string, object> animations = GetMap(root, "animations");
            object animObj;
            if (!animations.TryGetValue(animationName, out animObj))
            {
                foreach (KeyValuePair<string, object> e in animations)
                {
                    Debug.LogWarning("KvSkeleton " + name + ": no animation " + animationName + ", playing " + e.Key);
                    animObj = e.Value;
                    break;
                }
            }
            if (animObj != null) ReadAnimation((Dictionary<string, object>)animObj, boneIndex, slotIndex, skin);
        }

        Attachment ReadAttachment(string attName, Dictionary<string, object> m)
        {
            string type = Str(m, "type", "region");
            if (type != "region" && type != "mesh")
            {
                unsupported.Add(type + " attachment");
                return null;
            }
            string path = Str(m, "path", attName);
            AtlasRegion r;
            if (!regions.TryGetValue(path, out r))
            {
                Debug.LogWarning("KvSkeleton " + name + ": region " + path + " not in the atlas");
                return null;
            }
            Color color = HexColor(Str(m, "color", "ffffffff"));
            if (type == "region")
            {
                var att = new RegionAttachment { color = color };
                float width = Num(m, "width", 32) * scale, height = Num(m, "height", 32) * scale;
                float sx = Num(m, "scaleX", 1), sy = Num(m, "scaleY", 1);
                // RegionAttachment.UpdateOffset: the quad covers the trimmed picture inside the original size
                float lx = -width / 2 + (float)r.offsetX / r.originalWidth * width;
                float ly = -height / 2 + (float)r.offsetY / r.originalHeight * height;
                float lx2 = width / 2 - (float)(r.originalWidth - r.offsetX - r.width) / r.originalWidth * width;
                float ly2 = height / 2 - (float)(r.originalHeight - r.offsetY - r.height) / r.originalHeight * height;
                lx *= sx; ly *= sy; lx2 *= sx; ly2 *= sy;
                float rot = Num(m, "rotation", 0), cos = CosDeg(rot), sin = SinDeg(rot);
                float x = Num(m, "x", 0) * scale, y = Num(m, "y", 0) * scale;
                float[] cx = { lx, lx, lx2, lx2 }, cy = { ly, ly2, ly2, ly };                   // BL, UL, UR, BR
                float[] tx = { 0, 0, r.width, r.width }, ty = { r.height, 0, 0, r.height };     // same corners, picture
                for (int i = 0; i < 4; i++)
                {
                    att.offset[i * 2] = cx[i] * cos - cy[i] * sin + x;
                    att.offset[i * 2 + 1] = cx[i] * sin + cy[i] * cos + y;
                    att.uvs[i] = AtlasUv(r, tx[i], ty[i]);
                }
                return att;
            }

            var meshAtt = new MeshAttachment { color = color };
            List<object> uvList = GetList(m, "uvs");
            List<object> vertexList = GetList(m, "vertices");
            meshAtt.vertexCount = uvList.Count / 2;
            // mesh uvs are relative to the untrimmed picture (v down); trimmed: offsetY counts from the bottom
            meshAtt.uvs = new Vector2[meshAtt.vertexCount];
            float top = r.originalHeight - r.offsetY - r.height;
            for (int i = 0; i < meshAtt.vertexCount; i++)
            {
                float u = ToFloat(uvList[i * 2]), v = ToFloat(uvList[i * 2 + 1]);
                meshAtt.uvs[i] = AtlasUv(r, u * r.originalWidth - r.offsetX, v * r.originalHeight - top);
            }
            if (vertexList.Count == uvList.Count)
            {
                meshAtt.vertices = new float[vertexList.Count];
                for (int i = 0; i < vertexList.Count; i++) meshAtt.vertices[i] = ToFloat(vertexList[i]) * scale;
            }
            else
            {
                var boneIndices = new List<int>();
                var weights = new List<float>();
                for (int i = 0; i < vertexList.Count;)
                {
                    int count = (int)ToFloat(vertexList[i++]);
                    boneIndices.Add(count);
                    for (int k = 0; k < count; k++, i += 4)
                    {
                        boneIndices.Add((int)ToFloat(vertexList[i]));
                        weights.Add(ToFloat(vertexList[i + 1]) * scale);
                        weights.Add(ToFloat(vertexList[i + 2]) * scale);
                        weights.Add(ToFloat(vertexList[i + 3]));
                    }
                }
                meshAtt.bones = boneIndices.ToArray();
                meshAtt.vertices = weights.ToArray();
            }
            List<object> triList = GetList(m, "triangles");
            meshAtt.triangles = new int[triList.Count];
            for (int i = 0; i < triList.Count; i++) meshAtt.triangles[i] = (int)ToFloat(triList[i]);
            return meshAtt;
        }

        void ReadAnimation(Dictionary<string, object> anim, Dictionary<string, int> boneIndex,
                           Dictionary<string, int> slotIndex, Dictionary<string, Attachment>[] skin)
        {
            foreach (string key in anim.Keys)
                if (key != "bones" && key != "slots" && key != "deform") unsupported.Add(key + " timelines");

            if (anim.ContainsKey("slots"))
            {
                foreach (KeyValuePair<string, object> slotEntry in GetMap(anim, "slots"))
                {
                    Slot slot = slots[slotIndex[slotEntry.Key]];
                    foreach (KeyValuePair<string, object> tl in (Dictionary<string, object>)slotEntry.Value)
                    {
                        if (tl.Key != "rgba")
                        {
                            unsupported.Add(tl.Key + " timelines");
                            continue;
                        }
                        Curves c = ReadCurves((List<object>)tl.Value, 4,
                            (k, ch) => Channel(HexColor(Str(k, "color", "ffffffff")), ch), 1, false);
                        Add(new ColorTimeline { slot = slot, curves = c });
                    }
                }
            }

            if (anim.ContainsKey("bones"))
            {
                foreach (KeyValuePair<string, object> boneEntry in GetMap(anim, "bones"))
                {
                    Bone bone = bones[boneIndex[boneEntry.Key]];
                    foreach (KeyValuePair<string, object> tl in (Dictionary<string, object>)boneEntry.Value)
                    {
                        var keys = (List<object>)tl.Value;
                        Curves c;
                        int kind;
                        switch (tl.Key)
                        {
                            case "rotate":
                                kind = BoneTimeline.Rotate;
                                c = ReadCurves(keys, 1, (k, ch) => Num(k, "value", 0), 1, false);
                                break;
                            case "translate":
                                kind = BoneTimeline.Translate;
                                c = ReadCurves(keys, 2, (k, ch) => Num(k, ch == 0 ? "x" : "y", 0) * scale, scale, false);
                                break;
                            case "scale":
                                kind = BoneTimeline.Scale;
                                c = ReadCurves(keys, 2, (k, ch) => Num(k, ch == 0 ? "x" : "y", 1), 1, false);
                                break;
                            case "shear":
                                kind = BoneTimeline.Shear;
                                c = ReadCurves(keys, 2, (k, ch) => Num(k, ch == 0 ? "x" : "y", 0), 1, false);
                                break;
                            default:
                                unsupported.Add(tl.Key + " timelines");
                                continue;
                        }
                        Add(new BoneTimeline { bone = bone, kind = kind, curves = c });
                    }
                }
            }

            if (anim.ContainsKey("deform"))
            {
                foreach (KeyValuePair<string, object> skinEntry in GetMap(anim, "deform"))
                {
                    if (skinEntry.Key != "default")
                    {
                        unsupported.Add("skin " + skinEntry.Key);
                        continue;
                    }
                    foreach (KeyValuePair<string, object> slotEntry in (Dictionary<string, object>)skinEntry.Value)
                    {
                        int si = slotIndex[slotEntry.Key];
                        foreach (KeyValuePair<string, object> attEntry in (Dictionary<string, object>)slotEntry.Value)
                        {
                            Attachment att;
                            var meshAtt = skin[si].TryGetValue(attEntry.Key, out att) ? att as MeshAttachment : null;
                            if (meshAtt == null) continue;
                            var keys = (List<object>)attEntry.Value;
                            int n = meshAtt.DeformLength;
                            bool weighted = meshAtt.bones != null;
                            var frames = new float[keys.Count][];
                            for (int f = 0; f < keys.Count; f++)
                            {
                                var k = (Dictionary<string, object>)keys[f];
                                var d = new float[n];
                                object vo;
                                if (k.TryGetValue("vertices", out vo) && vo != null)
                                {
                                    var vs = (List<object>)vo;
                                    int start = (int)Num(k, "offset", 0);
                                    for (int i = 0; i < vs.Count; i++) d[start + i] = ToFloat(vs[i]) * scale;
                                    if (!weighted)
                                        for (int i = 0; i < n; i++) d[i] += meshAtt.vertices[i];
                                }
                                else if (!weighted)
                                    Array.Copy(meshAtt.vertices, d, n);
                                frames[f] = d;
                            }
                            Curves c = ReadCurves(keys, 1, (k, ch) => 0, 1, true);
                            Add(new DeformTimeline { slot = slots[si], attachment = meshAtt, vertices = frames, curves = c });
                        }
                    }
                }
            }
        }

        void Add(Timeline t)
        {
            if (t.curves.FrameCount == 0) return;
            timelines.Add(t);
            duration = Mathf.Max(duration, t.curves.TimeAt(t.curves.FrameCount - 1));
        }

        // keys: [{time, <values>, curve}], "curve" on a key shapes the way to the next key: absent = linear, "stepped",
        // or [cx1, cy1, cx2, cy2] per channel (cy in value units, times cyScale). percent: the curve runs from 0 to 1.
        static Curves ReadCurves(List<object> keys, int channels, Func<Dictionary<string, object>, int, float> value,
                                 float cyScale, bool percent)
        {
            var c = new Curves(keys.Count, channels);
            int e = channels + 1;
            for (int f = 0; f < keys.Count; f++)
            {
                var k = (Dictionary<string, object>)keys[f];
                c.frames[f * e] = Num(k, "time", 0);
                for (int ch = 0; ch < channels; ch++) c.frames[f * e + 1 + ch] = value(k, ch);
            }
            for (int f = 0; f + 1 < keys.Count; f++)
            {
                var k = (Dictionary<string, object>)keys[f];
                object curve;
                if (!k.TryGetValue("curve", out curve) || curve == null) continue;
                if (curve is string)
                {
                    c.types[f] = Curves.Stepped;
                    continue;
                }
                var cv = (List<object>)curve;
                for (int ch = 0; ch < channels; ch++)
                {
                    int j = cv.Count >= (ch + 1) * 4 ? ch * 4 : 0;
                    float v1 = percent ? 0 : c.ValueAt(f, ch), v2 = percent ? 1 : c.ValueAt(f + 1, ch);
                    c.SetBezier(f, ch, c.TimeAt(f), v1, ToFloat(cv[j]), ToFloat(cv[j + 1]) * cyScale,
                                ToFloat(cv[j + 2]), ToFloat(cv[j + 3]) * cyScale, c.TimeAt(f + 1), v2);
                }
            }
            return c;
        }

        // ---- small helpers ----

        static float Channel(Color c, int ch) { return ch == 0 ? c.r : ch == 1 ? c.g : ch == 2 ? c.b : c.a; }

        static Color HexColor(string hex)
        {
            float r = HexByte(hex, 0), g = HexByte(hex, 2), b = HexByte(hex, 4);
            float a = hex.Length >= 8 ? HexByte(hex, 6) : 1;
            return new Color(r, g, b, a);
        }

        static float HexByte(string hex, int at)
        {
            return int.Parse(hex.Substring(at, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255f;
        }

        static int ParseInt(string s) { return int.Parse(s, NumberStyles.Integer, CultureInfo.InvariantCulture); }
        static float ToFloat(object o) { return o is double ? (float)(double)o : Convert.ToSingle(o, CultureInfo.InvariantCulture); }

        static float Num(Dictionary<string, object> m, string key, float def)
        {
            object o;
            return m.TryGetValue(key, out o) && o != null ? ToFloat(o) : def;
        }

        static string Str(Dictionary<string, object> m, string key, string def)
        {
            object o;
            return m.TryGetValue(key, out o) && o != null ? o.ToString() : def;
        }

        static List<object> GetList(Dictionary<string, object> m, string key)
        {
            object o;
            return m.TryGetValue(key, out o) && o is List<object> ? (List<object>)o : new List<object>();
        }

        static Dictionary<string, object> GetMap(Dictionary<string, object> m, string key)
        {
            object o;
            return m.TryGetValue(key, out o) && o is Dictionary<string, object>
                ? (Dictionary<string, object>)o : new Dictionary<string, object>();
        }

        // Minimal JSON reader: objects -> Dictionary<string, object>, arrays -> List<object>, numbers -> double.
        static class Json
        {
            public static object Parse(string s)
            {
                int i = 0;
                object v = Value(s, ref i);
                return v;
            }

            static void Skip(string s, ref int i)
            {
                while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
            }

            static object Value(string s, ref int i)
            {
                Skip(s, ref i);
                if (i >= s.Length) throw new FormatException("unexpected end of JSON");
                char c = s[i];
                if (c == '{')
                {
                    var map = new Dictionary<string, object>();
                    i++;
                    Skip(s, ref i);
                    if (s[i] == '}') { i++; return map; }
                    while (true)
                    {
                        Skip(s, ref i);
                        string key = ReadString(s, ref i);
                        Skip(s, ref i);
                        if (s[i++] != ':') throw new FormatException("':' expected at " + i);
                        map[key] = Value(s, ref i);
                        Skip(s, ref i);
                        char d = s[i++];
                        if (d == '}') return map;
                        if (d != ',') throw new FormatException("',' or '}' expected at " + i);
                    }
                }
                if (c == '[')
                {
                    var list = new List<object>();
                    i++;
                    Skip(s, ref i);
                    if (s[i] == ']') { i++; return list; }
                    while (true)
                    {
                        list.Add(Value(s, ref i));
                        Skip(s, ref i);
                        char d = s[i++];
                        if (d == ']') return list;
                        if (d != ',') throw new FormatException("',' or ']' expected at " + i);
                    }
                }
                if (c == '"') return ReadString(s, ref i);
                if (string.CompareOrdinal(s, i, "true", 0, 4) == 0) { i += 4; return true; }
                if (string.CompareOrdinal(s, i, "false", 0, 5) == 0) { i += 5; return false; }
                if (string.CompareOrdinal(s, i, "null", 0, 4) == 0) { i += 4; return null; }
                int start = i;
                while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
                if (i == start) throw new FormatException("unexpected '" + c + "' at " + i);
                return double.Parse(s.Substring(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture);
            }

            static string ReadString(string s, ref int i)
            {
                if (s[i] != '"') throw new FormatException("string expected at " + i);
                i++;
                var sb = new StringBuilder();
                while (true)
                {
                    char c = s[i++];
                    if (c == '"') return sb.ToString();
                    if (c != '\\')
                    {
                        sb.Append(c);
                        continue;
                    }
                    char e = s[i++];
                    switch (e)
                    {
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            sb.Append((char)int.Parse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                            i += 4;
                            break;
                        default: sb.Append(e); break;                      // \" \\ \/
                    }
                }
            }
        }
    }
}
