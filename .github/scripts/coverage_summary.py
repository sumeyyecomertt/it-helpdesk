"""IHD-60: turn Cobertura coverage files into a Markdown summary for the GitHub Actions run page.

Usage: python3 coverage_summary.py <results-directory>
Shows the line coverage of HelpDesk.Core and one row per source file.
Prints Markdown to stdout. Never fails the build itself.
"""
import glob
import os
import sys
import xml.etree.ElementTree as ET

PACKAGE = "HelpDesk.Core"
TARGET = 80.0


def main(results_dir: str) -> None:
    files = sorted(glob.glob(os.path.join(results_dir, "**", "coverage.cobertura.xml"), recursive=True))
    print("## Code coverage (HelpDesk.Core)\n")
    if not files:
        print("No coverage file was produced. The build or test step probably failed; see the step logs above.")
        return

    # file name -> {line number: hits}; merged over all coverage files
    lines_by_file: dict[str, dict[int, int]] = {}
    for path in files:
        root = ET.parse(path).getroot()
        for package in root.iter("package"):
            if package.get("name") != PACKAGE:
                continue
            for cls in package.iter("class"):
                file_lines = lines_by_file.setdefault(cls.get("filename", "?"), {})
                for line in cls.iter("line"):
                    number = int(line.get("number", "0"))
                    hits = int(line.get("hits", "0"))
                    file_lines[number] = max(file_lines.get(number, 0), hits)

    valid = sum(len(lines) for lines in lines_by_file.values())
    covered = sum(1 for lines in lines_by_file.values() for hits in lines.values() if hits > 0)
    if valid == 0:
        print(f"No lines of {PACKAGE} were found in the coverage files.")
        return

    percent = 100.0 * covered / valid
    icon = "✅" if percent >= TARGET else "⚠️"
    print(f"{icon} **Line coverage: {percent:.1f}%** ({covered} of {valid} lines) · project target: {TARGET:.0f}%\n")
    print("| File | Line coverage | Covered / lines |\n| --- | --- | --- |")
    for name in sorted(lines_by_file):
        lines = lines_by_file[name]
        file_covered = sum(1 for hits in lines.values() if hits > 0)
        file_percent = 100.0 * file_covered / len(lines) if lines else 100.0
        short = name.replace("\\", "/").split("HelpDesk.Core/")[-1]
        print(f"| `{short}` | {file_percent:.1f}% | {file_covered} / {len(lines)} |")
    print("\nScope: `HelpDesk.Core` only; `HelpDesk.Api` and `HelpDesk.Tests` are not measured (see README, \"Code coverage\").")
    print("The full HTML report is in the **coverage-report** artifact of this run.")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "TestResults")
