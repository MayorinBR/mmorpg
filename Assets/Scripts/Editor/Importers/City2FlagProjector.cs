using System.Collections.Generic;
using UnityEngine;

namespace City2.Editor
{
    /// <summary>
    /// Prepares the banner cloth of a City2 mesh for the textured city flag: projects planar UVs onto every banner
    /// island (top-anchored, keeping the flag aspect ratio) and removes the small gold and yellow emblems glued onto the cloth.
    /// </summary>
    public static class City2FlagProjector
    {
        /// <summary>Name prefix of the textured City2 flag material.</summary>
        public const string FlagMaterialPrefix = "M_Banner_City2";

        private static readonly string[] EmblemMaterialNames = { "Gold", "AwningYellow" };
        private const float TextureAspect = 512f / 832f;
        private const float MinTexturedHeight = 0.5f;
        private const float EmblemMargin = 0.06f;
        private const float EmblemMaxRelativeSize = 0.6f;
        private const float QuantizeScale = 1000f;
        private static readonly Vector2 SolidClothUv = new Vector2(0.2f, 0.52f);

        /// <summary>Applies the flag UVs and removes banner emblems when the renderer uses the City2 flag material.</summary>
        /// <param name="mesh">Readable mesh to modify in place.</param>
        /// <param name="materials">Materials of the renderer, one per submesh.</param>
        /// <returns>True when the mesh was changed.</returns>
        public static bool Apply(Mesh mesh, Material[] materials)
        {
            var flagIndex = FindMaterial(materials, FlagMaterialPrefix);
            if (flagIndex < 0 || flagIndex >= mesh.subMeshCount)
            {
                return false;
            }

            var vertices = mesh.vertices;
            var uvs = mesh.uv;
            if (uvs.Length != vertices.Length)
            {
                uvs = new Vector2[vertices.Length];
            }

            var flagTriangles = mesh.GetTriangles(flagIndex);
            var flagBounds = new List<Bounds>();
            foreach (var island in GroupIslands(vertices, flagTriangles))
            {
                flagBounds.Add(ProjectIsland(vertices, flagTriangles, island, uvs));
            }

            mesh.uv = uvs;

            var count = Mathf.Min(materials.Length, mesh.subMeshCount);
            for (var index = 0; index < count; index++)
            {
                if (IsEmblemMaterial(materials[index]))
                {
                    RemoveEmblems(mesh, vertices, index, flagBounds);
                }
            }

            return true;
        }

