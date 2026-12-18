"""Run from project root. Static checks require PyYAML and fontTools."""
from collections import Counter, deque
from functools import lru_cache
from pathlib import Path
import math
import re
import yaml
from fontTools.ttLib import TTFont

root = Path("Assets/JANBAdvanced")
def parse(path):
    data = path.read_text()
    docs = re.split(r"^--- !u!\d+ &(\d+).*\n", data, flags=re.M)
    ids = list(map(int, docs[1::2]))
    assert len(ids)==len(set(ids)), path
    values = [next(iter(v.values())) for v in yaml.load_all(
        "---\n".join(docs[2::2]), Loader=yaml.CSafeLoader)]
    for local in re.findall(r"\{fileID: (-?\d+)\}", data):
        assert int(local) in ids or local=="0", (path,local)
    return dict(zip(ids,values))

guids={}
for p in [root,*root.rglob("*")]:
    if p.suffix==".meta": continue
    meta=Path(str(p)+".meta").read_text()
    guid=re.search(r"^guid: (\w+)",meta,re.M)[1]
    assert guid not in guids
    guids[guid]=p

for meta in Path("Assets").rglob("*.meta"):
    if root not in meta.parents:
        g=re.search(r"^guid: (\w+)",meta.read_text(),re.M)
        if g:guids[g[1]]=meta
for path in root.rglob("*"):
    if path.suffix not in [".prefab",".asset",".unity",".meta"]:continue
    for g in re.findall(r"guid: (\w{32})",path.read_text()):
        assert g in guids or g.startswith("0000000000000000"),(path,g)
    if path.suffix==".prefab":parse(path)

# Unity derives local IDs for instantiated children by XOR with the
# PrefabInstance ID. Checking only the written YAML anchors misses collisions.

@lru_cache(None)
def expanded_ids(path):
    content=path.read_text()
    regular=set(map(int,re.findall(r"^--- !u!\d+ &(-?\d+)$",content,re.M)))
    stripped={}
    for fid,block in re.findall(r"^--- !u!\d+ &(-?\d+) stripped\n(.*?)(?=^--- |\Z)",content,re.S|re.M):
        obj=next(iter(yaml.safe_load(block).values()))
        owner=obj["m_PrefabInstance"]["fileID"]
        source=obj["m_CorrespondingSourceObject"]
        stripped.setdefault(owner,[]).append((int(fid),source))
    for instance,block in re.findall(r"^--- !u!1001 &(\d+)\n(.*?)(?=^--- |\Z)",content,re.S|re.M):
        owner=int(instance)
        source=yaml.safe_load(block)["PrefabInstance"]["m_SourcePrefab"]
        asset=guids[source["guid"]]
        links=stripped.pop(owner,[])
        assert links and all(link["guid"]==source["guid"] for _,link in links),(path,owner)
        # FBX subassets are generated at import. Only referenced source
        # transforms are available for these models outside the Editor.
        referenced={link["fileID"] for _,link in links}
        children=expanded_ids(asset) if asset.suffix==".prefab" else referenced
        assert referenced <= children,(asset,referenced-children)
        for child in sorted(children):
            derived=(owner ^ child) & 0x7fffffffffffffff
            assert derived and derived not in regular, (path,asset,owner,child,derived)
            regular.add(derived)
    assert not stripped,(path,stripped.keys())
    return regular

for asset in sorted([*root.rglob("*.unity"),*root.rglob("*.prefab")]):
    expanded_ids(asset)
print("Prefab instance ID expansion passed")

font=TTFont(root/"Resources/AdventureTC.ttf").getBestCmap()
for path in (root/"Scripts").glob("*.cs"):
    assert all(ord(c) in font for c in path.read_text() if ord(c)>=128),path

configs=[parse(root/f"Resources/Mode{i}.asset")[11400000] for i in range(3)]
for c,goal in zip(configs,[(150,5,6,100,30),(100,10,12,200,18),(75,15,18,350,10)]):
    assert (c['health'],sum(c['targetCounts'].values()),c['robots'],c['bossHealth'],c['buffSeconds'])==goal

# 0.5m grid, standing capsule clearance. Count walls and solid scenery, open
# gates when testing their downstream objectives. Ignore removable pickups.
def flood(spawn,boxes,w,d,closed):
    blocked=set()
    for x,z,r,s,gate in boxes:
        if gate and gate not in closed:continue
        for a in range(math.ceil((x-r-.34)*2),math.floor((x+r+.34)*2)+1):
            for b in range(math.ceil((z-s-.34)*2),math.floor((z+s+.34)*2)+1):
                blocked.add((a,b))
    pt=tuple(round(v*2) for v in spawn)
    assert pt not in blocked,pt
    found={pt}
    queue=deque(found)
    while queue:
        x,z=queue.popleft()
        for a,b in [(x-1,z),(x+1,z),(x,z-1),(x,z+1)]:
            if abs(a)<w and abs(b)<d and (a,b) not in found and (a,b) not in blocked:
                found.add((a,b))
                queue.append((a,b))
    return found

