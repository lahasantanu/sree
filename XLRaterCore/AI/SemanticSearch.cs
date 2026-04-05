using System;
using System.Collections.Generic;
using System.Linq;

namespace XLRaterCore.AI
{
    public static class SemanticSearch
    {
        public static List<SqlExample> FindSimilar(
            string question,
            List<SqlExample> examples,
            int top = 2)
        {
            return examples
                .Select(e => new
                {
                    Example = e,
                    Score = Score(question, e.Question)
                })
                .OrderByDescending(x => x.Score)
                .Take(top)
                .Select(x => x.Example)
                .ToList();
        }

        private static int Score(string a, string b)
        {
            var aWords = a.ToLower().Split(' ');
            var bWords = b.ToLower().Split(' ');

            int score = 0;

            foreach (var word in aWords)
            {
                if (bWords.Contains(word))
                    score++;
            }

            return score;
        }
    }
}