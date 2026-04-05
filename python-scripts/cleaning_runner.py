import sys
import json
import traceback
import pandas as pd
import re

# ======================================================
# Utilities
# ======================================================

def replace_nan(obj):
    if isinstance(obj, float) and pd.isna(obj):
        return None
    if isinstance(obj, list):
        return [replace_nan(x) for x in obj]
    if isinstance(obj, dict):
        return {k: replace_nan(v) for k, v in obj.items()}
    return obj


# ======================================================
# Imputation (Basic)
# ======================================================

def impute_missing(df, col, strategy):
    before = df[col].copy()

    if strategy == "mean":
        df[col] = df[col].fillna(df[col].mean())

    elif strategy == "median":
        df[col] = df[col].fillna(df[col].median())

    elif strategy == "mode":
        m = df[col].mode()
        df[col] = df[col].fillna(m.iloc[0] if not m.empty else None)

    else:
        raise ValueError(f"Unknown impute strategy: {strategy}")

    return before, df[col]


# ======================================================
# Text Cleaning
# ======================================================

def normalize_spaces(s):
    return (
        s.astype(str)
         .str.strip()
         .str.replace(r"\s+", " ", regex=True)
    )

def trim_propercase(df, col):
    before = df[col].copy()
    df[col] = normalize_spaces(df[col]).str.lower().str.title()
    return before, df[col]

def lowercase(df, col):
    before = df[col].copy()
    df[col] = normalize_spaces(df[col]).str.lower()
    return before, df[col]

def uppercase(df, col):
    before = df[col].copy()
    df[col] = normalize_spaces(df[col]).str.upper()
    return before, df[col]

def snake_case(df, col):
    before = df[col].copy()
    s = normalize_spaces(df[col]).str.lower()
    s = s.str.replace(r"[^\w\s]", "", regex=True)
    s = s.str.replace(r"\s+", "_", regex=True)
    df[col] = s
    return before, df[col]


# ======================================================
# ML Imputation
# ======================================================

def ml_regression_impute(df, col):
    from sklearn.ensemble import RandomForestRegressor
    from sklearn.impute import SimpleImputer

    before = df[col].copy()
    y = df[col]

    X = df.drop(columns=[col])
    if X.shape[1] == 0:
        df[col] = y.fillna(y.median())
        return before, df[col]

    X = pd.get_dummies(X, drop_first=True)
    X = SimpleImputer(strategy="median").fit_transform(X)

    mask = y.notna()
    if mask.sum() < 5:
        df[col] = y.fillna(y.median())
        return before, df[col]

    model = RandomForestRegressor(
        n_estimators=50,
        random_state=42
    )
    model.fit(X[mask], y[mask])
    y.loc[~mask] = model.predict(X[~mask])

    return before, y


def ml_classifier_impute(df, col):
    from sklearn.ensemble import RandomForestClassifier
    from sklearn.impute import SimpleImputer

    before = df[col].copy()
    y = df[col]

    mask = y.notna()
    if mask.sum() < 2:
        return before, y

    X = df.drop(columns=[col])
    if X.shape[1] == 0:
        return before, y

    X = pd.get_dummies(X, drop_first=True)
    X = SimpleImputer(strategy="most_frequent").fit_transform(X)

    model = RandomForestClassifier(
        n_estimators=50,
        random_state=42
    )
    model.fit(X[mask], y[mask].astype(str))
    y.loc[~mask] = model.predict(X[~mask])

    return before, y


# ======================================================
# Outlier Treatment
# ======================================================

def iqr_clip(df, col):
    before = df[col].copy()

    q1 = df[col].quantile(0.25)
    q3 = df[col].quantile(0.75)
    iqr = q3 - q1

    lower = q1 - 1.5 * iqr
    upper = q3 + 1.5 * iqr

    df[col] = df[col].clip(lower, upper)
    return before, df[col]

def iqr_remove(df, col):
    before = df[col].copy()

    q1 = df[col].quantile(0.25)
    q3 = df[col].quantile(0.75)
    iqr = q3 - q1

    lower = q1 - 1.5 * iqr
    upper = q3 + 1.5 * iqr

    mask = (df[col] >= lower) & (df[col] <= upper)
    df.loc[~mask, col] = None   # IMPORTANT: do NOT drop rows

    return before, df[col]
    
def zscore_clip(df, col, threshold=3.0):
    before = df[col].copy()

    mean = df[col].mean()
    std = df[col].std()

    if std == 0 or pd.isna(std):
        return before, df[col]

    z = (df[col] - mean) / std
    df[col] = df[col].where(z.abs() <= threshold, mean)

    return before, df[col]
# ======================================================
# Deduplication
# ======================================================