for path in sorted((root/"Scenes").glob("*.unity")):
    docs=parse(path)
    info=next(x for x in docs.values() if "mapSize" in x)
    level=info["level"]
    print(path.stem,len(docs),"records")
    assert len([x for x in docs.values() if x.get("m_TagString")=="MainCamera"])==1
    if level not in range(1,5): continue
    w,d=info["mapSize"].values()
    # A real imported model must be linked beneath each placement pivot.
    district=next(o for o in docs.values() if o.get("m_Name")=="Districts")
    def children_of(t):
        return [docs[item["fileID"]] for item in t["m_Children"]]
    district_transform=docs[district["m_Component"][0]["component"]["fileID"]]
    expected=Counter()
    import csv
    with open("Docs/Placements.csv") as f:
        for row in csv.DictReader(f):
            if int(row["Level"])==level:expected[row["FBX"]]+=1
    actual=Counter()
    for room in children_of(district_transform):
        for slot in children_of(room):
            pivot,=children_of(slot)
            link,=children_of(pivot)
            asset=guids[link["m_CorrespondingSourceObject"]["guid"]]
            assert asset.name.endswith(".fbx.meta"),asset
            actual[str(asset.with_suffix(""))]+=1
            if actual[str(asset.with_suffix(""))]>1:continue
            importer=yaml.safe_load(asset.read_text())["ModelImporter"]
            assert importer["externalObjects"],asset
            for remap in importer["externalObjects"]:
                mat=guids[remap["second"]["guid"]]
                body=mat.read_text()
                assert "guid: 933532a4fcc9baf4fa0491de14d08ed7" in body,mat
                for texture in re.findall(r"m_Texture: \{fileID: 2800000, guid: (\w+)",body):
                    assert guids[texture].with_suffix("").is_file(),mat
    assert expected==actual and actual,(level,expected-actual,actual-expected)
    print(" ",sum(actual.values()),"linked environment models")
    coords={}
    boxes=[]
    totals=Counter()
    for obj in docs.values():
        if "m_Component" not in obj:continue
        t,*parts=[docs[a["component"]["fileID"]] for a in obj["m_Component"]]
        x,y,z=t["m_LocalPosition"].values()
        if obj["m_Name"] in ["Baby","Babysitter"] and not t["m_Father"]["fileID"]:spawn=x,z
        node=next((a for a in parts if "key" in a),None)
        col=next((a for a in parts if "m_Size" in a),None)
        gate=""
        if node:
            key=node["key"]
            assert key not in coords and col and t['m_Children'],key
            coords[key]=(x,z)
            totals[node["kind"],node["zone"]]+=1
            if node["kind"]!="door":continue
            gate=key
        if col:
            size=[a*b for a,b in zip(col["m_Size"].values(),t["m_LocalScale"].values())]
            if y-size[1]/2>=1.7 or y+size[1]/2<=.3:continue
            a,b=size[0]/2,size[2]/2
            if abs(t["m_LocalRotation"]["y"])>.6 and abs(t["m_LocalRotation"]["w"])>.6:a,b=b,a
            boxes.append((x,z,a,b,gate))
    if level==1:
        requirements={o["key"]:o["requires"] for o in docs.values() if "key" in o}
        assert requirements["box"]==requirements["toys"]=="fed"
        assert requirements["bottle"]=="cupboard"
    assert "badge1" in coords and "badge2" in coords
    if level==2:assert [totals["target",g] for g in range(4)]==[3,4,4,4]
    if level==3:assert totals["robot",0]==totals["robot",1]==9
    if level==4:assert totals["robot",2]==2
    gates={b[-1] for b in boxes if b[-1] and b[-1]!="nursery"}
    stages={1:[("toys","cupboard bottle baby diaper clear walk")],
            2:[("basicDoor moveDoor","sling target0_0"),("timerDoor","target1_0 relay"),("examDoor","target2_0")],
            3:[("vault control","milk focus secret powerL powerR storeLeft storeRight gemA gemB gemC")],
            4:[("entry","sling"),("royal throne","sun luna moonKey starKey")]}
    for opening,required in stages[level]+[(""," ".join(coords))]:
        available=flood(spawn,boxes,w,d,gates)
        # Prove that the locked rooms cannot be reached through a gap in the walls.
        locked={"toys":"box","basicDoor":"relay","moveDoor":"target1_0","timerDoor":"target2_0",
                "examDoor":"certificate","control":"fix","vault":"heal","entry":"sun","royal":"king","throne":"king"}
        for gate in gates:
            a,b=coords[locked[gate]]
            assert (round(2*a),round(2*b)) not in available,("gate bypass",gate)
        for key in required.split():
            x,z=coords[key]
            assert any((a/2-x)**2+(b/2-z)**2<(4 if key=="king" else 2.9)**2 for a,b in available),(level,key)
        gates.difference_update(opening.split())
    print(" ",len(coords),"reachable anchors",len(available),"grid points")
print("PASS")
