"""Shared helpers: the text a reviewer model is shown, and source wrapping."""
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SHOWN = ROOT / "ReviewSet" / "Shown"
TWINS = ROOT / "ReviewSet.Tests" / "Twins"


def display(path: Path) -> str:
    """The class body of a method file, dedented: exactly what the model sees (before line numbers)."""
    lines = path.read_text().split("\n")
    start = lines.index("{") + 1
    end = len(lines) - 1 - lines[::-1].index("}")
    return "\n".join(l[4:] if l.startswith("    ") else l for l in lines[start:end])


def wrap(namespace: str, mid: str, body: str) -> str:
    inner = "\n".join(("    " + l) if l else "" for l in body.split("\n"))
    return f"namespace {namespace};\n\npublic static class {mid}\n{{\n{inner}\n}}\n"
