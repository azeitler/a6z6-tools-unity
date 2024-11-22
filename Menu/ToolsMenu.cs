using System.Collections.Generic;
using System.Linq;
using A6Z6.UnityTools.Utils;
using UnityEditor;
using UnityEngine;

namespace A6Z6.UnityTools.Menu
{
    public class ToolsMenu
    {
        [MenuItem("Tools/Scene/Show Polycount Info %#i")]
        public static void MeshShowInfo()
        {
            ShowRecursiveMeshInfoOnSelection(Selection.gameObjects);
        }

        [MenuItem("Tools/Scene/Show Polycount %#i", true)]
        public static bool MeshShowInfoValidate()
        {
            return Selection.activeGameObject;
        }


        [MenuItem("Tools/Scene/Show Polycount Report %#p")]
        public static void MeshShowReport()
        {
            PrintRecursiveMeshReportOnSelection(Selection.gameObjects);
        }



        public static string RecursiveMeshInfoOnSelection(params GameObject[] objects)
        {
            int triangles = 0;
            int vertices = 0;
            int meshCount = 0;
            int rendererCount = 0;
            int goCount = 0;
            foreach (GameObject go in objects)
            {
                goCount += go.transform.childCount;
                Component[] meshes = go.GetComponentsInChildren(typeof(MeshFilter));

                rendererCount = ((Component[])go.GetComponentsInChildren(typeof(Renderer))).Length;

                foreach (MeshFilter mesh in meshes)
                {
                    if (mesh.sharedMesh)
                    {
                        vertices += mesh.sharedMesh.vertexCount;
                        triangles += mesh.sharedMesh.triangles.Length / 3;
                        meshCount++;
                    }
                }
            }
            string message = (((double)vertices).ToString("N0") + " vertices.").PadRight(40)
                                  + (((double)triangles).ToString("N0") + " triangles.").PadRight(40)
                                  + meshCount + " meshes (" + rendererCount + " rendered) in selection.";
            if (meshCount > 0)
            {
                message += " Average of " + vertices / meshCount + " vertices and "
                    + triangles / meshCount + " triangles per mesh.";
            }
            return message;
        }
        public static void ShowRecursiveMeshInfoOnSelection(GameObject[] objects)
        {
            string message = RecursiveMeshInfoOnSelection(objects);
            EditorUtility.DisplayDialog("Multiple Mesh Selection: Vertex and Triangle Count", message, "OK", "");
        }

        public static void PrintRecursiveMeshReportOnSelection(GameObject[] objects)
        {
            if (objects.Length == 1)
            {
                GameObject go = objects[0];
                if (go.GetComponent<Renderer>() == null)
                {
                    GameObject[] childs = GameObjectUtils.GetChilds(go);
                    if (childs != null)
                    {
                        PrintRecursiveMeshReportOnSelection(childs);
                    }
                    return;
                }
            }

            string message = "Mesh Report: " + objects.Length + " objects";
            foreach (var item in objects)
            {
                GameObject[] childs = GameObjectUtils.GetChilds(item);
                if (childs == null)
                {
                    message += "\n" + (item.name + ":").PadRight(40) + RecursiveMeshInfoOnSelection(item);
                    continue;
                }
                message += "\n" + (item.name + ":").PadRight(40) + RecursiveMeshInfoOnSelection(childs);
            }
            Debug.Log(message);
        }

        public static string RecursiveMeshReportOnSelection(GameObject[] objects)
        {
            int triangles = 0;
            int vertices = 0;
            int meshCount = 0;
            int rendererCount = 0;
            int goCount = 0;
            int uniqueMeshCount = 0;
            List<Mesh> uniqueMeshes = new List<Mesh>();
            foreach (GameObject go in objects)
            {
                goCount += go.transform.childCount;
                MeshFilter[] meshes = go.GetComponentsInChildren<MeshFilter>().OrderBy(m => m.sharedMesh.GetTotalTriangles()).ToArray();

                rendererCount = ((Component[])go.GetComponentsInChildren(typeof(Renderer))).Length;

                foreach (MeshFilter mesh in meshes)
                {
                    if (mesh.sharedMesh)
                    {
                        if (!uniqueMeshes.Contains(mesh.sharedMesh))
                        {
                            vertices += mesh.sharedMesh.vertexCount;
                            triangles += mesh.sharedMesh.triangles.Length / 3;
                            uniqueMeshes.Add(mesh.sharedMesh);
                            uniqueMeshCount++;
                        }
                        meshCount++;
                    }
                }
            }

            string message = (goCount + " GameObjects and Childs in selection.").PadRight(120) + ((double)vertices).ToString("N0")
                + " vertices in selection.  "
               + ((double)triangles).ToString("N0") + " triangles in selection.  "
                + meshCount + " meshes (" + rendererCount + " rendered) in selection.";
            if (meshCount > 0)
            {
                message += "Average of " + ((double)(vertices / meshCount)).ToString("N") + " vertices and "
                    + ((double)(triangles / meshCount)).ToString("N0") + " triangles per mesh.";
            }
            return message;
        }
    }
}
