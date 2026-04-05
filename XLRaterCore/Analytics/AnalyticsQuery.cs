using System.Collections.Generic;

public class AnalyticsQuery
{
    public string Table { get; set; }

    public List<string> Rows { get; set; }
    public List<string> Columns { get; set; } 
    public List<Measure> Measures { get; set; } 
    public List<Filter> Filters { get; set; } 
}

public class Measure
{
    public string Column { get; set; }
    public string Aggregation { get; set; } // SUM, AVG, COUNT
}

public class Filter
{
    public string Column { get; set; }
    public string Operator { get; set; }
    public string Value { get; set; }
}