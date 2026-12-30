"""Check the night beacon envelope directly against the City shader constants."""
from pathlib import Path
import math
import re


def smooth(a, b, x):
    t = min(1, max(0, (x - a) / (b - a)))
    return t*t*(3 - 2*t)


def check():
    shader = (Path(__file__).resolve().parents[1] / 'Unity/Assets/City.shader').read_text('utf8')
    section = ''.join(shader.split()).split('if(style==58){', 1)[1]
    def parse(expr):
        match = re.search(expr.replace('NVAL', r'([0-9.]+)'), section)
        if not match:
            raise ValueError(f'Beacon expression missing: {expr}')
        return tuple(map(float, match.groups()))

    hz, phases = parse(r'floatbeat=frac\(NVAL\*_Time.y\+tag.x/NVAL\)')
    start, rise, fall, end = parse(r'floatflash=smoothstep\(NVAL,NVAL,beat\)\*\(1-smoothstep\(NVAL,NVAL,beat\)\)')
    low, high = parse(r'floatpower=flash\*smoothstep\(NVAL,NVAL,_Night\)\*_Intensity\*v.color.a')
    assert phases == 64 and hz == .5 and 0 <= low < high <= 1
    assert all(math.isclose(point/hz, seconds) for point, seconds in
               zip((start, rise, fall, end), (0, .056, .354, .480)))

    def light(seconds, phase, night=1, intensity=1):
        t = (hz*seconds + phase/phases) % 1
        pulse = smooth(start, rise, t) * (1-smooth(fall, end, t))
        return pulse * smooth(low, high, night) * intensity

    for phase in range(int(phases)):
        origin = (-phase/phases % 1) / hz
        assert light(origin, phase) == 0
        assert light(origin+.2, phase) == 1
        assert light(origin+.2, phase, 0) == light(origin+.2, phase, 1, 0) == 0
        assert 0 < light(origin+.2, phase, (low+high)/2) < 1
        cycle = [light(ms/1000, phase) for ms in range(2000)]
        assert sum(v > .5 >= cycle[i-1] for i, v in enumerate(cycle)) == 1
        assert all(abs(v - light(2+i/1000, phase)) < 1e-12 for i, v in enumerate(cycle))
    print('PASS 64 phases, 2000 ms cycle, one 480 ms envelope, dusk and power gates')


if __name__ == '__main__':
    check()
