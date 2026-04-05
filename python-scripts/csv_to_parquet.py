import sys
import json
import pandas as pd

def main():
    try:
        raw = sys.stdin.read()
        args = json.loads(raw)

        csv_path = args["csv_path"]
        parquet_path = args["parquet_path"]

        df = pd.read_csv(
            csv_path,
            dtype=str,
            encoding_errors="replace",
            on_bad_lines="skip",
            engine="python"
        )

        df.to_parquet(parquet_path, index=False)

        out = {
            "rows": len(df),
            "parquet": parquet_path
        }

        print(json.dumps(out))

    except Exception as e:
        # IMPORTANT: always write something to stdout
        print(json.dumps({
            "error": str(e)
        }))
        sys.exit(1)

if __name__ == "__main__":
    main()
