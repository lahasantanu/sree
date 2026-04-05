using System;

namespace XLRaterCore.AI
{
    public class SqlExample
    {
        public string Question { get; set; }

        public string Sql { get; set; }

        public DateTime Created { get; set; }

        public float[] Vector { get; set; }   // reserved for embeddings
    }
}