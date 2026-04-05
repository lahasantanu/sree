import sys
import json
import pdfplumber
from pathlib import Path

# 🔑 FORCE UTF-8 stdout on Windows
sys.stdout.reconfigure(encoding="utf-8", errors="replace")

def extract_pdf(path):
    rows = []
    file_name = Path(path).name

    with pdfplumber.open(path) as pdf:
        for page_index, page in enumerate(pdf.pages, start=1):
            text = page.extract_text()
            if not text:
                continue

            for line_no, line in enumerate(text.splitlines(), start=1):
                rows.append({
                    "source_file": file_name,
                    "page": page_index,
                    "line_no": line_no,
                    "content": line
                })

    return rows

if __name__ == "__main__":
    if len(sys.argv) != 2:
        print(json.dumps({"error": "PDF path missing"}, ensure_ascii=False))
        sys.exit(1)

    pdf_path = sys.argv[1]

    try:
        result = extract_pdf(pdf_path)
        print(json.dumps(result, ensure_ascii=False))
    except Exception as e:
        print(json.dumps({"error": str(e)}, ensure_ascii=False))
        sys.exit(1)
