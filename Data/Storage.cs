using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Data
{
    public static class Storage
    {
        private static readonly string FilePath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "tasks.xml");

        public static List<AgriTask> Load()
        {
            if (!File.Exists(FilePath))
                return new List<AgriTask>();

            try
            {
                var serializer = new XmlSerializer(typeof(List<AgriTask>));
                using (var stream = File.OpenRead(FilePath))
                {
                    return (List<AgriTask>)serializer.Deserialize(stream);
                }
            }
            catch
            {
                return new List<AgriTask>();
            }
        }

        public static void Save(List<AgriTask> tasks)
        {
            var serializer = new XmlSerializer(typeof(List<AgriTask>));
            using (var stream = File.Create(FilePath))
            {
                serializer.Serialize(stream, tasks);
            }
        }
    }
}