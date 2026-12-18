"""Validate paired runs and independent map pairs before publishing VN-15B."""
import csv
from collections import Counter
from pathlib import Path

root = Path("QA/VN15B")
names = "Việt Nam|Hoa Kỳ|Liên Xô|Anh|Đức|Pháp|Trung Quốc|Nhật Bản|Hàn Quốc|Ấn Độ|Israel".split("|")
tiers = [("easy", "Dễ", 100), ("normal", "Thường", 5), ("hard", "Khó", 3)]


def read(name):
    with (root / (name + ".csv")).open(encoding="utf-8-sig") as file:
        rows = [{k: int(v) for k, v in r.items()} for r in csv.DictReader(file)]
    assert all(r["result"] in (1, 2, 3) and 0 < r["orders"] <= 4000 for r in rows)
    keys = {(r["version"], r["seed"], r["red"], r["blue"], r["rng"]) for r in rows}
    assert len(rows) == len(keys), name
    return rows, keys


def sample(rows, n):
    for r in rows:
        if r["version"] == 7 and r["red"] != r["blue"]:
            for p in ("red", "blue"):
                if r[p] == n:
                    yield r, p


def stats(rows, n):
    games = list(sample(rows, n))
    pts = sum(.5 if r["result"] == 3 else int(r["result"] == (1 if p == "red" else 2)) for r, p in games)
    pct = f"{100*pts/len(games):.2f}".rstrip("0").rstrip(".").replace(".", ",")+"%"
    return (len(games), pct, *(sum(r[p+k] for r,p in games) for k in ("Main", "Backup", "Opportunity")))


def summary(rows):
    c = Counter(r["result"] for r in rows)
    return f'{len(rows)} ván, Đỏ thắng {c[1]}, Xanh thắng {c[2]}, hòa {c[3]}. Ván dài nhất có {max(r["orders"] for r in rows)} lệnh.'


lines = ["# VN-15B · Kiểm tra AI sau khi thay đổi cách chuẩn bị thế cờ", "",
         "## Đối chiếu trên cùng bản đồ", "",
         "Giữ nguyên luật, chỉ số và hồi chiêu. Chạy lại tất cả cặp có Ấn Độ hoặc Israel trong bộ thử gốc, gồm cả các trận cùng nước. Đối chiếu từng khóa phiên bản, bản đồ, phe và hạt AI với [bản trước](BALANCE.md). Mỗi dòng dưới đây chỉ tính các ván khác quốc gia. Điểm tính một cho thắng, nửa cho hòa. Lượt dùng là số lệnh đã thực hiện, một ván có thể dùng nhiều lần.", "",
         "| Mức | Năng lực | Số ván mỗi lần | Lượt dùng trước → sau | Điểm trước → sau |",
         "|---|---|---:|---:|---:|"]
paired = []
for tier, label, maps in tiers:
    old, baseline = read(tier)
    new, keys = read("paired-"+tier)
    assert keys == {key for key in baseline if key[0] == 7 and max(key[2:4]) >= 9}
    assert len(keys) == 42*maps
    paired.extend(new)
    for n, power, index in [(9, "Đường sườn núi", 2), (10, "Phá chốt", 3)]:
        a, b = stats(old,n), stats(new,n)
        assert a[0] == b[0] == 20*maps
        lines.append(f"| [{label}](paired-{tier}.csv) | {power} | {b[0]} | {a[index]} → {b[index]} | {a[1]} → {b[1]} |")
lines.extend(["",summary(paired), "", "Mẫu Thường và Khó nhỏ hơn Dễ. Tần suất thấp của hai lệnh chưa đủ để suy ra hiệu quả khi kích hoạt.", ""])

fresh, keys = read("fresh")
expected = set()
for seed in range(201,301):
    for a in range(11):
        for b in range(11):
            rng = 83+seed*131+50021*(min(a,b)*11+max(a,b))
            expected.add((7, seed, a, b, rng))
            expected.add((7 if a == b else 5, seed, a, b, rng+(15827 if a==b else 0)))
assert keys == expected
lines += ["## Kiểm tra độc lập ở mức Dễ", "",
          "[100 bản đồ mới, hạt 201–300](fresh.csv). Mỗi cặp giữ nguyên bản đồ và hạt AI khi đổi phe. Cột cơ hội đếm số ván có ít nhất một nhánh hợp lệ. Mỗi nước đấu 2.000 ván khác quốc gia, chưa tính nhóm đối chứng và các trận cùng nước.", "",
          "| Quốc gia | Điểm | Lượt chính | Lượt dự phòng | Ván có cơ hội |", "|---|---:|---:|---:|---:|"]
for n, name in enumerate(names):
    count, points, main, backup, opp = stats(fresh, n)
    assert count == 2000
    lines.append(f"| {name} | {points} | {main} | {backup} | {opp} |")
lines += ["", "Kết quả theo nhóm", ""]
for title, version, same in [("Đấu chéo",7,False), ("Cùng quốc gia",7,True), ("Tắt học thuyết",5,False)]:
    subset = [r for r in fresh if r["version"]==version and (r["red"]==r["blue"])==same]
    lines.append("- "+title+" · "+summary(subset))
extra=[]
lines += ["", "## Kiểm tra bổ sung ở mức Thường và Khó", "",
          "Các ván có Ấn Độ hoặc Israel trên hạt 201–220 ở mức Thường và 201–210 ở mức Khó. Mỗi dòng loại các trận cùng quốc gia. Không gộp tỷ lệ giữa các mức.", "",
          "| Mức | Quốc gia | Số ván | Điểm | Lượt chính | Lượt dự phòng |", "|---|---|---:|---:|---:|---:|"]
for tier, label, maps in [("normal","Thường",20), ("hard","Khó",10)]:
    group, keys=read("extra-"+tier)
    assert keys == {k for k in expected if k[0]==7 and k[1]<=200+maps and max(k[2:4])>=9}
    extra.extend(group)
    for n in [9,10]:
        count, points, main, backup, _ = stats(group, n)
        lines.append(f"| [{label}](extra-{tier}.csv) | {names[n]} | {count} | {points} | {main} | {backup} |")
lines += ["", "Tổng ba loạt mới · "+summary(paired+fresh+extra), "",
          "## Cách chạy lại", "",
          "Dựng bằng `dotnet build Checks -c Release`. Trong từng phiên riêng, gọi `dotnet Checks/bin/Release/net11.0/Tests.dll` và ghi đầu ra CSV vào thư mục này.", "",
          "- Đối chiếu đặt `VN15_ACTIVE=1`, `VN15_PAIRS="+",".join(f"{a}-{b}" for a in range(11) for b in [9,10] if a<=b)+"`. Đặt lần lượt `VN15_LEVEL` và `VN15_SERIES` bằng 0 và 100, 1 và 5, 2 và 3 cho các tệp paired-easy, paired-normal, paired-hard.",
          "- Loạt mới chỉ đặt `VN15_FIRST_SEED=201`, `VN15_SERIES=100` và `VN15_LEVEL=0`. Lưu vào fresh.csv.",
          "- Loạt bổ sung dùng cùng bộ lọc cặp và phiên bản của loạt đối chiếu, đặt thêm `VN15_FIRST_SEED=201`. Chọn mức 1 với 20 bản đồ và mức 2 với 10 bản đồ. Lưu thành extra-normal.csv và extra-hard.csv.",
          "- Chạy `python Tools/recheck15b.py` để xác nhận các khóa, kết quả và tạo bảng.", ""]
(root/"RECHECK.md").write_text("\n".join(lines),encoding="utf8")
