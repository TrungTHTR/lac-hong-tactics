from pathlib import Path
import csv,statistics,random,itertools,collections
root=Path('QA/VN15B')
names=['Việt Nam','Hoa Kỳ','Liên Xô','Anh','Đức','Pháp','Trung Quốc','Nhật Bản','Hàn Quốc','Ấn Độ','Israel']
def read(name):
    with (root/name).open(encoding="utf-8-sig") as f:
        return [{k:int(v) for k,v in row.items()} for row in csv.DictReader(f)]
def pct(n):
    return f"{n*100:.2f}".rstrip("0").rstrip(".").replace(".",",")+"%"
def score(r,p):
    return 0.5 if r['result']==3 else int(r['result']==1+(p=='blue'))
def observations(rows,n):
    for r in rows:
        if r['version']==7 and r['red']!=r['blue']:
            if r['red']==n:yield r,'red'
            elif r['blue']==n:yield r,'blue'
def interval(values):
    rng=random.Random(1501)
    means=sorted(statistics.mean(rng.choices(values,k=len(values))) for _ in range(2000))
    return pct(means[49])+' – '+pct(means[1950])
tiers=[read(t+'.csv') for t in ['easy','normal','hard']]
easy=tiers[0]
assert [len(t) for t in tiers]==[24200,1210,726]
lines=['# VN-15B · Đối đầu AI','',
'Chạy bằng `VN15_SERIES` và `VN15_LEVEL` với [bộ thử](../../Checks/DoctrineTests.cs). [Dễ](easy.csv) dùng 100 bản đồ, [Thường](normal.csv) dùng 5 và [Khó](hard.csv) dùng 3. Mỗi bản đồ có 110 ván đổi phe giữa 55 cặp, 22 ván cùng quốc gia và 110 ván tắt học thuyết v5, cùng hạt ngẫu nhiên cho mỗi cặp. Mỗi bên chỉ biết phần bàn cờ đã quan sát. Ngưỡng đầu là 1.200 lệnh. Một ván Dễ Liên Xô – Hàn Quốc trên bản đồ 97 được chạy lại với cùng hạt 1513420 và giới hạn 4.000, kết thúc ở lệnh 1.251. [Bản ghi](long-match.json) đã được kiểm tra nạp lại. Đổi phe giữ nguyên địa hình, thời tiết và hạt chọn nước.','',
'Các cột tỷ lệ là điểm thắng cộng nửa điểm hòa, loại đối chứng và trận cùng quốc gia. Mỗi nước lần lượt có 2.000, 100 và 60 lượt đấu. Ba cột cuối tính riêng ở mức Dễ. Cơ hội là có ít nhất một lệnh đặc biệt hợp lệ. Tỷ lệ dùng tính theo số ván có cơ hội, không đo sức mạnh khi đã kích hoạt.','',
'| Quốc gia | Dễ | Thường | Khó | Có cơ hội | Dùng khi có cơ hội | Lượt chính / dự phòng |','|---|---:|---:|---:|---:|---:|---:|']
for n,name in enumerate(names):
    scores=[]
    for tier in tiers:
        scores.append(pct(statistics.mean(score(r,p) for r,p in observations(tier,n))))
    sample=list(observations(easy,n))
    opp=sum(r[p+'Opportunity'] for r,p in sample)
    uses=sum(r[p+'Main']+r[p+'Backup']>0 for r,p in sample)
    main,reserve=[sum(r[p+k] for r,p in sample) for k in ('Main','Backup')]
    lines.append(f"| {name} | "+" | ".join(scores)+f" | {pct(opp/2000)} | {pct(uses/opp) if opp else '—'} | {main} / {reserve} |")
lines+=['','## Sai lệch và nhóm đối chứng','']
for label,key in [('Đối đầu',lambda r:r['version']==7 and r['red']!=r['blue']),('Trùng quốc gia',lambda r:r['version']==7 and r['red']==r['blue']),('Tắt học thuyết',lambda r:r['version']==5)]:
    sample=[r for r in easy if key(r)]
    counts=collections.Counter(r['result'] for r in sample)
    lines.append(f"- {label} ở mức Dễ có {len(sample)} ván. Đỏ thắng {counts[1]}, Xanh thắng {counts[2]}, hòa {counts[3]}. Điểm bên đi trước đạt {pct(statistics.mean(score(r,'red') for r in sample))}.")
lines+=['','## Cặp ngoài dải 45–55% ở mức Dễ','',
 'Khoảng tin cậy 95% dùng 2.000 lần lấy mẫu lại. Mỗi mẫu rút lại 100 bản đồ, luôn giữ cả hai ván đổi phe của một cặp trên cùng bản đồ. Điểm và khoảng tính theo nước đứng trước. Chưa hiệu chỉnh so sánh đồng thời 55 cặp.','',
 '| Cặp | Điểm | Khoảng 95% |','|---|---:|---:|']