def deduplicate(df, keys, aggregates):
    """
    df          : pandas DataFrame
    keys        : list[str] columns forming uniqueness
    aggregates  : dict[column -> aggregate]
    """

    if not keys:
        raise ValueError("Deduplicate requires at least one key column")

    original_columns = df.columns.tolist()

    agg_map = {}

    for col in original_columns:
        if col in keys:
            agg_map[col] = "first"
        else:
            agg = aggregates.get(col, "first").lower()

            if agg == "first":
                agg_map[col] = "first"
            elif agg == "last":
                agg_map[col] = "last"
            elif agg == "mean":
                agg_map[col] = "mean"
            elif agg == "sum":
                agg_map[col] = "sum"
            elif agg == "min":
                agg_map[col] = "min"
            elif agg == "max":
                agg_map[col] = "max"
            elif agg == "mode":
                agg_map[col] = lambda x: x.mode().iloc[0] if not x.mode().empty else None
            else:
                raise ValueError(f"Unknown aggregate: {agg}")

    # 🔑 CRITICAL FIX
    result = (
        df
        .groupby(keys, dropna=False, sort=False)
        .agg(agg_map)
        .reset_index(drop=True)
    )

    # 🔑 FORCE ORIGINAL COLUMN ORDER
    result = result[original_columns]

    return result


    
def recommend_outlier_strategy(df, col):
    s = df[col].dropna()

    if s.empty:
        return {
            "strategy": "iqr_clip",
            "confidence": 0.5,
            "reason": "Insufficient data for outlier analysis"
        }

    skew = s.skew()

    q1 = s.quantile(0.25)
    q3 = s.quantile(0.75)
    iqr = q3 - q1
    lower = q1 - 1.5 * iqr
    upper = q3 + 1.5 * iqr

    outlier_pct = ((s < lower) | (s > upper)).mean() * 100

    if abs(skew) > 2.5 or outlier_pct > 5:
        return {
            "strategy": "iqr_remove",
            "confidence": 0.85,
            "reason": (
                f"Highly skewed distribution (skew={skew:.2f}, "
                f"outliers={outlier_pct:.1f}%). Removing extreme values recommended."
            )
        }

    return {
        "strategy": "iqr_clip",
        "confidence": 0.90,
        "reason": (
            f"Mild skew (skew={skew:.2f}, "
            f"outliers={outlier_pct:.1f}%). Clipping preserves distribution."
        )
    }

# ======================================================
# Dispatcher
# ======================================================

def apply_action(df, action, preview):
    col = action.get("column")
    act = action.get("action")
    strategy = (action.get("strategy") or "").lower()

    before = after = None
    changes = []

    # ==================================================
    # IMPUTE MISSING
    # ==================================================
    if act == "impute_missing":
        if col not in df.columns:
            return df, []

        if strategy == "ml_regression":
            before, after = ml_regression_impute(df, col)

        elif strategy == "ml_classifier":
            before, after = ml_classifier_impute(df, col)

        else:
            before, after = impute_missing(df, col, strategy)

    # ==================================================
    # CLEAN TEXT
    # ==================================================
    elif act == "clean_text":
        if col not in df.columns:
            return df, []

        if strategy == "trim_propercase":
            before, after = trim_propercase(df, col)
        elif strategy == "lowercase":
            before, after = lowercase(df, col)
        elif strategy == "uppercase":
            before, after = uppercase(df, col)
        elif strategy == "snake_case":
            before, after = snake_case(df, col)
        else:
            raise ValueError(f"Unknown text strategy: {strategy}")

    # ==================================================
    # OUTLIERS
    # ==================================================
    elif act == "outlier_treatment":
        if col not in df.columns:
            return df, []

        if strategy in ("iqr", "iqr_clip"):
            before, after = iqr_clip(df, col)

        elif strategy in ("iqr_remove", "remove"):
            before, after = iqr_remove(df, col)

        elif strategy in ("zscore", "zscore_clip"):
            before, after = zscore_clip(df, col)

        else:
            raise ValueError(f"Unknown outlier strategy: {strategy}")

    # ==================================================
    # DEDUPLICATE  ✅ FIXED & WIRED
    # ==================================================
    elif act == "deduplicate":

        params = action.get("params") or {}

        keys = params.get("keys")
        aggregates = params.get("aggregates")

        if not keys or not aggregates:
            raise ValueError("Deduplicate requires keys and aggregates")

        before = df.copy()

        df = deduplicate(df, keys, aggregates)

        after = df
    # ==================================================
    # PREVIEW DIFFS (CELL LEVEL)
    # ==================================================
    if preview and before is not None:
        diff = before != after
        for idx in df[diff].index[:5]:
            changes.append({
                "row": int(idx),
                "changes": {
                    col: {
                        "before": before.loc[idx],
                        "after": after.loc[idx]
                    }
                }
            })

    return df, changes


# ======================================================
# Main Entry Point
# ======================================================

def main():
    try:
        req = json.load(sys.stdin)

        df = pd.DataFrame(req["rows"], columns=req["columns"])
        preview = req.get("options", {}).get("preview", False)

        all_changes = []
        changed_cols = set()

        for action in req.get("actions", []):
            df, changes = apply_action(df, action, preview)
            if changes:
                changed_cols.add(action.get("column"))
                all_changes.extend(changes)

        result = {
            "status": "ok",
            "preview": {
                "rows_changed": len(all_changes),
                "columns_changed": list(changed_cols),
                "samples": all_changes[:5]
            } if preview else None,
            "cleaned_data": {
                "columns": df.columns.tolist(),
                "rows": df.values.tolist()
            }
        }

        sys.stdout.write(json.dumps(replace_nan(result)))
        sys.stdout.flush()

    except Exception as e:
        sys.stdout.write(json.dumps({
            "status": "error",
            "error": str(e),
            "traceback": traceback.format_exc()
        }))
        sys.stdout.flush()


if __name__ == "__main__":
    main()
