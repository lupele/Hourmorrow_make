"""Compact the four Blender glTF transfers into Unity mesh assets.
Inputs are GLB with Blender object matrices (Z up), normals, active vertex colors and UVs.
No external images, private source paths or animations are copied into the result.
"""
from pathlib import Path
import struct,json
def load_glb(filename):
    src=Path(filename).read_bytes()
    sig,version,size,n,typ=struct.unpack_from('<4sIIi4s',src)
    assert sig==b'glTF' and version==2 and size==len(src) and typ==b'JSON'
    head=json.loads(src[20:n+20])
    m,typ=struct.unpack_from('<I4s',src,n+20)
    assert typ==b'BIN\0'
    return head,memoryview(src)[n+28:n+28+m]
import numpy as np
import argparse, gzip, math
from collections import defaultdict

vertex = np.dtype([('p','<f4',(3,)),('n','<f2',(4,)),('c','u1',(4,)),('uv','<f2',(4,)),('prop','u1',(4,))])
assert vertex.itemsize == 36
def get_array(g,buf,i):
    a=g['accessors'][i]
    v=g['bufferViews'][a['bufferView']]
    assert v.get('buffer',0)==0 and 'sparse' not in a
    n=a['count']
    columns={'VEC2':2,'VEC3':3,'VEC4':4,'SCALAR':1}[a['type']]
    kind=np.dtype({5120:'i1',5121:'u1',5122:'<i2',5123:'<u2',5125:'<u4',5126:'<f4'}[a['componentType']])
    offset=v.get('byteOffset',0)+a.get('byteOffset',0)
    flat=np.ndarray(shape=(n,columns),dtype=kind,buffer=buf,offset=offset,strides=(v.get('byteStride',kind.itemsize*columns),kind.itemsize))
    if a.get('normalized'):flat=flat.astype(np.float32)/float(np.iinfo(kind).max)
    return flat

def transform(node):
    if 'matrix' in node:return np.array(node['matrix'],dtype=np.float64).reshape(4,4).T
    x,y,z,w=node.get('rotation',[0,0,0,1])
    mat=np.eye(4)
    mat[:3,:3]=np.array([
      [1-2*y*y-2*z*z,2*(x*y-z*w),2*(x*z+y*w)],
      [2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],
      [2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]
    ])*np.array(node.get('scale',[1,1,1]))
    mat[:3,3]=node.get('translation',[0,0,0])
    return mat

def family(mat,ob):
    m=mat.removeprefix('S42.')
    if m=='First light':return 30
    if m=='Bell islands':return 31
    if m=='Morning pool':return 32
    if m in ('Thin honey crystal','Oculus lens'):return 33
    if m=='Atelier Steam':return 34
    if m=='Amber mica':return 35
    if m in ('Alba limestone','Weathered foundation','Grove Stone','Carved travertine','Cream travertine','Tuff joints') or m.startswith('Flags '):return 1
    if m.startswith('Grove Leaf') or m in ('Atelier Olive','Atelier Sage','Atelier Fern shadow','Atelier Petals','Grove Anther','Grove Dust'):return 3
    if m in ('Grove Root','Grove Rind','Grove Branch','Grove Twig','Grove Tendril'):return 4
    if m in ('Walnut','Atelier Side grain','Atelier Oak','Atelier Heartwood','Atelier Walnut','Atelier Saw marks'):return 5
    if m in ('Atelier Linen','Atelier Ivory chime','Atelier Parchment','Atelier Pages','Atelier Calfskin'):return 6
    if m=='Graded sand':return 7
    if m in ('Glowing grains','Falling light'):return 8
    if m in ('Lantern fire','Lantern window','Amber mica'):return 9
    if m=='Atelier Luminous eyes':return 10
    if m=='Gate filament':return 11
    if m in ('Gilt ridges','Antique brass','Pale gold','Hammered orichalcum','Burnished bronze','Oxidized brass','Red brass'):return 2
    return 0

