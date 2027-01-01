"""Nine more drawings of every unit of ours, for choosing. Usage:
python tools/unit_art/more.py <Civ 1 folder> <output folder, OUTSIDE the repo>
Reads more_*.txt: "= Unit [round]" begins a unit, "@ name" a drawing, "@% name" one drawn by halves
(7 columns, the last is the middle). A drawing that begins with a blank row writes it as dots."""
import glob, os, sys
import sheet

def read(path):
    units = []
    for line in open(path, encoding='utf-8'):
        line = line.rstrip('\n')
        if not line or line[0] == '#': continue
        if line[0] == '=': units.append((line[2:], []))
        elif line[0] == '@': units[-1][1].append((line[1] == '%', line.split(' ', 1)[1], []))
        else: units[-1][1][-1][2].append(line)
    out = []
    for unit, drawings in units:
        disc = unit.endswith(' round'); done = []
        for half, name, rows in drawings:
            if half:
                assert all(len(r) == 7 for r in rows), (unit, name, [r for r in rows if len(r) != 7])
                rows = [r + r[-2::-1] for r in rows]
            assert all(len(r) <= 13 for r in rows) and len(rows) <= 13, (unit, name, len(rows), [r for r in rows if len(r) > 13])
            if disc: rows += ['.' * 13] * (13 - len(rows))
            done.append((name, [r.ljust(13, '.') for r in rows], disc))
        out.append((unit.replace(' round', ''), done))
    return out

if __name__ == '__main__':
    here = os.path.dirname(os.path.abspath(__file__))
    for path in sorted(glob.glob(os.path.join(here, 'more_*.txt'))):
        if len(sys.argv) > 3 and sys.argv[3] not in path: continue
        for unit, drawings in read(path):
            text = ''.join(f'@ {i + 1} {n}{" round" if d else ""}\n' + '\n'.join(r) + '\n\n' for i, (n, r, d) in enumerate(drawings))
            tmp = os.path.join(here, '_more.tmp'); open(tmp, 'w', encoding='utf-8').write(text)
            sys.argv = [sys.argv[0], sys.argv[1], sys.argv[2], *sys.argv[3:4]]
            keep = sys.argv; sys.argv = ['sheet.py', keep[1], os.path.join(keep[2], unit + '.png'), '_more.tmp', '3']
            try: sheet.main()
            finally: sys.argv = keep; os.remove(tmp)
            print(unit, len(drawings))
