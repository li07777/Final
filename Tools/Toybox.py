"""Run from the project root with blender -b -t 4 -P Tools/Toybox.py."""
import bpy as b, os
from math import sin, cos, pi
from mathutils import Vector
b.ops.wm.read_factory_settings(use_empty=True)
out=os.path.abspath('Assets/JANBComplete/Resources/Toybox')
cream,rose,peach,sky,mint,gold,navy,cocoa,skin,berry,violet,white,ice,hot,ink = (
 'FFF0D6','FF8CA1','FFBC83','69B6FF','66DECE','FFBF32','33335B','884635',
 'FFD1A8','DF426B','9671EF','FFFCF5','47FFF8','FF51C7','261D43')
sides=(-1,1)
def paint(c):
    ob=b.context.object
    m=b.data.materials.get('Toy'+c)
    if not m:
        m=b.data.materials.new('Toy'+c)
        m.diffuse_color=[(int(c[i:i+2],16)/255)**2.2 for i in (0,2,4)]+[1]
    ob.data.materials.append(m)
    return ob

def shape(c,x,y,z,w,d,h,bevel=None):
    if bevel is None:
        b.ops.mesh.primitive_uv_sphere_add(segments=20,ring_count=12,location=(x,y,z))
        b.ops.object.shade_smooth()
    else:
        b.ops.mesh.primitive_cube_add(location=(x,y,z))
    ob=paint(c)
    ob.scale=(w/2,d/2,h/2)
    b.ops.object.transform_apply(location=False,rotation=False,scale=True)
    if bevel:
        mod=ob.modifiers.new('Piping','BEVEL')
        mod.width=min(bevel,min(w,d,h)*.48)
        mod.segments=4
        b.ops.object.modifier_apply(modifier=mod.name)
    return ob
def box(c,x,y,z,w,d,h,r=.08):return shape(c,x,y,z,w,d,h,r)
def rod(c,a,bottom,r,tip=None):
    a,v=Vector(a),Vector(bottom)
    b.ops.mesh.primitive_cone_add(vertices=32,radius1=r,radius2=r if tip is None else tip,depth=(v-a).length,location=(a+v)/2)
    ob=paint(c)
    ob.rotation_euler=(v-a).to_track_quat('Z','Y').to_euler()
def ring(c,x,y,z,r,t,flat=False):
    b.ops.mesh.primitive_torus_add(major_radius=r,minor_radius=t,major_segments=32,minor_segments=8,location=(x,y,z),rotation=(0 if flat else pi/2,0,0))
    paint(c)
def star(c,x,y,z,r):
    vertices=[(x,y-r*.32,z),(x,y+r*.32,z)]
    faces=[]
    for i in range(10):
        a=i*pi/5
        k=r*(.49 if i%2 else 1)
        vertices.append((x+k*sin(a),y,z+k*cos(a)))
        j=2+(i+1)%10
        faces.extend([(0,j,i+2),(1,i+2,j)])
    mesh=b.data.meshes.new('Star')
    mesh.from_pydata(vertices,[],faces)
    ob=b.data.objects.new('Star',mesh)
    b.context.collection.objects.link(ob)
    b.context.view_layer.objects.active=ob
    paint(c)
def save(name):
    b.ops.object.select_all(action='SELECT')
    b.context.view_layer.objects.active=b.context.selected_objects[0]
    if len(b.context.selected_objects)>1:b.ops.object.join()
    ob=b.context.object
    ob.name=name
    b.ops.object.transform_apply(location=True,rotation=True,scale=True)
    b.ops.object.empty_add(location=(0,-1,0))
    b.context.object.name='FaceDirection'
    b.ops.export_scene.fbx(filepath=out+'/'+name+'.fbx',bake_anim=False,add_leaf_bones=False,use_mesh_modifiers=True)
    b.ops.object.select_all(action='SELECT')
    b.ops.object.delete()

def eyes(y,z,sep,size):
    for s in sides:
        x=s*sep
        shape(ink,x,y,z,size,.065,size*1.32)
        shape(white,x-.012,y-.03,z+size*.26,size*.36,.015,size*.36)
        shape(rose,x*1.45,y+.028,z-size*.83,size*1.27,.04,size*.53)
