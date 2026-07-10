using Newtonsoft.Json;
using System.Diagnostics;


namespace Utility
{
    public class JsonHelper<T>
    {
        private static readonly object locker = new object();
        public static T Deserialize(string jsonData) => JsonConvert.DeserializeObject<T>(jsonData);
        

        public static void LoadToFile(string fullPath, T data)
        {
            lock (locker)
            {
                string path = Path.GetFullPath(fullPath);

                if (!File.Exists(path))
                    File.WriteAllText(path, "");

                var content = File.ReadAllText(path);
                var list = JsonConvert.DeserializeObject<List<T>>(content) ?? new List<T>();

                if (!list.Contains(data))
                {

                    list.Add(data);
                    string v = JsonConvert.SerializeObject(list);
                    File.WriteAllLines(path, [v]);
                }
            }
        }

        public static void RemoveFromFile(string fullPath, T data)
        {
            lock (locker)
            {
                string path = Path.GetFullPath(fullPath);
                if (!File.Exists(path)) return;

                var content = File.ReadAllText(path);
                var list = JsonConvert.DeserializeObject<List<T>>(content) ?? new List<T>();

                if (list.Remove(data))
                {
                    File.WriteAllText(path, JsonConvert.SerializeObject(list));
                }
            }
        }

        public static bool FileContains(string fullPath, T data)
        {
            lock (locker)
            {
                string path = Path.GetFullPath(fullPath);

                if (!File.Exists(path)) { return false; }
                    

                var content = File.ReadAllText(path);
                var list = JsonConvert.DeserializeObject<List<T>>(content) ?? new List<T>();

                if (list.Contains(data))
                {
                    return true;
                }
                else return false;
            }
        }
    }
}
