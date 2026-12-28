"""Show model coverage without treating a map record or a triangle count as approval."""
import argparse
import csv
from collections import Counter
from pathlib import Path

from architecture_review import catalog, register

ROOT = Path(__file__).resolve().parents[1]
FLAGSHIPS = ("Shanghai", "New York", "Hong Kong", "Singapore", "Dubai")
FIRST = (*FLAGSHIPS, "Beijing", "Tokyo", "London", "Paris", "Rio de Janeiro")


def read(file):
    with (ROOT / "Checks" / file).open(encoding="utf-8-sig", newline="") as f:
        yield from csv.DictReader(f, delimiter="\t" if file.endswith(".tsv") else ",")


def progress():
    status = {key: state for key, state, _, _ in register(
        catalog(), read("architecture.tsv")) if key.startswith("landmark/")}
    inventory = {row["id"]: row for row in read("landmarks.csv")}
    sources = list(read("buildings.csv"))
    surveyed = Counter(row["city"] for row in sources)
    survey_ids = {row["id"] for row in sources}
    cities = set(surveyed).union(FIRST, ("Rome", "Cairo"))
    if len(survey_ids) != len(sources) or not survey_ids.issubset(inventory):
        raise ValueError("Duplicate or missing survey record")
    nominated, reviewed, used = Counter(), Counter(), set()
    near, distant = Counter(), Counter()
    for row in read("city-buildings.tsv"):
        key, city = row["id"], row["city"]
        if key not in inventory or key in used or city not in cities:
            raise ValueError("Unknown city or duplicate/missing model " + city + "/" + key)
        used.add(key)
        nominated[city] += 1
        model = inventory[key]
        # The near column already includes the transparent subset.
        near[city] += int(model["near"])
        distant[city] += int(model["far"])
        if status["landmark/" + key] == "reviewed":
            reviewed[city] += 1
    for city in (*FIRST, *sorted(cities.difference(FIRST))):
        needed = 150 if city in FLAGSHIPS else 100
        yield (city, needed, surveyed[city], nominated[city], reviewed[city],
               max(0, needed - reviewed[city]), near[city], distant[city])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--require-targets", action="store_true")
    args = parser.parse_args()
    rows = list(progress())
    target = ROOT / ".work/review/city-progress.tsv"
    target.parent.mkdir(parents=True, exist_ok=True)
    with target.open("w", encoding="utf-8", newline="") as f:
        out = csv.writer(f, delimiter="\t", lineterminator="\n")
        out.writerow("city target surveyed candidates reviewed remaining near_triangles far_triangles".split())
        out.writerows(rows)
    for city, goal, _, candidates, reviewed, _, _, _ in rows[:len(FIRST)]:
        print(f"{city:<20} {candidates:>4} candidates   {reviewed:>3}/{goal} reviewed")
    remaining = sum(row[5] for row in rows)
    print(f"{len(rows)} cities, {sum(row[3] for row in rows)} named building candidates, "
          f"{remaining} reviews or models still needed. Details in {target}")
    if args.require_targets and remaining:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
