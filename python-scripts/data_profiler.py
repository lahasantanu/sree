import sys
import json
import pandas as pd
import numpy as np

TOP_N = 5

def safely_infer_types(df):
    """Intelligently detect numeric and datetime without throwing warnings."""
    for col in df.columns:
        s = df[col]

        # Try numeric first
        numeric = pd.to_numeric(s, errors="coerce")
        numeric_ratio = numeric.notna().mean()

        # If ≥90% values numeric → make column numeric
        if numeric_ratio >= 0.9:
            df[col] = numeric
            continue

        # Try datetime only if >=60% parseable
        def is_date(val):
            try:
                pd.to_datetime(val)
                return True
            except:
                return False

        date_ratio = s.apply(is_date).mean()

        if date_ratio >= 0.6:
            df[col] = pd.to_datetime(s, errors="coerce")


def profile(df: pd.DataFrame):
    out = []
    total_rows = len(df)

    for col in df.columns:
        s = df[col]
        non_null = s.dropna()

        info = {
            "column": col,
            "dtype": str(s.dtype),
            "nulls": int(s.isna().sum()),
            "non_nulls": int(non_null.count()),
            "unique": int(non_null.nunique()),
            "missing_pct": float(s.isna().mean() * 100)
        }

        # ---------- NUMERIC ----------
        if pd.api.types.is_numeric_dtype(s):
            nums = non_null.astype(float)

            mean = nums.mean() if len(nums) else None
            std = nums.std(ddof=1) if len(nums) > 1 else None

            if len(nums) >= 4:
                q1 = nums.quantile(0.25)
                q3 = nums.quantile(0.75)
                iqr = q3 - q1
                out_iqr = int(((nums < q1 - 1.5 * iqr) | (nums > q3 + 1.5 * iqr)).sum())
            else:
                out_iqr = None

            if std and std > 0:
                z = (nums - mean) / std
                out_z = int((np.abs(z) > 3).sum())
            else:
                out_z = None

            info.update({
                "min": float(nums.min()) if len(nums) else None,
                "max": float(nums.max()) if len(nums) else None,
                "mean": float(mean) if mean is not None else None,
                "std": float(std) if std is not None else None,
                "cv": float(std / mean) if std and mean not in (0, None) else None,
                "skew": float(nums.skew()) if len(nums) > 2 else None,
                "kurtosis": float(nums.kurtosis()) if len(nums) > 3 else None,
                "outliers_iqr": out_iqr,
                "outliers_z": out_z
            })

        # ---------- CATEGORICAL ----------
        else:
            vc = non_null.value_counts().head(TOP_N)
            info["top_values"] = [
                {"value": str(k), "count": int(v)}
                for k, v in vc.items()
            ]

        out.append(info)

    return out


def main():
    req = json.load(sys.stdin)

    # Accept both formats: {rows, columns} OR list
    if isinstance(req, dict) and "rows" in req:
        rows = req["rows"]
        cols = req.get("columns")
        df = pd.DataFrame(rows, columns=cols)
    elif isinstance(req, list):
        df = pd.DataFrame(req)
    else:
        raise ValueError("Invalid JSON passed to profiler. Expected {rows,columns} or list")

    safely_infer_types(df)

    result = profile(df)
    json.dump({"profile": result}, sys.stdout)


if __name__ == "__main__":
    main()
