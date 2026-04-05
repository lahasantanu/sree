import sys
import json
import pdfplumber
from pathlib import Path

sys.stdout.reconfigure(encoding="utf-8", errors="replace")

def extract_tables(pdf_path):
    tables = []
    file_name = Path(pdf_path).name

    with pdfplumber.open(pdf_path) as pdf:
        for page_no, page in enumerate(pdf.pages, start=1):
            page_tables = page.extract_tables()
            if not page_tables:
                continue

            for t_index, table in enumerate(page_tables, start=1):
                headers = table[0]
                for row_index, row in enumerate(table[1:], start=1):
                    record = {
                        "source_file": file_name,
                        "page": page_no,
                        "table_id": t_index,
                        "row_no": row_index
                    }

                    for i, value in enumerate(row):
                        col = headers[i] if headers and headers[i] else f"COL_{i+1}"
                        record[col] = value

                    tables.append(record)

    return tables

if __name__ == "__main__":
    pdf_path = sys.argv[1]
    try:
        result = extract_tables(pdf_path)
        print(json.dumps(result, ensure_ascii=False))
    except Exception as e:
        print(json.dumps({"error": str(e)}, ensure_ascii=False))
        sys.exit(1)