for adult in (False,True):
    h=.69 if adult else .35
    c=mint if adult else sky
    shape(c,0,0,0,.51,.46,h+.13)
    shape(cream,0,-.17,.04,.35,.13,.32)
    star(gold,0,-.24,.05,.1)
    shape(skin,0,0,h,.77,.65,.71)
    for s in sides:
        shape(skin,.38*s,0,h-.03,.14,.11,.17)
        shape(c,.26*s,0,.02,.18,.23,.26)
    eyes(-.304,h,.142,.084)
    shape(berry,0,-.322,h-.09,.08,.022,.055)
    if adult:
        shape(cocoa,0,.125,h+.06,.85,.63,.84)
        shape(cocoa,0,.28,h+.43,.44,.42,.38)
        for s in sides:
            shape(cocoa,.18*s,-.19,h+.21,.49,.28,.22).rotation_euler.y=s*.38
            ring(navy,s*.14,-.353,h,.119,.012)
        rod(navy,(-.03,-.35,h),(.03,-.35,h),.012)
        ring(rose,0,.24,h+.37,.18,.035,True)
    else:
        shape(cream,0,.04,h+.21,.8,.67,.44)
        for s in sides:
            shape(cream,.25*s,.04,h+.4,.18,.18,.25)
            shape(rose,.25*s,-.035,h+.41,.1,.05,.145)
        shape(cocoa,0,-.28,h+.19,.18,.08,.11).rotation_euler.y=.4
        shape(white,0,0,-.12,.53,.48,.23)
    save('Sitter' if adult else 'Baby')
shape(skin,0,0,-.14,.156,.17,.33)
shape(skin,0,-.018,-.27,.172,.19,.16)
save('Arm')
shape(skin,0,0,-.105,.176,.2,.27)
shape(gold,0,-.04,-.21,.2,.29,.16)
shape(white,0,-.04,-.27,.204,.3,.075)
save('Boot')
# Royal plush bear
shape(cocoa,0,0,-.31,1.43,1.16,1.44)
shape(peach,0,-.47,-.36,1,.32,.95)
shape(cocoa,0,0,.49,1.84,1.41,1.46)
for s in sides:
    shape(cocoa,s*.69,0,1,.58,.4,.59)
    shape(peach,s*.69,-.15,1,.36,.18,.39)
    shape(cocoa,s*.81,0,-.29,.5,.59,1.05).rotation_euler.y=-s*.48
    shape(cocoa,s*.48,-.14,-.92,.65,.93,.62)
    shape(peach,s*.48,-.55,-.93,.42,.15,.39)
    shape(berry,s*.22,-.59,-.067,.54,.28,.36).rotation_euler.y=-s*.25
eyes(-.66,.56,.32,.18)
shape(cream,0,-.64,.32,.76,.34,.43)
shape(ink,0,-.813,.4,.26,.13,.15)
star(gold,0,-.79,-.06,.19)
rod(gold,(0,0,1.13),(0,0,1.39),.32,.42)
ring(peach,0,0,1.19,.34,.048,True)
for i in range(8):
    a=i*pi/4
    x,y=.35*sin(a),.35*cos(a)
    rod(gold,(x,y,1.36),(x,y,1.65),.16,.015)
    shape(rose,x,y,1.65,.11,.11,.11)
star(berry,0,-.432,1.34,.125)
save('King')
box(violet,0,0,.13,1.07,.7,.78,.23)
box(ink,0,-.307,.13,.94,.25,.57,.12)
for s in sides:
    shape(ice,s*.2,-.437,.14,.095,.045,.23)
    shape(hot,s*.57,0,.12,.165,.41,.43)
    shape(navy,s*.32,0,-.39,.29,.44,.4)
rod(navy,(0,0,.5),(0,0,.69),.03)
shape(hot,0,0,.69,.19,.19,.19)
box(white,0,0,-.32,.61,.54,.41,.16)
star(gold,0,-.28,-.32,.135)
save('Bot')
for i,c in enumerate([navy,ice,navy,hot,ink,gold]):
    rod(c,(0,-.03*i,0),(0,-.03*(i+1),0),.56-.089*i)
for i in range(12):
    a=pi*i/6
    box(white,.484*sin(a),-.065,.484*cos(a),.024,.02,.055).rotation_euler.y=a
save('Dial')
box(white,0,0,-.035,.32,.32,.47,.135)
for i in range(4):box(sky,-.077,-.156,-.16+.057*i,.06 if i%2 else .105,.013,.016)
star(gold,.055,-.16,-.068,.072)
rod(rose,(0,0,.15),(0,0,.236),.169)
ring(berry,0,0,.185,.169,.012,True)
shape(peach,0,0,.24,.225,.225,.123)
shape(peach,0,0,.296,.091,.091,.13)
save('Milk')
shape(rose,0,0,0,.63,.2,.43)
shape(gold,0,-.104,0,.28,.11,.28)
ring(mint,0,-.16,-.14,.157,.036)
star(cream,0,-.18,.018,.08)
save('Soother')
box(white,0,0,0,.61,.49,.21,.1)
box(mint,0,0,.054,.615,.5,.059)
for s in sides:box(rose,s*.205,-.23,.003,.145,.074,.087)
star(gold,0,-.25,.005,.071)
save('Nappy')
for s in sides:
    shape(berry,s*.115,0,.067,.36,.23,.345)
rod(berry,(0,0,-.24),(0,0,.064),.01,.249)
save('Heart')
star(gold,0,0,0,.29)
save('Star')
box(gold,0,0,-.106,.16,.16,.49)
for i in range(5):ring(berry,0,0,-.27+i*.052,.082,.014,True)
for s in sides:
    rod(gold,(0,0,.05),(.23*s,0,.43),.085)
    shape(mint,.23*s,0,.43,.202,.2,.202)
    rod(navy,(.23*s,0,.43),(0,-.085,.35),.026)
