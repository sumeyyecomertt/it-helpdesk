"""Turn .trx test result files into a Markdown summary for the GitHub Actions run page.

Usage: python3 trx_summary.py <results-directory>
Prints Markdown to stdout. Never fails the build itself: the Test step does that.
"""
import glob
import os
import sys
import xml.etree.ElementTree as ET

NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
MAX_MESSAGE = 500


def main(results_dir: str) -> None:
    files = sorted(glob.glob(os.path.join(results_dir, "**", "*.trx"), recursive=True))
    print("## Test results\n")
    if not files:
        print("No test result file was produced. The build or restore step probably failed; "
              "see the step logs above.")
        return

    total = passed = failed = skipped = 0
    failures = []
    for path in files:
        root = ET.parse(path).getroot()
        for r in root.iterfind(".//t:Results/t:UnitTestResult", NS):
            total += 1
            outcome = r.get("outcome", "")
            if outcome == "Passed":
                passed += 1
            elif outcome == "Failed":
                failed += 1
                msg = r.findtext("t:Output/t:ErrorInfo/t:Message", default="", namespaces=NS).strip()
                failures.append((r.get("testName", "?"), msg[:MAX_MESSAGE]))
            else:
                skipped += 1

    icon = "❌" if failed else "✅"
    print(f"{icon} **{passed} passed, {failed} failed, {skipped} skipped** (total {total})\n")
    print("| Result | Count |\n| --- | --- |")
    print(f"| Passed | {passed} |\n| Failed | {failed} |\n| Skipped | {skipped} |\n")

    if failures:
        print("### Failed tests\n")
        for name, msg in failures:
            print(f"<details><summary><code>{name}</code></summary>\n")
            print("```text\n" + (msg or "(no message)") + "\n```\n</details>\n")

    print("The full .trx report and coverage file are in the **test-results** artifact of this run.")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "TestResults")