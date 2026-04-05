import sys
import json
import pandas as pd
import os

payload = json.loads(sys.stdin.read())

rows = payload["rows"]
path = payload["parquet_path"]
append = payload.get("append", False)

df = pd.DataFrame(rows)

if append and os.path.exists(path):
    existing = pd.read_parquet(path)
    df = pd.concat([existing, df], ignore_index=True)

df.to_parquet(path, engine="pyarrow", index=False)

print("OK")
