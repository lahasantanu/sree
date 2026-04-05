using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace XLRaterCore.AI
{
    public static class SqlLearningStore
    {
        private static readonly object _lock = new object();

        private const int MaxExamples = 200;

        private static readonly string FilePath =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "XL++",
                "sql_learning.jsonl");

        // =====================================================
        // SAVE SUCCESSFUL QUERY
        // =====================================================

        public static void SaveExample(string question, string sql)
        {
            if (string.IsNullOrWhiteSpace(question) ||
                string.IsNullOrWhiteSpace(sql))
                return;

            try
            {
                lock (_lock)
                {
                    EnsureDirectory();

                    var examples = LoadAllInternal();

                    // prevent duplicates
                    if (examples.Any(e =>
                        e.Question.Equals(question, StringComparison.OrdinalIgnoreCase)))
                        return;

                    examples.Add(new SqlExample
                    {
                        Question = question.Trim(),
                        Sql = sql.Trim(),
                        Created = DateTime.UtcNow,
                        Vector = null
                    });

                    // keep file small
                    if (examples.Count > MaxExamples)
                        examples = examples
                            .OrderByDescending(e => e.Created)
                            .Take(MaxExamples)
                            .ToList();

                    WriteAllInternal(examples);
                }
            }
            catch
            {
                // learning must never break execution
            }
        }

        // =====================================================
        // LOAD EXAMPLES FOR PROMPT
        // =====================================================

        public static List<SqlExample> LoadExamples(int max = 5)
        {
            try
            {
                lock (_lock)
                {
                    var all = LoadAllInternal();

                    return all
                        .OrderByDescending(e => e.Created)
                        .Take(max)
                        .ToList();
                }
            }
            catch
            {
                return new List<SqlExample>();
            }
        }

        // =====================================================
        // INTERNAL LOAD
        // =====================================================

        private static List<SqlExample> LoadAllInternal()
        {
            var list = new List<SqlExample>();

            if (!File.Exists(FilePath))
                return list;

            var lines = File.ReadAllLines(FilePath);

            foreach (var line in lines)
            {
                try
                {
                    var ex = JsonConvert.DeserializeObject<SqlExample>(line);

                    if (ex != null)
                        list.Add(ex);
                }
                catch
                {
                    // ignore bad rows
                }
            }

            return list;
        }

        // =====================================================
        // INTERNAL WRITE
        // =====================================================

        private static void WriteAllInternal(List<SqlExample> examples)
        {
            var lines = examples
                .Select(e => JsonConvert.SerializeObject(e))
                .ToArray();

            File.WriteAllLines(FilePath, lines);
        }

        // =====================================================
        // DIRECTORY
        // =====================================================

        private static void EnsureDirectory()
        {
            var dir = Path.GetDirectoryName(FilePath);

            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }
    }
}