def group(tag,ob,k,p):
    if k==30:return 'Sky'
    if k==31:return 'Islands'
    if k==32:return 'Water'
    if k==33:return 'Crystal' if ob.startswith('Crystal') else 'Lens'+('West' if p[0]<0 else 'Desk')
    if k==34:return 'Steam'
    if k==35:return 'Mica'
    if tag=='Ground':
        if ob.startswith(('Core ','Console ','Bridge • buttress','Clockwork','Undercroft','Bridge • spire','Bridge • collar')):return 'Footing'
        if ob.startswith(('Oculus',)):return 'Repair'
        if ob.startswith(('Bench','Unsent')):return 'Bench'
        if ob.startswith(('Portal','Chapters','Passage','Gallery','Pharos')):return 'Chapters'
        if ob.startswith(('East','West')):return ob.split()[0]
        if ob.startswith(('Ring ','Landing','North path')):return 'Stone'+('W' if p[0]<0 else 'E')+('N' if p[2]>0 else 'S')
        if ob.startswith(('Well ','Compass','Path','Gate','Step ','Arrival','Island')):return 'Paving'
        return 'Parapets'
    if tag=='Dial':
        if ob.startswith('Atelier • Wick'):return 'Wick'
        if ob.startswith(('Atelier','Stitch','Loupe','Leaf •')):return 'Atelier'
        if ob.startswith(('Pool','Underwater','Coping','Basin')):return 'Pool'
        if ob.startswith(('Armillary','Orbit')):return 'Orbit'
        if k==8:return 'Light'
        if k==7:return 'Sand'
        return 'Clock'
    if tag=='Trees':
        sector=('W' if p[0]<0 else 'E')+('N' if p[2]>0 else 'S')
        return ('Blossom' if k==3 else ('Branches' if k==4 else 'Garden'))+sector
    return tag
def botanical_uv(target,triangles,label):
    # The leaf grids in the source mesh run from petiole to tip. Check each
    # connected island before mapping. Disconnected pistils have a different topology.
    count=len(target)
    links=np.concatenate([triangles[:,k] for k in (0,1,2)])
    dest=np.concatenate([triangles[:,k] for k in (1,2,0)])
    root=np.arange(count,dtype=np.int32)
    for j in range(14):
        prev=root.copy()
        np.minimum.at(root,links,root[dest])
        np.minimum.at(root,dest,root[links])
        root=root[root]
        if np.array_equal(prev,root):break
    counts=np.bincount(root,minlength=count)
    widths=counts[root]
    index=np.arange(count)-root
    uv=target['uv']
    def map_grid(n,rows,kind):
        template=[[0,0]]
        for x,y,width in rows:template.extend([[-width,y],[0,x],[width,y]])
        template.append([0,1])
        place(n,template,kind)
    def place(n,template,kind):
        mask=(widths==n)&(index<n)
        if not mask.any():return
        assert len(template)==n
        uv[mask,:2]=np.asarray(template,dtype=np.float32)[index[mask]]
        uv[mask,2]=kind
        uv[mask,3]=((root[mask]*97)%113)/113
    if label.endswith(('Bronze','Citrine','Unripe','Russet')):
        place(8,[(0,0),(-.084,.19),(.064,.19),(-1,.79),(-.47,1),(0,.86),(.51,.99),(.93,.81)],3)
    else:
        map_grid(20,[(.15,-.05,.19),(.12,.09,.69),(.31,.25,.93),(.49,.41,.64),(.56,.53,.95),(.67,.64,.44)],1)
        map_grid(14,[(.16,.12,.55),(.39,.30,1),(.62,.59,.87),(.79,.76,.47)],2 if label.endswith(('Silk','Foam')) else 1)
        map_grid(11,[(.19,.20,.68),(.52,.52,1.),(.79,.8,.61)],1)
        place(7,[(-.72,0),(.72,0),(-1,.41),(1,.41),(-.59,.77),(.59,.77),(0,1)],4)

