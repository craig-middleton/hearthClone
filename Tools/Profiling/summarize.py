"""Write per-run phase and call summaries next to the raw profiling CSVs."""
from collections import defaultdict
import csv
import math
from pathlib import Path
import statistics
import sys


def summarize(folder):
    groups = defaultdict(list)
    frames = set()
    with (folder / "samples.csv").open() as source:
        for row in csv.DictReader(source):
            key = row['phase'], row['metric']
            # GC.Alloc is a separate diagnostic marker with platform-specific units.
            if key[1] == 'gcEvents':
                continue
            groups[key].append((float(row['ms']), int(row['bytes']), int(row['collections'])))
            if key[1] == 'frame':
                frame = int(row['frame'])
                if frame in frames:
                    raise ValueError(f'Duplicate frame {frame}')
                frames.add(frame)
    if not frames:
        raise ValueError('No frame samples')
    with (folder / "summary.csv").open('w', newline='') as dest:
        out = csv.writer(dest, lineterminator='\n')
        out.writerow(['phase', 'metric', 'n', 'median_ms', 'p95_ms', 'max_ms', 'mean_ms',
                      'median_KiB', 'mean_KiB', 'collections', 'over_16.67ms'])
        for (phase, metric), rows in sorted(groups.items()):
            times, sizes, collections = zip(*rows)
            memory = ['', '']
            if metric == 'frame':
                memory = [f'{statistics.median(sizes)/1024:.1f}', f'{statistics.mean(sizes)/1024:.1f}']
            out.writerow([phase, metric, len(rows), f'{statistics.median(times):.3f}',
                          f'{sorted(times)[math.ceil(.95 * len(rows)) - 1]:.3f}', f'{max(times):.3f}',
                          f'{statistics.mean(times):.3f}', *memory, sum(collections),
                          sum(t > 1000/60 for t in times)])


if __name__ == '__main__':
    if len(sys.argv) < 2:
        raise SystemExit('Usage: python3 summarize.py OUTPUT/run1 [OUTPUT/run2 ...]')
    for arg in sys.argv[1:]:
        summarize(Path(arg))
