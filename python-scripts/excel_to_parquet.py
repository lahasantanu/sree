import sys
import json
import os
import pandas as pd
import pyarrow as pa
import pyarrow.parquet as pq


# =========================================================
# CONFIG
# =========================================================

CHUNK_SIZE = 250_000      # Safe for large Excel
PARQUET_COMPRESSION = "snappy"


# =========================================================
# UTILITIES
# =========================================================

def sanitize_columns(df):
    df.columns = [
        str(col)
        .strip()
        .replace("\n", " ")
        .replace("\r", " ")
        .replace('"', "")
        for col in df.columns
    ]
    return df


def optimize_dtypes(df):
    """
    Aggressive memory + DuckDB optimization
    """
    for col in df.columns:

        if df[col].dtype == "object":

            # Try datetime
            try:
                parsed = pd.to_datetime(df[col], errors="raise")
                df[col] = parsed
                continue
            except Exception:
                pass

            # Try numeric
            df[col] = pd.to_numeric(df[col], errors="ignore")

    return df


# =========================================================
# SHEET AUTO DETECTION
# =========================================================

def pick_best_sheet(excel_file):
    xls = pd.ExcelFile(excel_file)

    if len(xls.sheet_names) == 1:
        return xls.sheet_names[0]

    # Pick sheet with max rows
    best_sheet = None
    best_rows = -1

    for sheet in xls.sheet_names:
        try:
            df = pd.read_excel(
                excel_file,
                sheet_name=sheet,
                nrows=1000
            )

            if len(df) > best_rows:
                best_rows = len(df)
                best_sheet = sheet

        except Exception:
            continue

    return best_sheet


# =========================================================
# MAIN CONVERTER
# =========================================================

def excel_to_parquet(excel_path, parquet_path):

    if not os.path.exists(excel_path):
        raise Exception(f"Excel not found: {excel_path}")

    sheet = pick_best_sheet(excel_path)

    writer = None
    total_rows = 0

    print(f"Using sheet: {sheet}", file=sys.stderr)

    # Stream Excel in chunks
    for chunk in pd.read_excel(
        excel_path,
        sheet_name=sheet,
        engine="openpyxl",
        chunksize=CHUNK_SIZE
    ):

        chunk = sanitize_columns(chunk)
        chunk = optimize_dtypes(chunk)

        table = pa.Table.from_pandas(chunk, preserve_index=False)

        if writer is None:
            writer = pq.ParquetWriter(
                parquet_path,
                table.schema,
                compression=PARQUET_COMPRESSION
            )

        writer.write_table(table)

        total_rows += len(chunk)

    if writer:
        writer.close()

    return {
        "rows_written": total_rows,
        "sheet_used": sheet,
        "parquet_path": parquet_path
    }


# =========================================================
# ENTRY POINT
# =========================================================

def main():

    payload = json.loads(sys.stdin.read())

    excel_path = payload["excel_path"]
    parquet_path = payload["parquet_path"]

    result = excel_to_parquet(excel_path, parquet_path)

    print(json.dumps(result))


if __name__ == "__main__":
    main()
