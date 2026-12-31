"""Check the red and white beacon envelopes directly against the City shader constants."""
from pathlib import Path
import math
import re


def smooth(a, b, x):
    t = min(1, max(0, (x - a) / (b - a)))
    return t*t*(3 - 2*t)


def check_sampling(shader):
    """Move a lens across a pixel with the peak of its pulse held fixed."""
    compact = ''.join(shader.split())
    vertex = compact.split('if(style==58){', 1)[1].split('o.local=float3(corner,power);', 1)[0]
    fragment = compact.split('if(kind==58){', 1)[1].split('return;', 1)[0]
    for expr in ('UnityObjectToViewPos(lens).z', 'floatradiusPx=min(1.5,size/pixel);',
                 'float2(radiusPx,1-smoothstep(1,1.5,radiusPx))', 'size=max(size,1.5*pixel);'):
        assert expr in vertex, expr
    for expr in ('floatradiusPx=p.x;', 'floatscale=1.5/max(1,radiusPx);', 'r2*=scale*scale;',
                 'float2d=abs(i.local.xy)*1.5;', 'float2a=max(0,1.5-d),b=max(0,.5-d);',
                 'float2w=.5*a*a-1.5*b*b;', 'disc*=step(r2,.98);',
                 'half3(6.546,.25238,.06267)*(radiusPx*radiusPx*w.x*w.y)',
                 'lerp(disc,spot,p.y)', 'w=lerp(saturate(1-d),w,smoothstep(.5,.95,radiusPx));',
                 'clip(light.r*lerp(1,max(.4,saturate(i.local.z)),p.y)-.008);', 'o.Emission=i.local.z*light;'):
        assert expr in fragment, expr

    def weight(x):
        x = abs(x)
        return .5*max(0, 1.5-x)**2 - 1.5*max(0, .5-x)**2

    def disc(r2):
        if r2 > .98:
            return 0
        return 2.9*(.08+.92*(1-smooth(.12, 1, r2))) + 2.1*(1-smooth(.015, .33, r2))

    # Integral of a smoothstep over squared radius, including the outer clip.
    t = .02/.88
    rim = math.pi*(.08*.98 + .92*(.56 - .88*(t**3-.5*t**4)))
    core = math.pi*(.015+.33)*.5
    for r, c, expected in ((2.9, 2.1, 6.546), (.022, .39, .25238), (.006, .095, .06267)):
        assert abs(r*rim+c*core-expected) < .00003
    samples = [i/32 for i in range(32)]
    for x in samples:
        assert abs(sum(weight(i-x) for i in range(-1, 3))-1) < 1e-9
    for radius in (.125, .18, .25, .33, .5, .67, .75, .9, 1, 1.125, 1.25, 1.375, 1.5, 1.6, 2.2):
        blend = 1-smooth(1, 1.5, radius)
        def sample(x):
            t = smooth(.5, .95, radius)
            return t*weight(x) + (1-t)*max(0, 1-abs(x))
        totals = []
        tail = []
        for x in samples:
            for y in samples:
                total = dim = 0
                for i in range(-2, 4):
                    for j in range(-2, 4):
                        d2 = (i-x)**2 + (j-y)**2
                        if d2 > 2*max(1.5, radius)**2:
                            continue
                        before = disc(d2/(radius*radius))
                        spot = 6.546*radius**2*sample(i-x)*sample(j-y)
                        light = (1-blend)*before + blend*spot
                        if radius <= .5 and abs(i-x) >= 1:
                            assert light == 0
                        if light*(1-.6*blend) >= .008:
                            dim += .1*light
                        if light < .008:
                            light = 0
                        if radius >= 1.5:
                            assert light == before
                        total += light
                totals.append(total)
                tail.append(dim)
        assert min(totals) > 0 and min(tail) > 0
        if radius <= 1:
            assert max(totals) - min(totals) < .048
            assert abs(sum(totals)/len(totals) - 6.546*radius**2) < .024
    print('PASS 15 projected radii, 1024 subpixel positions each, far light energy and near disc parity')


def check_exposure(section, period, short, long, slots):
    # Compare the vertex integral with independent samples of the original
    # waveform. Use real frame lengths, including a paused clock and a hitch.
    for expr in ('floatexposure=clamp(unity_DeltaTime.x,0,.5)/(1.5*width);',
                 'if(exposure>.001){', 'float2t=saturate(float2(u,u-exposure));',
                 'float2rise=saturate(t/.12);', 'float2fall=saturate((t-.38)/.62);',
                 'float2area=.12*rise*rise*rise*(1-.5*rise)+max(t-.12,0)-.62*fall*fall*fall*(1-.5*fall);',
                 'power=saturate((area.x-area.y)/exposure);', 'power*=lerp(1.5,1,smoothstep(.65,.9,_Night))'):
        assert expr in section, expr

    def pulse(u):
        return smooth(0, .12, u)*(1-smooth(.38, 1, u))

    def area(t):
        t = min(1, max(0, t))
        a, b = min(1, t/.12), max(0, (t-.38)/.62)
        return .12*a**3*(1-.5*a) + max(t-.12, 0) - .62*b**3*(1-.5*b)

    def frame(u, dt):
        if dt <= .001:
            return pulse(u)
        return min(1, max(0, (area(u)-area(u-dt))/dt))

    for i in range(121):
        x = i/100
        assert frame(x, 0) == pulse(x)
        for span in (.02, .19, .8, 1.2, 2.1):
            reference = sum(pulse(x-span*(j+.5)/1000) for j in range(1000))/1000
            assert abs(frame(x, span)-reference) < .000003
    misses = 0
    for width in (short, (short+long)/2, long):
        assert period*(1-width) > .5
        for fps in (6, 8, 10, 12, 16, 20, 24, 30, 60, 90, 120, 144, 240, 0):
            intervals = [1/fps]*round(fps*period) if fps else [.5, .17, .003, .027, .4, .32, .08]
            assert math.isclose(sum(intervals), period)
            for slot in range(int(slots)):
                now = total = peak = old_peak = 0
                for dt in intervals:
                    now += dt
                    u = ((now/period + slot/slots) % 1)/width
                    v = frame(u, dt/(period*width))
                    peak, old_peak = max(peak, v), max(old_peak, pulse(u))
                    total += v*dt
                if width == short and fps == 10 and old_peak < .003:
                    misses += 1
                assert peak > .04
                assert abs(total-.63*width*period) < 1e-9, (width, fps, slot, total)
    assert misses == 17
    print('PASS 64 slots at 6 to 240 fps and uneven cadence, 10 fps daylight misses 17 to 0')