star(cream,0,-.098,.07,.095)
save('Popper')
# Furniture
box(cream,0,0,-.16,2.7,2,.4,.15)
box(rose,0,0,.206,2.64,1.9,.41,.185)
box(white,0,0,.37,2.52,1.8,.15)
box(mint,0,.52,.51,1.21,.5,.22,.1)
for s in sides:
    for t in sides:
        box(peach,1.26*s,.91*t,.194,.145,.145,1.25)
        shape(gold,1.26*s,.91*t,.83,.186,.186,.186)
    box(cream,1.26*s,0,.72,.138,1.9,.14)
    for i in range(7):
        box(cream,1.26*s,.22*(i-3),.55,.069,.075,.41)
box(cream,0,.91,.71,2.55,.14,.24)
for i in range(-3,4):star(gold if i%2 else rose,i*.32,-1.01,-.128,.114)
save('Crib')
for s in sides:
    for t in sides:box(cocoa,.58*s,.42*t,-.43,.13,.13,.22)
box(peach,0,0,0,1.5,1.18,.82)
for i in sides:
    box(cream,0,-.58,i*.19,1.39,.1,.35)
    for s in sides:shape(rose,s*.39,-.66,i*.19,.114,.114,.114)
box(mint,0,0,.46,1.56,1.22,.149)
save('Chest')
box(cream,0,0,0,1.8,1.4,2.75,.15)
for s in sides:
    box(rose,.428*s,-.69,0,.818,.125,2.55)
    shape(gold,.144*s,-.78,0,.144,.13,.144)
    star(cream,.423*s,-.76,.78,.212)
save('Wardrobe')
box(navy,0,0,-.36,1.17,.94,1.32)
box(ink,0,.107,.41,1.22,.74,1.23,.12)
box(ice,0,-.263,.49,1.027,.069,.784)
box(navy,0,-.31,.49,.954,.049,.72)
for s in sides:
    box(violet,.584*s,0,.08,.115,.97,2.23)
    box(hot,.584*s,-.493,.08,.049,.055,2.12)
    box(ice,.27*s,-.34,.47,.04,.03,.23)
box(hot,0,-.13,1.02,1.28,.741,.264)
box(violet,0,-.412,-.038,1.21,.54,.185)
rod(white,(-.32,-.55,0),(-.32,-.55,.216),.034)
shape(berry,-.32,-.55,.217,.16,.16,.16)
for i,c in enumerate([mint,rose,gold]):shape(c,i*.152,-.55,.067,.132,.132,.084)
star(gold,0,-.366,.498,.128)
for i in range(3):star(white,(i-1)*.281,-.515,1.027,.099)
box(ink,0,-.468,-.511,.43,.087,.48)
box(hot,0,-.52,-.454,.235,.033,.062)
save('Cabinet')
box(violet,0,0,0,1.5,.9,1.5,.157)
for s in sides:
    box(navy,0,.44*s,0,1.34,.1,1.34)
    for t in sides:
        box(ice,.54*t,.49*s,0,.05,.03,1.15)
    star(hot,0,.515*s,0,.4)
save('Block')
rod(cream,(0,0,-1.3),(0,0,1.06),1)
for z in (-1.17,.86,1.06):ring(rose,0,0,z,1,.11,True)
rod(violet,(0,0,1.12),(0,0,2.83),1.16,.029)
for i in range(4):
    ring(rose,0,0,1.11+.35*i,1.14-.23*i,.047,True)
shape(gold,0,0,2.86,.34,.34,.34)
for i in range(8):
    a=i*pi/4
    x,y=sin(a),cos(a)
    box(rose,.95*x,.95*y,1.15,.42,.24,.55).rotation_euler.z=-a
    box(violet,x,y,.12,.47,.12,.91).rotation_euler.z=-a
    shape(violet,x,y,.52,.47,.47,.48)
    star(gold,x*1.08,y*1.08,.133,.158)
save('Tower')
for i,c in enumerate([rose,peach,gold,mint,sky,violet]):
    r=1.7-i*.19
    for j in range(26):
        a=pi*j/26
        t=pi*(j+1)/26
        rod(c,(r*cos(a),0,r*sin(a)),(r*cos(t),0,r*sin(t)),.105)
for s in sides:
    for j in range(3):
        shape(white,s*(1.25+(j-1)*.46),-.12,0,.97,.48,.66 if j!=1 else 1.032)
save('Rainbow')
rod(cream,(0,0,-.015),(0,0,.015),2.42)
for i,c in enumerate([rose,peach,cream,mint,cream,rose]):
    ring(c,0,0,.019,2.34-i*.132,.067,True)
for i in range(18):
    a=i*pi/9
    shape(gold,1.44*sin(a),1.44*cos(a),.019,.11,.11,.012)
save('Rug')
