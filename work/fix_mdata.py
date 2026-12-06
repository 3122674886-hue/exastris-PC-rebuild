import io
p = r"D:\Desktop\ExAstris\work\mdata.py"
s = io.open(p, encoding="utf-8").read()
s = s.replace('self.fields_off, fbytes = H[30], H[31]', 'self.fields_off, fbytes = H[22], H[23]')
s = s.replace('self.params_off, pbytes = H[20], H[21]', 'self.params_off, pbytes = H[20], H[21]')
s = s.replace('return struct.unpack_from("<i", self.d, self.tdef(i) + 16)[0]',
              'v = struct.unpack_from("<i", self.d, self.tdef(i) + 20)[0]\n        return v if 0 <= v < self.n_types else -1')
io.open(p, "w", encoding="utf-8").write(s)
print("patched")