def freeze(tag,source,palette):
    g,buf=load_glb(source/(tag+'.glb'))
    nodes=g['nodes']
    groups=defaultdict(list)
    count=0
    def visit(j,root):
        nonlocal count
        node=nodes[j]
        mat=root@transform(node)
        for child in node.get('children',[]):visit(child,mat)
        if 'mesh' not in node:return
        name=node['name']
        count+=1
        basis=mat[:3,:3]
        inv=np.linalg.inv(basis)
        flip=np.linalg.det(basis)>0 # XYZ -> XZY changes handedness.
        for prim in g['meshes'][node['mesh']]['primitives']:
            assert prim.get('mode',4)==4
            label=g['materials'][prim['material']]['name']
            raw=palette[label]
            kind=family(label,name)
            attr=prim['attributes']
            def arr(k):return get_array(g,buf,attr[k])
            xyz=arr('POSITION')@basis.T+mat[:3,3]
            p=xyz[:,[0,2,1]].astype('<f4')
            n=arr('NORMAL')@inv
            n/=np.maximum(np.linalg.norm(n,axis=1,keepdims=True),.00001)
            n=n[:,[0,2,1]]
            idx=get_array(g,buf,prim['indices']).reshape(-1,3).astype(np.int32)
            if flip:idx=idx[:,[0,2,1]]
            assert idx.min()>=0 and idx.max()<len(p)
            tri=p[idx]
            area=np.cross(tri[:,1]-tri[:,0],tri[:,2]-tri[:,0])
            valid=(area*area).sum(axis=1)>1e-20
            idx=idx[valid].copy()
            if not len(idx):continue
            data=np.zeros(len(p),dtype=vertex)
            data['p']=p
            data['n'][:,:3]=n
            data['n'][:,3]=1
            # The square root leaves more precision in shadow colors.
            base=np.array(raw[:4],dtype=np.float32)
            if kind in (30,31):base[:]=1
            if kind==33:base[3]=.178
            rgba=np.ones((len(p),4),dtype=np.float32)*base
            if 'COLOR_0' in attr:
                vc=arr('COLOR_0')
                rgba[:,:vc.shape[1]]*=vc
            data['c'][:,:3]=np.rint(np.sqrt(np.clip(rgba[:,:3],0,1))*255).astype('u1')
            data['c'][:,3]=np.rint(np.clip(rgba[:,3],0,1)*255).astype('u1')
            data['prop'][:]=[round(raw[4]*255),round(raw[5]*255),round(min(math.sqrt(max(0,raw[6])/16),1)*255),kind]
            for t in (0,1):
                if 'TEXCOORD_'+str(t) in attr:
                    uv=arr('TEXCOORD_'+str(t))
                    data['uv'][:,2*t]=uv[:,0]
                    data['uv'][:,2*t+1]=1.-uv[:,1]
            if kind==3 and label.startswith('S42.Grove Leaf') and not label.endswith('Pollen'):
                botanical_uv(data,idx,label)
            assert all(np.isfinite(data[x]).all() for x in ('p','n','uv'))
            groups[group(tag,name,kind,p.mean(axis=0))].append((data,idx))
    for i in g['scenes'][g.get('scene',0)]['nodes']:visit(i,np.eye(4))
    print(tag,'nodes',count,'groups',len(groups),flush=True)
    return groups
def combine(items):
    offset=0
    inds=[]
    for data,idx in items:
        inds.append(idx+offset)
        offset+=len(data)
    return np.concatenate([a for a,b in items]),np.concatenate(inds)
def main():
    args=argparse.ArgumentParser()
    args.add_argument('--source',type=Path,default=Path(__file__).resolve().parent.parent)
    args.add_argument('--output',type=Path,default=Path(__file__).resolve().parent/'Court')
    args.add_argument('--final',action='store_true')
    a=args.parse_args()
    a.output.mkdir(exist_ok=True,parents=True)
    palette=json.loads((a.source/'palette.json').read_text(encoding='utf-8-sig'))
    summary={}
    n,total=0,0
    path=a.source/'Dawn.meshdata'
    if a.final:
        ao=np.fromfile(a.source/'Dawn.ao',dtype='u1')
    else:
        stream=path.open('wb')
    for tag in ['Ground','Dial','Trees','Aerial']:
        groups=freeze(tag,a.source,palette)
        packed=[]
        for name,items in sorted(groups.items()):
            data,idx=combine(items)
            mask=np.unique(data['prop'][:,3])
            casts=mask.max()<30 and name!='Light'
            summary[tag+'/'+name]=[int(len(data)),int(len(idx)),bool(casts)]
            total+=len(idx)
            if casts:
                if a.final:
                    data['n'][:,3]=ao[n:n+len(data)].astype(np.float32)/255.
                else:
                    stream.write(struct.pack('<II',len(data),idx.size))
                    stream.write(np.column_stack((data['p'],data['n'][:,:3])).astype('<f4').tobytes())
                    stream.write(idx.astype('<i4').tobytes())
                n+=len(data)
            if a.final:packed.append((name,data,idx))
        if a.final:
            path=a.output/(tag+'.hmregion')
            with path.open('wb') as out,gzip.GzipFile(fileobj=out,mode='wb',compresslevel=5,mtime=0) as f:
                f.write(struct.pack('<4sII',b'HM42',1,len(packed)))
                for name,data,idx in packed:
                    pname=name.encode('ascii')
                    f.write(struct.pack('<B',len(pname))+pname+struct.pack('<II',len(data),idx.size))
                    f.write(data.tobytes())
                    f.write(idx.astype('<i4').tobytes())
            print(path.name,path.stat().st_size)
    if a.final:assert n==len(ao)
    else:stream.close()
    print('Triangles',total,'occlusion vertices',n)
    (a.source/'regions.json').write_text(json.dumps(summary,indent=2),encoding='utf8')
if __name__=='__main__':main()
