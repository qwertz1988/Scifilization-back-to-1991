"""What the 1991 map did not have: 16x16, laid over the tile. The original's flat colours."""
from paint import *
from icons import C
def flat(p, text):
    for part in text.split(';'):
        c, x, y, w, h = part.split(); p.rect(int(x), int(y), int(w), int(h), rgb(C[c]))
    return p
A = dict(
    # A lump of ore with its shadow, as the original draws coal and gems.
    Iron='K 3 9 11 3;K 4 7 8 2;K 6 5 5 2;d 4 8 9 3;d 6 6 4 3;R 5 9 2 1;R 8 7 2 1;R 10 9 2 1;r 6 8 1 1;r 9 6 1 1;g 7 6 1 1;g 5 8 1 1;g 11 8 1 1;W 8 9 1 1',
    Copper='K 3 9 11 3;K 4 7 8 2;K 6 5 5 2;b 4 8 9 3;b 6 6 4 3;s 6 6 2 1;s 5 8 2 1;s 9 8 2 1;Y 7 7 1 1;T 8 9 2 1;T 10 7 1 1;T 5 10 1 1;c 9 9 1 1',
    Salt='d 3 11 11 1;g 4 8 8 3;W 4 7 3 3;W 7 5 3 5;W 11 8 2 2;g 9 6 1 5;g 6 8 1 3;g 12 9 1 2;c 7 6 1 2;c 4 8 1 1;W 5 6 1 1;W 8 4 1 1',
    Terrace='d 1 14 14 1;b 1 12 14 2;G 1 11 14 1;L 2 11 1 1;L 5 11 1 1;L 8 11 1 1;L 11 11 1 1;L 14 11 1 1;d 2 10 12 1;b 2 8 12 2;G 2 7 12 1;L 3 7 1 1;L 6 7 1 1;L 9 7 1 1;L 12 7 1 1;d 4 6 8 1;b 4 4 8 2;G 4 3 8 1;L 5 3 1 1;L 8 3 1 1',
    MoistureFarm='K 4 13 9 1;d 5 12 7 1;W 7 3 2 9;g 8 3 1 9;d 9 4 1 8;W 5 2 6 1;d 5 3 6 1;W 6 6 1 1;d 10 6 1 1;W 5 7 1 1;T 11 9 3 3;c 11 9 2 1;n 12 10 1 1;K 11 12 3 1;b 9 11 2 1',
    SettlementCluster='K 1 6 6 1;T 1 4 6 2;T 2 3 4 1;c 2 4 2 1;K 5 5 1 1;K 9 6 6 1;T 9 4 6 2;T 10 3 4 1;c 10 4 2 1;K 13 5 1 1;K 4 13 8 1;T 4 10 8 3;T 5 9 6 1;c 5 10 2 1;c 6 9 2 1;K 9 11 2 2;Y 9 12 1 1',
    Aquafarm='G 2 2 5 1;G 1 3 7 3;G 2 6 5 1;n 2 3 5 3;c 3 3 2 1;L 5 5 1 1;G 9 5 5 1;G 8 6 7 3;G 9 9 5 1;n 9 6 5 3;c 10 7 2 1;L 13 6 1 1;G 3 9 5 1;G 2 10 7 3;G 3 13 5 1;n 3 10 5 3;c 4 10 2 1;L 7 12 1 1;s 11 11 1 3;s 13 12 1 2;L 11 10 1 1;L 13 11 1 1',
    CanopyArray='b 3 6 1 8;b 8 6 1 8;b 12 6 1 8;G 1 3 6 4;G 6 2 6 4;G 10 4 5 3;L 2 3 2 1;L 7 2 3 1;L 11 4 2 1;K 1 7 5 1;K 7 6 3 1;K 10 7 5 1;s 2 10 12 1;R 5 9 1 1;R 10 9 1 1',
    RepairBay='K 2 13 13 1;g 2 5 12 8;W 2 4 12 1;d 13 5 1 8;K 4 8 7 5;d 5 9 5 1;Y 5 11 2 1;c 8 10 2 2;Y 3 6 1 1;Y 11 6 1 1;R 7 2 1 2;R 6 1 3 1',
    ExchangeNode='K 3 13 10 1;M 5 6 6 7;M 6 5 4 1;m 6 6 2 3;K 7 10 2 3;Y 7 2 2 3;W 7 1 2 1;Y 3 3 1 1;Y 12 3 1 1;Y 4 4 1 1;Y 11 4 1 1;Y 2 8 1 1;Y 13 8 1 1',
    BiofilterWall='K 1 13 14 1;g 1 3 14 10;W 1 2 14 1;G 2 4 3 8;G 6 4 3 8;G 10 4 4 8;L 2 5 1 2;L 7 4 1 3;L 11 5 1 2;L 3 9 1 2;L 8 8 1 2;L 12 9 1 2;d 14 3 1 10;n 1 14 14 1',
)
def make(text): return lambda: flat(Paint(16, 16), text)
ALL = {n: make(t) for n, t in A.items()}
