import urllib.request, ssl, socket, time
urls = ["https://www.baidu.com", "http://www.baidu.com", "https://gitee.com", "https://pypi.org/simple/",
        "https://files.pythonhosted.org", "http://mirrors.aliyun.com/pypi/simple/",
        "https://mirrors.tuna.tsinghua.edu.cn/pypi/web/simple/", "https://registry.npmmirror.com"]
ctx = ssl.create_default_context()
ctx.check_hostname = False
ctx.verify_mode = ssl.CERT_NONE
for u in urls:
    t = time.time()
    try:
        r = urllib.request.urlopen(u, timeout=8, context=ctx)
        print(f"OK   {r.status} {u}  ({time.time()-t:.1f}s)")
    except Exception as e:
        print(f"FAIL {u}: {type(e).__name__} {str(e)[:90]}")
