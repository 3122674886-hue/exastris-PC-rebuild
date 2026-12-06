import io
p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()
s = s.replace('''            items = []
            for _ in range(n):
                items.append(self.decode_at_ptr(r, data, depth))
            return items''','''            items = []
            for _ in range(n):
                items.append(self.decode_at_obj(r, data, depth))
            return items''')
s = s.replace('''        if sw == 0x0F:  # PTR
            return {"$ptr": self.decode_at_ptr(r, data, depth)}''','''        if sw == 0x0F:  # PTR
            return {"$ptr": self.decode_at_obj(r, data, depth)}''')
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
