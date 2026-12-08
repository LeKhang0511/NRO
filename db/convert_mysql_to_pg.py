import os
import re
from pathlib import Path


def convert_create_block(block: str) -> str:
    lines = block.splitlines()
    out_lines = []
    for line in lines:
        stripped = line.strip()
        if re.match(r"^(UNIQUE\s+)?(KEY|INDEX)\s+", stripped, re.IGNORECASE):
            continue

        line = line.replace("`", '"')

        # Strip MySQL-specific column/table clauses
        line = re.sub(r"\s+CHARACTER\s+SET\s+\S+", "", line, flags=re.IGNORECASE)
        line = re.sub(r"\s+COLLATE\s+\S+", "", line, flags=re.IGNORECASE)
        line = re.sub(r"\s+USING\s+BTREE", "", line, flags=re.IGNORECASE)
        line = re.sub(r"\s+ON\s+UPDATE\s+CURRENT_TIMESTAMP(?:\(\d*\))?", "", line, flags=re.IGNORECASE)
        line = re.sub(r"\s+COMMENT\s+'[^']*'", "", line, flags=re.IGNORECASE)

        # AUTO_INCREMENT -> SERIAL / BIGSERIAL
        if re.search(r"\bAUTO_INCREMENT\b", line, re.IGNORECASE):
            if re.search(r"\bbigint\b", line, re.IGNORECASE):
                line = re.sub(r"\bbigint(?:\(\d+\))?(?:\s+UNSIGNED)?", "BIGSERIAL", line, flags=re.IGNORECASE)
            else:
                line = re.sub(r"\b(?:tinyint|smallint|mediumint|int)(?:\(\d+\))?(?:\s+UNSIGNED)?", "SERIAL", line, flags=re.IGNORECASE)
            line = re.sub(r"\s+AUTO_INCREMENT\b", "", line, flags=re.IGNORECASE)
        else:
            line = re.sub(r"\b(?:tinyint|smallint|mediumint|int)(?:\(\d+\))?(?:\s+UNSIGNED)?", "INTEGER", line, flags=re.IGNORECASE)
            line = re.sub(r"\bbigint(?:\(\d+\))?(?:\s+UNSIGNED)?", "BIGINT", line, flags=re.IGNORECASE)

        line = re.sub(r"\b(?:longtext|mediumtext|tinytext)\b", "TEXT", line, flags=re.IGNORECASE)
        line = re.sub(r"\bdatetime(?:\(\d+\))?", "TIMESTAMP", line, flags=re.IGNORECASE)
        line = re.sub(r"\btimestamp\(\d+\)", "TIMESTAMP", line, flags=re.IGNORECASE)
        line = re.sub(r"\bdouble(?:\([^)]+\))?(?:\s+UNSIGNED)?", "DOUBLE PRECISION", line, flags=re.IGNORECASE)
        line = re.sub(r"\bfloat(?:\([^)]+\))?(?:\s+UNSIGNED)?", "REAL", line, flags=re.IGNORECASE)

        # Closing ) ENGINE = ...;
        if re.match(r"^\)\s*ENGINE\s*=", stripped, re.IGNORECASE):
            line = ");"

        out_lines.append(line)

    # Remove trailing comma before );
    for i in range(len(out_lines) - 1, 0, -1):
        if out_lines[i].strip() == ");":
            j = i - 1
            while j >= 0 and not out_lines[j].strip():
                j -= 1
            if j >= 0 and out_lines[j].rstrip().endswith(","):
                out_lines[j] = out_lines[j].rstrip()[:-1]
            break

    return "\n".join(out_lines)


def convert_sql(src_path: Path, dst_path: Path) -> None:
    text = src_path.read_text(encoding="utf-8")
    lines = text.splitlines()

    out = [
        "SET standard_conforming_strings = off;",
        "SET escape_string_warning = off;",
        "",
    ]

    i = 0
    n = len(lines)
    while i < n:
        line = lines[i]
        stripped = line.strip()

        if re.match(r"^SET\s+(NAMES|FOREIGN_KEY_CHECKS)\b", stripped, re.IGNORECASE):
            i += 1
            continue

        if re.match(r"^DROP\s+TABLE\s+IF\s+EXISTS\b", stripped, re.IGNORECASE):
            out.append(line.replace("`", '"'))
            i += 1
            continue

        if re.match(r"^CREATE\s+TABLE\b", stripped, re.IGNORECASE):
            block_lines = [line]
            while i + 1 < n and not re.match(r"^\)\s*ENGINE\s*=", lines[i].strip(), re.IGNORECASE):
                i += 1
                block_lines.append(lines[i])
            out.append(convert_create_block("\n".join(block_lines)))
            i += 1
            continue

        if re.match(r"^INSERT\s+INTO\b", stripped, re.IGNORECASE):
            idx = line.find("VALUES")
            if idx != -1:
                prefix = line[:idx].replace("`", '"')
                out.append(prefix + line[idx:])
            else:
                out.append(line)
            i += 1
            continue

        out.append(line)
        i += 1

    dst_path.parent.mkdir(parents=True, exist_ok=True)
    dst_path.write_text("\n".join(out) + "\n", encoding="utf-8")
    print(f"Converted {src_path.name} -> {dst_path}")


if __name__ == "__main__":
    base = Path(r"c:\Users\khang\Desktop\HocTap\Games\NRO\db")
    convert_sql(base / "mysql_source" / "nro_data2.sql", base / "pg_converted" / "nro_data2.pg.sql")
    convert_sql(base / "mysql_source" / "nro_acc2.sql", base / "pg_converted" / "nro_acc2.pg.sql")
