# exact win chance of one roll: randint[0,A) > randint[0,D), as BaseUnit.AttackOutcome
def w(A,D): return 100*sum(min(a,D) for a in range(A))/(A*D)
def row(t,A,D): print(f"{t:62}{A:4} v{D:4} {w(A,D):5.0f}%")
O,F,W=8,12,24   # open, fortified (terrain factor 2), city walls
print("SUBS"); row("Cruiser attacks Submarine",48,16); row("Submarine attacks Cruiser",64,48); row("Destroyer(4) attacks Submarine",32,16); row("Submarine attacks Destroyer(4)",64,32)
print("PIKE");
for n,a in(("Cavalry",2),("Knights/Chariot",4),("Dragoons",5)):
  for d,v in(("Phalanx",2),("Pikemen x1.5",3),("Pikemen x2",4),("Musketeers",3)): row(f"{n} -> {d} fortified",a*8,v*F)
row("Knights -> Pikemen x1.5 walls",32,3*W);row("Knights -> Pikemen x2 walls",32,4*W);row("Legion -> Pikemen fortified",24,24)
print("DRAGOONS")
for n,a in(("Knights",4),("Dragoons",5),("Dragoons6",6),("Cannon",8)):
  for d,v in(("Musketeers fort",3*F),("Musketeers walls",3*W),("Riflemen fort",5*F),("Cannon open",8)): row(f"{n} -> {d}",a*8,v)
print("MG")
for n,a in(("Dragoons",5),("Cannon",8),("Armor",10),("Artillery (ignores walls)",12)):
  for d,v in(("Riflemen",5),("MG 6",6),("MG 7",7),("MechInf",6)): row(f"{n} -> {d} fortified",a*8,v*F)
print("SAM")
for n,a in(("Fighter/Drone",4),("Bomber",12),("Cruise missile",12)):
  for d,v in(("SAM 5 no rule",10),("SAM 5 full defence x8",40),("SAM 5 x16",80),("SAM 5 x24",120),("MechInf open",12),("MechInf fort in SAM Battery city",54)): row(f"{n} -> {d}",a*8,v)
print("HELI")
for d,v in(("Armor air rule",10),("Armor open",40),("Armor fort",60),("MechInf fort",72),("Riflemen fort",60),("MG fort",72),("MechInf walls",144),("Mobile SAM x16",80),("Mobile SAM x24",120)): row(f"Heli 8 -> {d}",64,v)
for d,v in(("Armor air rule",10),("Armor open",40),("MechInf fort",72)): row(f"Heli 6 -> {d}",48,v)
for n,a in(("Armor",10),("Fighter/Drone",4),("Riflemen",3),("Mobile SAM 1",1)): row(f"{n} -> Heli 3",a*8,24)
print("SECOND PROPOSAL: SAM 6/1/2 against aircraft only (defence 80 there), helicopter 8/3/6")
for n,d in(("Bomber",1),("Fighter/Drone",2),("Helicopter",3)): row(f"SAM 6 attacks {n}",48,8*d)
for n,a in(("Bomber",96),("Fighter/Drone",32),("Helicopter",64)): row(f"{n} attacks SAM",a,80)
for n,a in(("Militia",1),("Riflemen",3),("Armor",10)): row(f"{n} attacks SAM fortified alone",a*8,F)
for n,a in(("Machine Gunners",2),("Riflemen",3),("Mech. Inf.",6),("Armor",10),("Fighter/Drone",4)): row(f"{n} attacks landed helicopter",a*8,24)
for n,v in(("Armor open",40),("Armor fortified",60),("Mech. Inf. fortified",72)): row(f"Helicopter x1.5 attacks {n}",96,v)
for n,v in(("Riflemen fortified",60),("MG fortified",72),("Riflemen walls",120),("MG walls",144)): row(f"Helicopter attacks {n}",64,v)
row("Helicopter x1.5 attacks Mech. Inf. walls",96,144)
