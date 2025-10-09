using System.Collections.Generic;
using System.Linq;
using Random = UnityEngine.Random;

namespace EABL.Core
{
    // Collection of helper extensions for getting random elements.
    public static class EABLExtension
    {
        public static T GetRandomFromArray<T>(this T[] array)
        {
            if (array.Length == 0) return default;
            int random = Random.Range(0, array.Length);
            return array[random];
        }

        public static T GetRandomFromList<T>(this List<T> list)
        {
            if (list.Count == 0) return default;
            int random = Random.Range(0, list.Count);
            return list[random];
        }

        public static KeyValuePair<TKey, TValue> GetRandomFromDictionary<TKey, TValue>(this Dictionary<TKey, TValue> dictionary)
        {
            if (dictionary.Count == 0) return default;
            int randomIndex = Random.Range(0, dictionary.Count);
            return dictionary.ElementAt(randomIndex);
        }
    }
}