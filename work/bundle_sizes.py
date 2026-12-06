import sys, os
WORK = r"D:\Desktop\ExAstris\work"
sys.path.insert(0, WORK)
import export

jobs = sorted(export.collect())
print("total", len(jobs))
sizes = [os.path.getsize(j[0]) for j in jobs]
sizes_sorted = sorted(sizes)
import statistics
print("sum %.2f GB" % (sum(sizes) / 1e9))
print("median %.1f KB  p90 %.1f KB  p99 %.1f MB  max %.1f MB" % (
    sizes_sorted[len(sizes) // 2] / 1e3, sizes_sorted[int(len(sizes) * .9)] / 1e3,
    sizes_sorted[int(len(sizes) * .99)] / 1e6, sizes_sorted[-1] / 1e6))
print("bundles > 10MB:", sum(1 for s in sizes if s > 10e6), " > 50MB:", sum(1 for s in sizes if s > 50e6))
for idx in (8100, 8103, 8106):
    if idx < len(jobs):
        j = jobs[idx]
        print(idx, "%.2f MB" % (os.path.getsize(j[0]) / 1e6), j[1][:100])
big = sorted(jobs, key=lambda j: -os.path.getsize(j[0]))[:8]
print("largest:")
for j in big:
    print("  %.1f MB %s" % (os.path.getsize(j[0]) / 1e6, j[1][:100]))
