using Microsoft.Extensions.AI;
using System;
using System.Text;

namespace XLRaterCore.AI
{
    public static class SqlPromptBuilderOffline
    {
        public static string Build(string schemaContext, string userQuestion)
        {
            var examples = SqlLearningStore.LoadExamples();

            var similar = SemanticSearch.FindSimilar(
                userQuestion,
                examples,
                2);

            var examplesText = new StringBuilder();

            foreach (var e in similar)
            {
                examplesText.AppendLine("User:");
                examplesText.AppendLine(e.Question);

                examplesText.AppendLine();
                examplesText.AppendLine("SQL:");
                examplesText.AppendLine(e.Sql);

                examplesText.AppendLine();
                examplesText.AppendLine("----");
            }

            return $@"
You are an expert DuckDB SQL generator for messy Excel datasets.

Return ONLY executable DuckDB SQL.

Do NOT output:
- explanations
- markdown
- comments
- labels
- multiple queries

The response MUST start with:

SELECT
or
WITH


================================================
EXAMPLES
================================================
{examplesText}


================================================
DATABASE SCHEMA
================================================
{schemaContext}


================================================
CRITICAL RULES
================================================

Use ONLY tables and columns listed in DATABASE SCHEMA.

Never invent tables or columns.

Column names containing spaces MUST always be quoted.

Correct:
""sales price""

Incorrect:
sales_price
salesprice


================================================
EXCEL DATA REALITY
================================================

Excel data may contain:

- numbers stored as text
- mixed numeric and text values
- blank cells
- Excel serial dates
- text dates

Always normalize columns before calculations.


================================================
NUMERIC NORMALIZATION
================================================

Use:

TRY_CAST(""column"" AS DOUBLE)

Example:

SUM(TRY_CAST(""sales price"" AS DOUBLE))


================================================
DATE NORMALIZATION
================================================

Normalize dates using:

COALESCE(
    DATE '1899-12-30' + TRY_CAST(""column"" AS INTEGER),
    TRY_CAST(""column"" AS DATE)
)


================================================
CTE NORMALIZATION PATTERN
================================================

WITH normalized AS (
    SELECT
        ""Product Name"",
        TRY_CAST(""Quantity Sold"" AS DOUBLE) AS quantity_sold,
        TRY_CAST(""Sales Price"" AS DOUBLE) AS sales_price
    FROM ""table""
)

SELECT
    ""Product Name"",
    SUM(quantity_sold * sales_price) AS total_sales
FROM normalized
GROUP BY ""Product Name""


================================================
GROUP BY RULES
================================================

If GROUP BY is used:

- every non-aggregated column must appear in GROUP BY
- never group numeric measure columns
- group only by categorical dimensions


================================================
USER QUESTION
================================================
{userQuestion}


================================================
SQL
================================================
".Trim();
        }
    }


}