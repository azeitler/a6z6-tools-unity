using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace A6Z6.UnityTools.Utils
{
    public class GameObjectUtils
    {
        /// <summary>
        /// Returns all the children of the GameObject
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static GameObject[] GetChilds(GameObject source)
        {
            if (source.transform.childCount < 1)
            {
                return null;//new GameObject[] { };
            }
            var objects = new List<GameObject>();
            for (int i = 0; i < source.transform.childCount; i++)
            {
                objects.Add(source.transform.GetChild(i).gameObject);
            }

            return objects.ToArray();
        }
    }
}
