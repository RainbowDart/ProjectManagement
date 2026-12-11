using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TaskMaster
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Deadline { get; set; }
        public string Status { get; set; }

        public override string ToString()
        {
            return $"[{Status}] {Title} (до {Deadline:dd.MM.yyyy})";
        }
    }


    public static class TaskStorage
    {
        private static string filePath = "tasks.json";


        public static void Save(List<TaskItem> tasks)
        {
            string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }


        public static List<TaskItem> Load()
        {
            if (!File.Exists(filePath))
                return new List<TaskItem>();

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }
    }
}