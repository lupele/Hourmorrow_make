from pathlib import Path
import numpy as np, gzip, struct, sys
src=Path(sys.argv[1]) if len(sys.argv)>1 else Path(__file__).resolve().parent.parent
dest=Path(sys.argv[2]) if len(sys.argv)>2 else Path(__file__).resolve().parent/'Court'
for label,source,count,col,ty in [('Sun','Dawn.sun',3584,1,'<u2'),('Floor','Dawn.floor',1792,2,'u1')]:
    values=np.fromfile(src/source,dtype=ty).reshape(count,count,col)
    print(label,values.max(),values.min(),values.mean((0,1)))
    delta=np.diff(values,axis=1,prepend=np.zeros((count,1,col),dtype=ty))
    assert np.array_equal(np.cumsum(delta,axis=1,dtype=ty),values)
    with open(dest/(label+'.hmlight'),'wb') as stream,gzip.GzipFile(fileobj=stream,mode='wb',mtime=0,compresslevel=5) as z:
        z.write(struct.pack('<4sii',b'HM42',count,col))
        z.write(delta.tobytes())
    print((dest/(label+'.hmlight')).stat().st_size)