pairs=0
flagged=[]
for i,j in itertools.combinations(range(11),2):
    cells=collections.defaultdict(list)
    for r,p in observations(easy,i):
        if j in [r['red'],r['blue']]:cells[r['seed']].append(score(r,p))
    assert len(cells)==100 and all(len(v)==2 for v in cells.values())
    vals=[sum(cells[k])/2 for k in sorted(cells)]
    avg=statistics.mean(vals)
    if not .45<=avg<=.55:
        pairs+=1
        flagged.append((i,j,avg))
        lines.append(f'| {names[i]} / {names[j]} | {pct(avg)} | {interval(vals)} |')
if not pairs:lines.append('| Không có cặp vượt ngưỡng | — | — |')
confirm=read('confirmation.csv')
assert len(confirm)==len(flagged)*400 and all(r['result'] in (1,2,3) for r in confirm)
lines+=['','## Kiểm tra lại trên bản đồ 101–200','',
'Chạy riêng từng cặp vượt ngưỡng trên [100 bản đồ mới](confirmation.csv) ở mức Dễ, 200 ván bật và 200 ván tắt học thuyết mỗi cặp. Không gộp loạt này vào bảng xếp hạng chung. Cột chênh lệch so với tắt thẻ tính cho cùng hạt bản đồ và hạt AI của từng cặp. Khoảng 95% tính trên 100 cặp đổi phe mới.',
'','| Cặp | Lần đầu | Lần hai | Tắt thẻ | Chênh lệch điểm % | Khoảng 95% lần hai |','|---|---:|---:|---:|---:|---:|']
for i,j,avg in flagged:
    cells=collections.defaultdict(list)
    for r in confirm:
        if {r['red'],r['blue']}=={i,j}:
            assert 101<=r['seed']<=200
            cells[r['version'],r['seed']].append(score(r,'red' if r['red']==i else 'blue'))
    assert len(cells)==200 and all(len(v)==2 for v in cells.values())
    active=[sum(cells[7,k])/2 for k in range(101,201)]
    new=statistics.mean(active)
    base=statistics.mean(sum(cells[5,k])/2 for k in range(101,201))
    lines.append(f'| {names[i]} / {names[j]} | {pct(avg)} | {pct(new)} | {pct(base)} | {100*(new-base):+.1f} | {interval(active)} |'.replace('.',','))
layers=read('layers.csv')
assert len(layers)==880
lines+=['','## Bốn cấu hình và nhịp dùng lệnh','',
'Chạy riêng `VN15_AUDIT=10`, 11 nước × 10 bản đồ × 2 phe × 4 cấu hình. Mỗi nước gặp lần lượt 10 nước còn lại. Cả hai phe dùng cùng cấu hình. [Dữ liệu](layers.csv) ghi chi tiết lượt mưa, lệnh từ đồi và biển, số vòng lỡ cơ hội chính khi hồi, lần đầu có cơ hội và lần đầu dùng dự phòng. Một chu kỳ là 5 vòng tính từ vòng 1, tính cả chu kỳ cuối dang dở. Mỗi nước chỉ có 20 ván mỗi cấu hình, nên chỉ dùng để tìm tình huống cần thử thêm.','',
'| Quốc gia | Tắt | Nội tại | Thêm chính | Đầy đủ | Chu kỳ trống / tổng | Trung vị vòng có cơ hội đầu | Vòng lỡ nhánh chính |','|---|---:|---:|---:|---:|---:|---:|---:|']
for n,name in enumerate(names):
    groups=[[r for r in layers if r['nation']==n and r['layer']==k] for k in range(4)]
    scores=[pct(statistics.mean(score(r,'blue' if r['side'] else 'red') for r in g)) for g in groups]
    f=groups[3]
    first=[r['firstOpportunity'] for r in f if r['firstOpportunity']]
    lines.append(f"| {name} | "+" | ".join(scores)+f" | {sum(r['emptyCycles'] for r in f)} / {sum(r['cycles'] for r in f)} | {statistics.median(first) if first else '—'} | {sum(r['missedMain'] for r in f)} |")
lines+=['','Các nhóm dưới đây có thể trùng nhau. Lệnh đồi và biển tính theo ô xuất phát, mưa tính khi phe được thử có lượt trong mưa.','']
for label,condition in [('Gặp mưa',lambda r:r['rainRounds']>0),('Có lệnh trên đồi',lambda r:r['hillOrders']>0),('Có lệnh trên biển',lambda r:r['seaOrders']>0),('Trận ngắn dưới 60 lệnh',lambda r:r['orders']<60)]:
    f=[r for r in layers if r['layer']==3 and condition(r)]
    if f:lines.append(f"- {label} có {len(f)} ván. Có {sum(r['main']+r['backup']>0 for r in f)} ván phe được xét dùng năng lực.")
(root/'BALANCE.md').write_text('\n'.join(lines)+'\n',encoding='utf8')
