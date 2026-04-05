import sys
import json
import pandas as pd
import hashlib
import os

request = json.load(sys.stdin)

source_type = request["type"]
path = request["path"]
sheet = request.get("sheet")
range_address = request.get("range")
output = request["output"]

# ===============================
# LOAD SOURCE
# ===============================

if source_type == "excel":
    df = pd.read_excel(path, sheet_name=sheet)

elif source_type == "csv":
    df = pd.read_csv(path)

elif source_type == "pdf":
    import camelot
    tables = camelot.read_pdf(path, pages="all")
    df = pd.concat([t.df for t in tables])

elif source_type == "parquet":
    df = pd.read_parquet(path)

else:
    raise Exception("Unknown source type")

# ===============================
# SAVE PARQUET
# ===============================

df.to_parquet(output, index=False)

print(json.dumps({"rows": len(df)}))
