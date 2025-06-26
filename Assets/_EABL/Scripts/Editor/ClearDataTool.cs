using System.IO;
using UnityEditor;
using UnityEngine;

namespace EABL.Core
{
    public class ClearDataTool
    {
        [MenuItem("Tools/EABL/ClearData")]
        public static void ClearAllDataTool()
        {
            var path = Application.persistentDataPath;
            var files = Directory.GetFiles(path);

            foreach (var file in files)
            {
                if (file.Contains("EABL"))
                {
                    File.Delete(file);
                }
            }
            PlayerPrefs.DeleteAll();
        }
    }
}
