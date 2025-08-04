using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp3
{
    public class JsonModel
    {
        public List<Model> Models { get; set; } = new List<Model>();

        public void ReadFileJson(string path)
        {
            string jsonText = File.ReadAllText(path);

            var deserialized = JsonConvert.DeserializeObject<JsonModel>(jsonText);

            if (deserialized != null)
                this.Models = deserialized.Models;
        }

        public void WriteFileJson(string path, JsonModel modelList)
        {
            string newJson = JsonConvert.SerializeObject(modelList, Formatting.Indented);
            File.WriteAllText(path, newJson);
        }
    }
}
