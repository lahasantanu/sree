using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using XLRaterContracts.Models.Profiler;
using XLRaterCore.AI;
using XLRaterUI.Common;
using XLRaterCore.Runtime;

public class SqlPanelVM : INotifyPropertyChanged
{
    private readonly AiSqlOrchestrator _ai = new AiSqlOrchestrator();
    private readonly string _tableName;
    private readonly IList<ColumnProfile> _columns;

    // ===============================
    // SQL TEXT (bound to editor)
    // ===============================

    private string _sqlText;
    public string SqlText
    {
        get => _sqlText;
        set
        {
            if (_sqlText != value)
            {
                _sqlText = value;
                OnPropertyChanged();
            }
        }
    }

    // ===============================
    // USER PROMPT
    // ===============================

    private string _userPromptText;
    public string UserPromptText
    {
        get => _userPromptText;
        set
        {
            if (_userPromptText != value)
            {
                _userPromptText = value;
                OnPropertyChanged();
            }
        }
    }

    // ===============================
    // COMMAND
    // ===============================

    public ICommand GenerateSqlCommand { get; }

    public SqlPanelVM(
        string tableName,
        IList<ColumnProfile> columns)
    {
        _tableName = tableName;
        _columns = columns;

        GenerateSqlCommand =
            new RelayCommand(async _ => await GenerateSql());
    }

    // ===============================
    // BUILD SCHEMA CONTEXT
    // ===============================

    private string BuildSchemaContext()
    {
        if (string.IsNullOrWhiteSpace(_tableName) || _columns == null)
            return null;

        var sb = new StringBuilder();

        sb.AppendLine($"Table: {_tableName}");
        sb.AppendLine("Columns:");

        foreach (var c in _columns)
        {
            sb.AppendLine($"- {c.Name} ({c.DType ?? "string"})");
        }

        return sb.ToString();
    }

    // ===============================
    // AI GENERATION
    // ===============================

    private async Task GenerateSql()
    {
        var executor = DuckDbRuntime.Executor;   // shared DuckDB instance

        var sql = await _ai.GenerateSqlAsync(
            executor.Connection,
            UserPromptText);

        SqlText = sql;
    }

    // ===============================
    // INotifyPropertyChanged
    // ===============================

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}