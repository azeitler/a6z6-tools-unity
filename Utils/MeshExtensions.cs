using UnityEngine;

namespace A6Z6.UnityTools.Utils
{
    public static class MeshExtensions
    {
        /// <summary>
        /// Returns the total number of triangles in the mesh
        /// </summary>
        /// <param name="mesh"></param>
        /// <returns></returns>
        public static int GetTotalTriangles(this Mesh mesh)
        {
            var triangels = 0;
            for (var s = 0; s < mesh.subMeshCount; s++)
            {
                triangels += mesh.GetTriangles(s).Length;
            }
            return triangels;
        }
    }
}