def check():
    shader = (Path(__file__).resolve().parents[1] / 'Unity/Assets/City.shader').read_text('utf8')
    check_sampling(shader)
    section = ''.join(shader.split()).split('if(style==58){', 1)[1]
    def parse(expr):
        match = re.search(expr.replace('NVAL', r'([0-9.]+)'), section)
        if not match:
            raise ValueError(f'Beacon expression missing: {expr}')
        return tuple(map(float, match.groups()))

    assert 'lerp(.06,.42,max(0,tag.y))' in section
    assert 'floatsize=clamp(1.6*pixel,aperture,5);' in section
    slope, small, large, landmark = parse(r'floataperture=tag.y<0\?clamp\(range\*NVAL,NVAL,NVAL\):NVAL;')
    assert small == .032 and large == landmark == .18 and slope == .002
    for height in (720, 1080, 2160):
        previous = math.inf
        for metres in range(1, 501):
            pixel = 2*metres*math.tan(math.pi/6)/height
            aperture = max(small, min(large, slope*metres))
            size = max(1.6*pixel, aperture)
            assert size/pixel <= previous+1e-6
            if metres >= 90:
                assert math.isclose(size, max(1.6*pixel, landmark))
            previous = size/pixel
    print('PASS compact roof aperture, monotonic angular width, distant profile and landmark parity')
    hz, phases = parse(r'floatbeat=frac\(NVAL\*_Time.y\+tag.x/NVAL\)')
    start, rise, fall, end = parse(r'floatflash=smoothstep\(NVAL,NVAL,beat\)\*\(1-smoothstep\(NVAL,NVAL,beat\)\)')
    low, high = parse(r'floatpower=flash\*smoothstep\(NVAL,NVAL,_Night\)\*_Intensity\*v.color.a')
    assert phases == 64 and hz == .5 and 0 <= low < high <= 1
    assert all(math.isclose(point/hz, seconds) for point, seconds in
               zip((start, rise, fall, end), (0, .056, .354, .480)))

    # A white high-intensity strobe has its own clock. The model chooses
    # pulse lengths within the L-856 ranges, independent of the red circuit.
    period, slots = parse(r'floatcycle=frac\(_Time.y/NVAL\+tag.x/NVAL\)')
    short, long, dusk, dark = parse(r'floatwidth=lerp\(NVAL,NVAL,smoothstep\(NVAL,NVAL,_Night\)\)')
    on, up, down, off = parse(r'power=smoothstep\(NVAL,NVAL,u\)\*\(1-smoothstep\(NVAL,NVAL,u\)\)')
    assert 'if(v.color.b>.5)' in section and 'if(i.tint.b>.5)' in section
    assert 'floatu=cycle/width;' in section and 'lerp(1.5,1,smoothstep(.65,.9,_Night))*_Intensity*v.color.a' in section
    check_exposure(section, period, short, long, slots)
    assert 60/period == 40 and slots == phases and 0 == on < up < down < off == 1
    assert 0 < short*period < .1 and .1 <= long*period <= .25 and 0 < dusk < dark <= 1
    for night in (0, .5, .8, 1):
        scale = smooth(dusk, dark, night)
        width = short + (long-short)*scale
        def xenon(seconds, slot, gain=1, alpha=1):
            u = ((seconds/period + slot/slots) % 1) / width
            return smooth(on, up, u) * (1-smooth(down, off, u)) * (1.5-.5*scale) * gain * alpha
        for slot in range(64):
            peak = (-slot/slots + width*(up+down)*.5) * period
            assert xenon(peak, slot) >= 1
            assert xenon(peak, slot, 0) == xenon(peak, slot, 1, 0) == 0
            cycle = [xenon(ms/1000, slot) for ms in range(1500)]
            assert sum(v > .5 >= cycle[i-1] for i, v in enumerate(cycle)) == 1
            assert all(abs(v-xenon(period+i/1000, slot)) < 1e-11 for i, v in enumerate(cycle))
    print('PASS white strobe, 40 flashes per minute, 75/180 ms day/night, gain and power gates')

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
