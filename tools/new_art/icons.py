"""The small pictures of the city screen, 20x10 as on the original sheet: flat colours, blue sky,
a cloud, a strip of grass. Each is a list of "colour x y w h"; the first and last column stay empty."""
from paint import *
C = dict(K='000000', W='ffffff', g='aaaaaa', d='555555', b='aa5500', s='e0a868', R='aa0000', r='ff5555', B='0000aa', n='5555ff', c='55ffff', T='00aaaa', Y='ffff55', G='00aa00', L='55ff55', M='aa00aa', m='ff55ff')
SKY = 'c 1 0 18 10;W 3 1 4 1;W 2 2 7 1;W 13 1 4 1'; GRASS = ';G 1 9 18 1'; SEA = ';B 1 8 18 2'; SPACE = 'K 1 0 18 10;Y 2 2 1 1;W 5 7 1 1;W 16 1 1 1;Y 17 6 1 1;W 9 1 1 1;W 3 8 1 1'
EARTH = 'n 7 2 6 7;n 6 3 8 5;G 8 3 3 2;G 7 4 2 3;G 11 5 2 3;L 9 3 1 1'
A = dict(
    Harbour=SKY + SEA + ';R 2 4 6 2;b 2 6 6 2;Y 3 6 1 1;Y 6 6 1 1;b 11 7 7 1;b 12 8 5 1;K 14 1 1 6;W 15 2 2 1;W 15 3 3 2;W 15 5 3 1;W 11 4 3 2;W 12 3 2 1',
    Hospital=SKY + GRASS + ';W 4 2 12 7;g 14 2 2 7;K 5 7 1 1;K 12 7 1 1;K 5 4 1 1;K 12 4 1 1;R 8 3 2 5;R 7 4 4 2',
    PoliceStation=SKY + GRASS + ';B 4 4 12 5;n 4 3 12 1;Y 5 5 1 1;Y 7 5 1 1;Y 12 5 1 1;Y 14 5 1 1;K 9 6 2 3;g 9 2 2 1;n 9 1 2 1;Y 5 7 1 1;Y 14 7 1 1',
    SewerSystem='b 1 0 18 10;G 1 0 18 2;d 5 3 10 7;d 6 2 8 1;K 6 4 8 6;K 7 3 6 1;G 7 7 6 1;L 6 8 8 2;g 5 4 1 3;g 14 4 1 3',
    Shipyard=SKY + SEA + ';Y 2 1 1 7;Y 17 1 1 7;Y 2 0 16 1;d 4 5 12 1;d 5 6 10 1;R 6 7 8 1;W 7 3 4 2;R 8 2 1 1;K 13 1 1 2;b 13 3 1 1',
    Observatory='B 1 0 18 10;Y 3 1 1 1;Y 16 2 1 1;Y 14 0 1 1;W 6 1 1 1;G 1 9 18 1;W 6 2 8 4;W 7 1 6 1;K 10 1 2 3;g 12 0 3 1;g 11 1 2 1;s 4 6 12 3;K 6 7 1 1;K 9 7 1 1;K 12 7 1 1',
    SamBattery=SKY + GRASS + ';G 3 7 12 2;K 4 8 1 1;K 7 8 1 1;K 10 8 1 1;d 4 5 2 2;W 6 3 1 2;R 7 1 1 2;d 8 5 2 2;W 10 3 1 2;R 11 1 1 2;d 12 5 2 2;W 14 3 1 2;R 15 1 1 2;g 17 4 1 5;g 16 3 3 1',
    CivicMonument=SKY + GRASS + ';g 4 8 12 1;W 6 3 8 5;g 13 3 1 5;K 8 5 3 3;K 9 4 1 1;Y 6 2 8 1;Y 9 0 2 2;Y 8 1 4 1',
    ResearchGrant='B 1 0 18 10;s 5 1 10 8;Y 6 1 8 1;b 6 3 7 1;b 6 5 6 1;b 6 7 4 1;R 12 6 3 3;r 13 7 1 1;c 2 3 1 5;T 2 6 2 3',
    InfrastructureBond='T 1 0 18 10;G 3 1 14 6;L 4 2 12 4;G 8 2 4 4;Y 9 3 2 2;Y 3 7 4 1;b 3 8 4 1;Y 3 9 4 1;Y 13 6 4 1;b 13 7 4 1;Y 13 8 4 1;b 13 9 4 1',
    SurplusDepot=SKY + GRASS + ';W 3 2 3 7;g 5 2 1 7;d 3 1 3 1;R 8 4 9 5;d 9 2 6 1;d 8 3 9 1;W 11 6 3 3;R 12 7 1 1;s 15 8 3 1',
    CarbonCapture=SKY + GRASS + ';g 3 4 14 5;W 3 3 14 1;K 4 5 3 3;K 8 5 3 3;K 12 5 3 3;d 5 6 1 1;d 9 6 1 1;d 13 6 1 1;G 15 0 3 2;L 16 0 1 1;T 5 2 2 1;T 10 2 2 1',
    SeaPlatform=SKY + SEA + ';d 4 6 1 3;d 9 6 1 3;d 14 6 1 3;b 2 5 15 1;T 4 3 5 2;T 5 2 3 1;c 5 3 1 1;W 11 2 4 3;K 12 3 1 1;R 16 1 1 4',
    MissionControl=SKY + GRASS + ';W 2 6 10 3;K 3 7 1 1;K 5 7 1 1;K 7 7 1 1;K 9 7 1 1;g 6 4 1 2;g 3 1 4 3;d 4 2 2 1;R 7 1 1 1;W 14 2 2 6;R 14 1 2 1;R 13 7 1 2;R 16 7 1 2;Y 14 8 2 1',
    ExchangeCenter=SKY + GRASS + ';g 3 7 14 2;K 5 8 1 1;K 9 8 1 1;K 13 8 1 1;M 4 3 12 4;M 6 2 8 1;s 7 4 2 2;B 7 6 2 1;L 11 4 2 2;K 11 4 1 1;G 11 6 2 1;Y 9 5 2 1',
    NeuralLab=SKY + GRASS + ';T 3 6 14 3;c 4 7 1 1;c 6 7 1 1;c 8 7 1 1;c 10 7 1 1;c 12 7 1 1;c 14 7 1 1;r 6 2 8 4;r 7 1 6 1;R 8 2 1 2;R 10 3 3 1;R 7 4 2 1;Y 4 2 1 1;Y 15 2 1 1;Y 4 5 1 1;Y 15 5 1 1',
    Xenolab=SKY + GRASS + ';W 3 6 13 3;G 5 7 1 1;G 7 7 1 1;G 9 7 1 1;L 7 1 5 5;g 7 0 5 1;M 8 2 3 2;K 8 2 1 1;K 10 2 1 1;M 8 4 1 1;M 10 4 1 1;m 14 4 2 2;W 14 3 1 1',
    BreedingShrine='B 1 0 18 10;M 3 0 14 1;m 5 0 6 1;g 3 1 1 7;g 16 1 1 7;Y 6 2 2 3;b 6 3 1 1;Y 9 3 2 3;b 10 4 1 1;Y 12 2 2 3;b 12 3 1 1;T 4 8 12 2;c 6 8 4 1',
    CascadeCathedral=SKY + ';n 1 9 18 1;g 7 4 6 5;d 12 4 1 5;s 4 3 2 6;s 14 3 2 6;T 4 1 2 2;T 14 1 2 2;g 8 3 4 1;Y 9 4 2 1;n 9 5 2 4;n 3 5 1 4;n 16 5 1 4;W 10 6 1 1',
    SSStructural=SPACE + ';g 2 3 16 1;d 2 7 16 1;W 2 3 1 5;W 7 3 1 5;W 12 3 1 5;W 17 3 1 5;g 4 4 1 1;g 5 6 1 1;g 9 4 1 1;g 10 6 1 1;g 14 4 1 1;g 15 6 1 1',
    SSComponent=SPACE + ';W 6 3 7 4;g 6 6 7 1;R 8 3 1 4;g 13 4 2 2;d 4 3 2 4;Y 2 4 2 2;n 9 0 2 3;n 9 7 2 3',
    SSModule=SPACE + ';W 5 3 9 4;g 5 6 9 1;n 6 4 1 1;n 8 4 1 1;n 10 4 1 1;g 14 4 1 2;n 7 0 5 2;n 7 8 5 2;W 9 2 1 1;W 9 7 1 1',
    AdamSmithsTradingHouse=SKY + GRASS + ';b 9 1 2 1;b 7 2 6 1;b 5 3 10 1;s 4 4 12 5;W 5 4 1 5;W 7 4 1 5;W 12 4 1 5;W 14 4 1 5;b 9 6 2 3;Y 9 3 2 1;Y 17 8 2 1',
    AuditAuthority=SKY + GRASS + ';g 6 4 8 5;d 13 4 1 5;K 7 5 1 1;K 9 5 1 1;K 11 5 1 1;K 7 7 1 1;K 11 7 1 1;b 9 7 1 2;Y 5 1 10 1;Y 9 0 2 4;Y 4 3 3 1;Y 13 3 3 1',
    CabinetNoir='M 1 0 18 10;b 1 7 18 3;s 5 4 9 5;W 5 4 9 1;b 6 5 1 1;b 7 6 1 1;b 12 5 1 1;b 11 6 1 1;R 9 6 2 2;W 16 4 1 4;Y 16 2 1 2;Y 15 8 3 1',
    DomePowerCore=SKY + ';g 1 9 18 1;d 5 7 10 2;g 6 6 8 1;T 6 5 8 1;g 6 4 8 1;T 6 3 8 1;g 7 2 6 1;c 9 0 2 9;W 9 1 1 7;b 4 3 1 6;b 15 3 1 6',
    DomeSensorNet=SPACE + ';' + EARTH + ';Y 4 3 1 2;Y 5 1 2 1;Y 8 0 4 1;Y 13 1 2 1;Y 15 3 1 2;W 3 5 2 1;W 6 1 1 1;W 13 1 1 1;W 15 5 2 1',
    DomeCommandHub=SKY + GRASS + ';d 3 6 14 3;b 4 7 12 1;K 6 7 1 1;K 9 7 1 1;K 12 7 1 1;n 6 3 8 3;n 7 2 6 1;W 7 3 2 1;c 9 4 1 2;K 10 0 1 2;R 10 0 1 1',
    DomeKineticRing=SPACE + ';' + EARTH + ';g 2 5 2 1;g 4 6 3 1;g 7 7 6 1;g 13 6 3 1;g 16 5 2 1;R 3 4 1 1;R 6 5 1 1;R 10 6 1 1;R 13 5 1 1;R 16 4 1 1',
    DomeEmitterArray='K 1 0 18 10;n 7 7 6 3;n 8 6 4 1;G 8 7 3 1;G 10 8 2 2;b 7 1 6 1;b 4 2 3 1;b 13 2 3 1;b 3 3 1 3;b 16 3 1 3;Y 8 2 4 1;Y 6 3 2 1;Y 12 3 2 1;Y 5 4 1 5;Y 14 4 1 5;W 9 0 2 2',
    EverNormalGranary=SKY + GRASS + ';s 3 5 4 4;s 13 5 4 4;s 8 6 4 3;b 4 2 2 1;b 3 3 4 1;b 2 4 6 1;b 14 2 2 1;b 13 3 4 1;b 12 4 6 1;R 9 2 2 1;b 8 3 4 1;b 7 4 6 1;b 6 5 8 1;K 9 7 2 2;K 4 7 1 2;K 15 7 1 2',
    FusionCore='B 1 0 18 10;g 4 2 12 6;g 6 1 8 8;d 6 3 8 4;M 7 3 6 1;M 7 6 6 1;M 6 4 1 2;M 13 4 1 2;Y 8 4 4 2;W 9 4 2 2;b 4 2 2 1;b 14 2 2 1;b 4 7 2 1;b 14 7 2 1;c 9 0 2 1;d 4 9 12 1',
    HagiaSofia=SKY + GRASS + ';b 5 5 10 4;s 5 5 3 4;g 7 3 6 2;g 8 2 4 1;Y 10 1 1 1;W 3 2 1 7;W 16 2 1 7;W 2 5 1 4;W 17 5 1 4;K 7 6 1 1;K 9 6 1 1;K 11 6 1 1;R 9 7 2 2',
    TajMahal=SKY + ';G 1 8 18 1;n 1 9 18 1;W 5 4 10 4;W 8 1 4 3;W 7 2 6 1;Y 9 0 1 1;g 11 2 2 2;g 14 4 1 4;d 9 5 2 3;W 3 2 1 6;W 16 2 1 6;g 6 5 1 1;g 13 5 1 1',
    MarcoPoloVoyage='Y 1 0 18 10;r 14 1 3 2;s 1 7 18 3;s 9 6 10 1;b 4 4 6 2;b 5 3 1 1;b 8 3 1 1;b 4 6 1 2;b 9 6 1 2;b 3 3 1 2;b 2 2 2 1;B 6 2 2 2;s 6 1 2 1;R 6 0 2 1;b 12 4 4 1;b 13 3 1 1;b 12 5 1 2;b 15 5 1 2;b 11 2 1 2;R 14 3 1 1',
    ZhengHeVoyage=SKY + SEA + ';b 3 6 14 1;b 4 7 12 1;R 5 2 3 4;R 9 0 4 6;R 14 2 2 4;r 5 3 3 1;r 9 1 4 1;r 9 3 4 1;r 14 3 2 1;K 8 1 1 5;W 5 9 3 1;W 11 9 3 1',
    LeonardosWorkshop='s 1 0 18 10;Y 2 1 16 1;b 9 0 2 5;b 3 1 6 1;b 11 1 6 1;b 4 2 1 1;b 15 2 1 1;b 5 3 2 1;b 13 3 2 1;b 7 4 6 1;b 1 7 18 3;d 4 6 3 3;Y 5 7 1 1;W 12 6 5 2;b 14 6 1 2',
    SunTzusWarAcademy=SKY + GRASS + ';R 5 6 10 3;s 6 7 1 2;s 9 7 2 2;s 13 7 1 2;T 4 5 12 1;T 3 5 1 1;T 16 5 1 1;R 7 3 6 2;T 5 2 10 1;T 7 1 6 1;Y 9 0 2 1;Y 3 4 1 1;Y 16 4 1 1',
    Stonehenge=SKY + ';G 1 7 18 3;L 1 7 18 1;g 3 4 2 5;g 7 4 2 5;g 2 3 8 1;g 11 4 2 4;g 15 4 2 4;g 10 3 8 1;d 4 4 1 5;d 8 4 1 5;d 12 4 1 4;d 16 4 1 4;g 9 8 4 1',
    Oracle=SKY + ';T 1 9 18 1;s 2 7 16 2;b 2 7 16 1;s 9 1 2 6;s 8 3 4 4;s 5 3 1 4;s 4 5 3 2;s 14 3 1 4;s 13 5 3 2;b 10 2 1 5;b 6 5 1 2;b 15 5 1 2;K 9 7 2 2;Y 9 0 1 1',
    HumanGenomeProject='K 1 0 18 10;R 2 2 1 2;R 3 5 1 1;R 4 6 2 1;R 6 5 1 1;R 7 3 1 2;R 8 2 2 1;R 10 3 1 2;R 11 5 1 1;R 12 6 2 1;R 14 5 1 1;R 15 3 1 2;R 16 2 2 1;n 2 6 1 1;n 3 3 1 2;n 4 2 2 1;n 6 3 1 1;n 7 5 1 1;n 8 6 2 1;n 10 5 1 1;n 11 3 1 2;n 12 2 2 1;n 14 3 1 1;n 15 5 1 1;n 16 6 2 1;Y 4 3 1 3;L 5 3 1 3;Y 8 3 1 3;L 9 3 1 3;Y 12 3 1 3;L 13 3 1 3;Y 16 3 1 3;L 17 3 1 3',
    KyotoAccord=SKY + ';n 7 1 6 5;n 8 0 4 7;G 8 1 2 2;G 10 3 2 2;L 4 3 1 2;L 5 5 1 1;G 6 6 2 1;G 12 6 2 1;L 14 5 1 1;L 15 3 1 2;b 1 7 18 3;W 5 7 10 2;d 6 7 6 1;R 13 8 1 1',
    NanobotFactory=SKY + GRASS + ';g 3 7 14 2;T 4 8 1 1;T 7 8 1 1;T 10 8 1 1;T 13 8 1 1;d 8 2 4 4;g 8 2 2 2;R 10 3 1 1;K 6 1 1 2;K 7 3 1 1;K 5 4 3 1;K 5 5 1 1;K 6 6 2 1;K 13 1 1 2;K 12 3 1 1;K 12 4 3 1;K 14 5 1 1;K 12 6 2 1',
    SouthPoleExpedition='n 1 0 18 10;c 1 3 18 3;W 5 2 3 2;W 4 3 5 1;W 13 1 2 1;W 12 2 4 1;W 11 3 6 1;W 1 6 18 4;R 3 5 6 3;Y 4 6 1 1;Y 7 6 1 1;b 11 6 4 2;K 12 7 1 1;K 16 2 1 6;R 17 2 1 2',
    Starlab=SPACE + ';W 6 2 8 1;W 4 3 2 1;W 14 3 2 1;W 3 4 1 2;W 16 4 1 2;W 4 6 2 1;W 14 6 2 1;g 6 7 8 1;g 4 4 12 1;W 9 3 2 4;n 9 4 1 1;n 9 0 2 1;n 9 9 2 1',
    TheInternet='K 1 0 18 10;' + EARTH + ';Y 4 2 4 1;Y 12 2 4 1;Y 4 7 4 1;Y 12 7 4 1;Y 9 5 3 1;W 2 1 3 2;T 3 1 1 1;W 15 1 3 2;T 16 1 1 1;W 2 7 3 2;T 3 7 1 1;W 15 7 3 2;T 16 7 1 1',
    ThePortal='B 1 0 18 10;g 6 0 8 9;g 5 2 10 5;M 7 1 6 7;M 6 3 8 3;m 8 2 4 5;m 7 4 6 1;W 9 3 2 3;b 5 4 1 1;b 14 4 1 1;b 9 0 2 1;d 4 9 12 1',
    TheReprocessor='b 1 0 18 10;Y 1 4 18 1;d 3 0 8 1;d 9 1 8 1;d 2 1 3 1;K 3 6 14 3;K 5 2 2 4;K 9 1 2 5;K 13 3 2 3;r 4 7 1 1;r 7 7 1 1;r 10 7 1 1;r 13 7 1 1;Y 5 2 2 1;Y 13 3 2 1;d 1 9 18 1',
    TheVessel=SPACE + ';R 4 3 12 4;R 6 2 8 6;r 5 3 3 2;M 12 3 3 3;Y 6 3 2 2;K 7 4 1 1;Y 12 4 2 1;K 13 4 1 1;R 5 8 1 1;R 9 8 1 2;R 13 8 1 1;Y 10 6 1 1',
    InterstellarProbe=SPACE + ';W 5 1 6 6;W 4 2 8 4;g 9 3 2 3;d 7 3 1 1;d 6 2 1 1;Y 10 6 4 3;b 13 6 1 3;g 14 6 3 1;b 16 4 2 2',
)
def make(text):
    def draw():
        p = Paint(20, 10)
        for part in text.split(';'):
            c, x, y, w, h = part.split(); p.rect(int(x), int(y), int(w), int(h), rgb(C[c]))
        return p
    return draw
ALL = {n: make(t) for n, t in A.items()}
