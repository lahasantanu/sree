import sys
import json
import pandas as pd
import duckdb

# =========================================
# Diagnostics
# =========================================
sys.stderr.write(f"PYTHON EXE = {sys.executable}\n")
sys.stderr.write(f"PYTHON PATH = {sys.path}\n")
sys.stderr.flush()


def convert_excel_date_columns(df: pd.DataFrame) -> pd.DataFrame:
    for col in df.columns:
        series = df[col]

        if not pd.api.types.is_numeric_dtype(series):
            continue

        non_null = series.dropna()
        if non_null.empty:
            continue

        if non_null.min() >= 20000 and non_null.max() <= 60000:
            try:
                df[col] = pd.to_datetime(
                    series,
                    unit="D",
                    origin="1899-12-30"
                )
            except Exception:
                pass

    return df


def serialize_for_json(df: pd.DataFrame) -> pd.DataFrame:
    for col in df.columns:
        if pd.api.types.is_datetime64_any_dtype(df[col]):
            df[col] = df[col].dt.strftime("%Y-%m-%d")
    return df


def main():
    con = None
    try:
        raw_input = sys.stdin.read()
        if not raw_input.strip():
            raise ValueError("Empty stdin received.")

        payload = json.loads(raw_input)

        tables = payload.get("tables", [])
        sql = payload.get("sql", "")

        if not tables:
            raise ValueError("No tables provided.")

        if not sql or not sql.strip():
            raise ValueError("SQL query is empty.")

        con = duckdb.connect(database=":memory:")

        # =========================================
        # Register ALL tables ONCE
        # =========================================
        for t in tables:
            name = t["name"]
            ttype = t["type"]

            if ttype == "excel":
                rows = t.get("rows", [])
                if not rows:
                    raise ValueError(f"No rows for Excel table {name}")

                df = pd.DataFrame(rows)
                df = convert_excel_date_columns(df)
                con.register(name, df)

            elif ttype == "csv":
                path = t.get("path")
                if not path:
                    raise ValueError(f"CSV path missing for table {name}")

                con.execute(
                    f"CREATE VIEW {name} AS "
                    f"SELECT * FROM read_csv_auto('{path}')"
                )

            elif ttype == "parquet":
                path = t.get("path")
                if not path:
                    raise ValueError(f"Parquet path missing for table {name}")

                con.execute(
                    f"CREATE VIEW {name} AS "
                    f"SELECT * FROM parquet_scan('{path}')"
                )

            else:
                raise ValueError(f"Unsupported table type: {ttype}")

        # =========================================
        # Execute SQL ONCE
        # =========================================
        result_df = con.execute(sql).df()
        result_df = serialize_for_json(result_df)

        print(json.dumps({
            "columns": list(result_df.columns),
            "rows": result_df.to_dict(orient="records")
        }, ensure_ascii=False))

    except Exception as e:
        print(json.dumps({"error": str(e)}, ensure_ascii=False))

    finally:
        if con is not None:
            con.close()


if __name__ == "__main__":
    main()
