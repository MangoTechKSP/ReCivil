"""Check both index formats without rewriting the distributed building catalogue."""
from math import cos, sin, tau
from re import search

from city_survey import candidate, encode


def check(size):
    # Every point of this gently scalloped curtain wall survives cm quantisation.
    def point(i):
        a = i * tau / size
        r = 30 + .9 * sin(9 * a)
        return {"lon": r * cos(a) / 111195, "lat": r * sin(a) / 111195}

    ring = [point(i) for i in range(size)]
    item = candidate({
        "id": 1, "tags": {"name": "Survey review", "building": "office",
                         "height": "144", "building:levels": "36"},
        "nodes": [*range(size), 0], "geometry": ring + [ring[0]],
    }, [])
    assert item is not None and len(item["poly"].exterior.coords) == size + 1
    row = encode(item, "Review")
    kind = "byte" if size <= 256 else "int"
    indices = search(r"new " + kind + r"\[\]\{([\d,]+)\}", row)
    assert indices is not None, "wrong index format"
    tris = list(map(int, indices[1].split(",")))
    assert len(tris) == 3 * (size - 2) and set(tris) == set(range(size))
    print("PASS", size, "survey vertices,", len(tris), kind, "indices")


if __name__ == "__main__":
    for count in (24, 39, 256, 257, 320, 960):
        check(count)