        private static int FindMaterial(Material[] materials, string prefix)
        {
            for (var i = 0; i < materials.Length; i++)
            {
                if (materials[i] != null && materials[i].name.StartsWith(prefix))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>True for every submesh material that can hold an emblem, including duplicate slots of the same material.</summary>
        private static bool IsEmblemMaterial(Material material)
        {
            if (material == null)
            {
                return false;
            }

            foreach (var name in EmblemMaterialNames)
            {
                if (material.name.StartsWith(name))
                {
                    return true;
                }
            }

            return false;
        }

        private static Bounds ProjectIsland(Vector3[] vertices, int[] triangles, List<int> island, Vector2[] uvs)
        {
            var normal = LargestTriangleNormal(vertices, triangles, island);
            var up = Vector3.ProjectOnPlane(Vector3.up, normal);
            if (up.sqrMagnitude < 1e-4f)
            {
                up = Vector3.ProjectOnPlane(Vector3.forward, normal);
            }

            up.Normalize();
            var right = Vector3.Cross(up, normal).normalized;

            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            var bounds = new Bounds(vertices[triangles[island[0] * 3]], Vector3.zero);
            foreach (var index in IslandVertices(triangles, island))
            {
                var planar = new Vector2(Vector3.Dot(vertices[index], right), Vector3.Dot(vertices[index], up));
                min = Vector2.Min(min, planar);
                max = Vector2.Max(max, planar);
                bounds.Encapsulate(vertices[index]);
            }

            var size = Vector2.Max(max - min, new Vector2(1e-4f, 1e-4f));
            var uvSize = Vector2.one;
            if (size.x / size.y > TextureAspect)
            {
                uvSize.y = size.y / size.x * TextureAspect;
            }
            else
            {
                uvSize.x = size.x / size.y / TextureAspect;
            }

            foreach (var index in IslandVertices(triangles, island))
            {
                if (size.y < MinTexturedHeight)
                {
                    uvs[index] = SolidClothUv;
                    continue;
                }

                var u = (Vector3.Dot(vertices[index], right) - min.x) / size.x;
                var v = (Vector3.Dot(vertices[index], up) - min.y) / size.y;
                uvs[index] = new Vector2(0.5f + (u - 0.5f) * uvSize.x, 1f - (1f - v) * uvSize.y);
            }

            return bounds;
        }

        private static void RemoveEmblems(Mesh mesh, Vector3[] vertices, int emblemIndex, List<Bounds> flagBounds)
        {
            var emblems = mesh.GetTriangles(emblemIndex);
            var kept = new List<int>(emblems.Length);
            foreach (var island in GroupIslands(vertices, emblems))
            {
                var bounds = new Bounds(vertices[emblems[island[0] * 3]], Vector3.zero);
                foreach (var index in IslandVertices(emblems, island))
                {
                    bounds.Encapsulate(vertices[index]);
                }

                if (IsEmblem(bounds, flagBounds))
                {
                    continue;
                }

                foreach (var triangle in island)
                {
                    kept.Add(emblems[triangle * 3]);
                    kept.Add(emblems[triangle * 3 + 1]);
                    kept.Add(emblems[triangle * 3 + 2]);
                }
            }

            if (kept.Count != emblems.Length)
            {
                mesh.SetTriangles(kept, emblemIndex);
            }
        }

        private static bool IsEmblem(Bounds emblem, List<Bounds> flagBounds)
        {
            foreach (var flag in flagBounds)
            {
                var inner = flag;
                inner.Expand(new Vector3(EmblemMargin * 2f, -flag.size.y * 0.2f, EmblemMargin * 2f));
                var smallEnough = Mathf.Max(emblem.size.x, emblem.size.y, emblem.size.z)
                    < Mathf.Max(flag.size.x, flag.size.y, flag.size.z) * EmblemMaxRelativeSize;
                if (smallEnough && inner.Contains(emblem.center))
                {
                    return true;
                }
            }

            return false;
        }

        private static Vector3 LargestTriangleNormal(Vector3[] vertices, int[] triangles, List<int> island)
        {
            var best = Vector3.forward;
            var bestArea = -1f;
            foreach (var triangle in island)
            {
                var a = vertices[triangles[triangle * 3]];
                var cross = Vector3.Cross(vertices[triangles[triangle * 3 + 1]] - a, vertices[triangles[triangle * 3 + 2]] - a);
                if (cross.sqrMagnitude > bestArea)
                {
                    bestArea = cross.sqrMagnitude;
                    best = cross;
                }
            }

            return best.normalized;
        }

        private static IEnumerable<int> IslandVertices(int[] triangles, List<int> island)
        {
            foreach (var triangle in island)
            {
                yield return triangles[triangle * 3];
                yield return triangles[triangle * 3 + 1];
                yield return triangles[triangle * 3 + 2];
            }
        }

        private static List<List<int>> GroupIslands(Vector3[] vertices, int[] triangles)
        {
            var count = triangles.Length / 3;
            var parent = new int[count];
            for (var i = 0; i < count; i++)
            {
                parent[i] = i;
            }

            var firstAt = new Dictionary<Vector3Int, int>();
            for (var t = 0; t < count; t++)
            {
                for (var corner = 0; corner < 3; corner++)
                {
                    var key = Vector3Int.RoundToInt(vertices[triangles[t * 3 + corner]] * QuantizeScale);
                    if (firstAt.TryGetValue(key, out var other))
                    {
                        parent[Root(parent, t)] = Root(parent, other);
                    }
                    else
                    {
                        firstAt[key] = t;
                    }
                }
            }

            var byRoot = new Dictionary<int, List<int>>();
            var islands = new List<List<int>>();
            for (var t = 0; t < count; t++)
            {
                var root = Root(parent, t);
                if (!byRoot.TryGetValue(root, out var island))
                {
                    island = new List<int>();
                    byRoot[root] = island;
                    islands.Add(island);
                }

                island.Add(t);
            }

            return islands;
        }

        private static int Root(int[] parent, int index)
        {
            while (parent[index] != index)
            {
                parent[index] = parent[parent[index]];
                index = parent[index];
            }

            return index;
        }
    }
}
