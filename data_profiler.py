import sys
import json
import pandas as pd
import numpy as np

TOP_N = 5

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

            # IQR outliers
            if len(nums) >= 4:
                q1 = nums.quantile(0.25)
                q3 = nums.quantile(0.75)
                iqr = q3 - q1
                out_iqr = int(((nums < q1 - 1.5 * iqr) |
                               (nums > q3 + 1.5 * iqr)).sum())
            else:
                out_iqr = None

            # Z-score outliers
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

    df = pd.DataFrame(req["rows"], columns=req.get("columns"))

    # 🔑 CRITICAL FIX: infer numeric & datetime columns
    for col in df.columns:
        # Try numeric
        df[col] = pd.to_numeric(df[col], errors="ignore")

        # Try datetime if still object
        if df[col].dtype == object:
            try:
                parsed = pd.to_datetime(df[col], errors="raise")
                df[col] = parsed
            except:
                pass

    result = profile(df)
    json.dump({"profile": result}, sys.stdout)


if __name__ == "__main__":
    main()
