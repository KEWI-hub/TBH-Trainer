# KEWI_TBH — คู่มือรวม

Trainer สำหรับเกม **Taskbar Hero** (Unity Il2Cpp)
เอกสารนี้รวมเนื้อหาจาก `BUILD.md`, `MIGRATE_1.00.09.md`, `MONO_CE_GUIDE_1.00.09.md`,
`PATCH_1.00.09_STATUS.md` และ `UPDATE.md` ไว้ในไฟล์เดียว

**เวอร์ชัน trainer:** v3.1.1 (ชื่อโปรแกรมเปลี่ยนจาก `TBH Trainer.exe` เป็น `KEWI_TBH.exe`)
**เวอร์ชันเกมที่รองรับ:** 1.00.08, 1.00.09, 1.2.4, 1.2.6, 1.2.7, 1.2.8, 1.3.0, 1.3.1, 1.3.2, 1.4.0, 1.4.2 และ **1.4.3** (BuildId 10403, profile `V143`)
**อัปเดตล่าสุด:** 2026-10-30 (v3.1.1 — แก้เกมกระตุกเหลือ 2–3 fps หลังกด Connect)

ถ้าเครื่องมือนี้มีประโยชน์ เลี้ยงกาแฟกันได้ที่ [ko-fi.com/kewiv](https://ko-fi.com/kewiv) ☕

---

# 1. Build

## Build ทั้งหมด

ดับเบิลคลิก `build.bat` ที่โฟลเดอร์หลัก ผลลัพธ์จะอยู่ที่:

- `TrainerBuild\TBH Trainer.exe`
- `TrainerBuild\TBHHook.dll`

## สิ่งที่ต้องมี

- Windows x64
- .NET 10 SDK
- C++ compiler อย่างใดอย่างหนึ่ง: MinGW-w64 `g++` ใน `PATH` หรือ Visual Studio พร้อม x64 C++ build tools

Script จะเช็กให้ทั้ง 2 ขั้น ถ้าขาดเครื่องมือจะหยุดพร้อมบอกสาเหตุ

## Build แยกส่วน

```bat
cd TBHHook
build.bat

cd ..\TBH_Trainer
build.bat
```

## เรื่องที่ต้องรู้ตอน build

- **แก้ hook (`TBHHook`) ต้องปิดเกม** เพราะ DLL ยังถูกโหลดค้างอยู่ในเกมหลัง inject และต้องเปิดเกมใหม่ถึงจะใช้ตัวใหม่
- **แก้เฉพาะ trainer** ปิดแค่ trainer พอ
- ถ้าแก้ `SharedState` ต้อง build ทั้ง hook และ trainer พร้อมกัน
- ไฟล์ถูก build ไปที่ `publish\` แล้ว copy ต่อไปที่ `TrainerBuild\`

## โครงสร้างโปรเจกต์

```
TBH_Trainer\        C# WinForms trainer (.NET 10)
  *.cs              source ทั้งหมด
  app.manifest      ขอสิทธิ์ Administrator
  logo.png/icon.ico embedded resource
TBHHook\            C++ injected DLL
  dllmain.cpp       source
dump_1.2.x\         ผลจาก Il2CppDumper + CSV ของเกม (ไม่อยู่ใน git)
TrainerBuild\       ไฟล์ที่ใช้งานจริง (ไม่อยู่ใน git)
```

---

# 2. สถานะฟีเจอร์บน 1.2.4 / 1.2.6

| ฟีเจอร์ | สถานะ |
|---|---|
| Connect อัตโนมัติ (เลือก process `TaskBarHero` เอง) | ✅ |
| ACTk bypass (6/6 detector) | ✅ |
| Speedhack (สูงสุด 20x) | ✅ |
| Hero lock: HP, Attack Speed, Crit Chance, Crit Damage, CDR, Armor | ✅ |
| ตีทีเดียวตาย (ตรึง HP มอนไว้ที่ 1) | ✅ |
| God mode (เติม HP **ทุกเฟรม** + lock Armor) | ✅ |
| Item spawn + Export catalog | ✅ |
| Scan items (อ่าน inventory + ช่อง Stash ที่ปลดล็อกแล้ว, 1.2.6) | ✅ |
| Bag → Stash อัตโนมัติเมื่อกระเป๋าเต็ม (หน้า 1 = หินวิญญาณ) | ✅ 1.2.8 |
| Sort Stash / Organize Stash (จัดเรียง 7 หน้า) | 🗑️ ลบออกแล้วใน v1.5.1 |
| Auto เปิดกล่อง: เจอกล่อง → รอ 2 วิ → เปิดทีละกล่องทุก 2 วิ (1.2.6) | ✅ |
| Chest log: ไทม์ไลน์กล่องดร็อบ/เปิด ทั้ง 6 ชนิด (อ่านอย่างเดียว) | ✅ 2.0.0 |
| Chest upgrades: อ่านค่าอัปเกรดกล่องของบัญชี + จำนวนที่ถืออยู่ | ✅ 2.0.0 |
| ปุ่ม Launch Game (เปิดเกมผ่าน Steam) | ✅ |
| Hero EXP on Kill | 🗑️ ลบออกแล้ว |
| แท็บ Extra Features | 🗑️ ลบออกแล้ว |

## วิธีใช้งาน

1. เปิดเกมให้เข้า run ก่อน
2. เปิด `TrainerBuild\TBH Trainer.exe` แบบ **Run as administrator**
3. กด **Connect** ปุ่มเดียว trainer จะทำต่อเองทั้งหมด: เลือก process → ACTk bypass → inject hook → scan hero → lock stat → เปิดตีทีเดียวตายและ God mode
4. Speedhack และ Item spawn กดใช้เพิ่มได้ตามต้องการ
5. กด Minimize แล้วหน้าต่างจะยุบไปที่ system tray มุมขวาล่าง คลิกซ้ายที่ไอคอนเพื่อเรียกกลับ
6. **ก่อนปิดเกมให้กด Disconnect ทุกครั้ง** (หรือปิด Trainer ก่อน) hook จะคืน speed ปกติแล้วหยุดเรียกเข้าเกม ถ้าปิดเกมตอนที่ hook ยังทำงานอยู่ เกมอาจ crash หรือค้างตอนปิด

## อัปเดตอัตโนมัติ (v1.4.1 ขึ้นไป)

ตอนเปิดโปรแกรม trainer จะเช็ก Release ล่าสุดของ repo `KEWI-hub/TBH-Trainer` (Public)

- **ทุกคนอัปเดตได้ ไม่ต้องมีบัญชี GitHub ไม่ต้องถูกเชิญ ไม่ต้องใส่ token** — repo เป็น public
  แล้ว เรียก GitHub API แบบไม่ล็อกอินได้เลย ถ้ามีเวอร์ชันใหม่จะขึ้นถามก่อน กดตกลงแล้วโหลด
  แตกไฟล์ทับ และเปิด trainer ใหม่ให้เอง
- เช็กเองได้ตลอดจากคลิกขวาไอคอนที่ tray → **Check for updates**
- เรียกแบบไม่ล็อกอินมีเพดาน 60 request/ชั่วโมง/IP ของ GitHub ซึ่งเหลือเฟือสำหรับเช็กตอนเปิดโปรแกรม
  ถ้าชนเพดานหรือเน็ตไม่ติด จะบอกเหตุผลใน log พร้อมลิงก์ให้โหลดเอง
- ต้อง**ปิดเกมก่อนอัปเดต** เพราะ `TBHHook.dll` ถูกล็อกอยู่ในเกม
- ออกเวอร์ชันใหม่: แก้ `<Version>` ใน `TBH_Trainer.csproj` ให้ตรงกับ tag (`v<เวอร์ชัน>`) แล้วแนบ zip ที่มี `TBH Trainer.exe` + `TBHHook.dll` ใน Release

ค่าที่ lock อัตโนมัติ: HP 2,000,000,000 / Attack Speed 50 / Crit Chance 1.0 / Crit Damage 100 / CDR 10 / Armor 5,000,000 (ตอนเปิด God mode)

ปุ่ม **Max stats (all heroes)** ตั้งทั้ง 8 ค่าให้ฮีโร่ทั้ง 3 ช่องพร้อมกัน: Attack Damage 1,000,000 / Attack Speed 50 / Crit Chance 1.0 / Crit Damage 100 / CDR 10 / Armor 5,000,000 / Move Speed 60 / Cast Speed 10

lock ทำงานอยู่ใน hook ที่อยู่ในเกม และผูกกับ**ช่อง** hero ไม่ใช่ตัวละคร จัดทัพใหม่ก็ยังอมตะ ตั้งแต่ v1.4.3 **กด Disconnect หรือปิด trainer แล้ว hook จะหยุดทุกอย่าง** (คืน speed ปกติ) จนกว่าจะ Connect ใหม่

## Auto connect และงานหลัง Connect (v3.5.0)

- **Auto connect when the game is running** (เปิดเป็นค่าเริ่มต้น): connect เองราว 25 วินาทีหลังเกมเริ่ม และ connect ใหม่เมื่อเปิดเกมใหม่
  ทำเฉพาะ build ที่รองรับ เริ่มหลังเช็คอัปเดตเสร็จ และถ้ากด Disconnect จะไม่ต่อกลับจนกว่าจะเปิดเกมใหม่
- **On connect: empty bag, then corrode gear < lv90** (ปิดเป็นค่าเริ่มต้น เพราะลบของถาวร): รอฮีโร่ลงสนาม → Empty bag → Corrode < lv90 → เปิด Auto corrode
  ถ้า Empty bag ไม่สำเร็จจะไม่กัดกร่อน
- ค่าสองช่องนี้เก็บใน `KEWI_TBH.settings.json` ข้าง exe

## แก้ขนาดกระเป๋า (2026-12-24, v3.5.1)

ตั้งแต่เกม 1.4.0 trainer อ่านขนาดกระเป๋าได้ -1 เพราะหยิบ class ที่ถือ `AccountStatus` ผิดตัว ตอนนี้เลือกเฉพาะ class ที่มี static instance ของตัวเอง (อ่านได้ 104 ช่องบน 1.4.3)
Auto corrode จึงเริ่มเมื่อกระเป๋าเหลือที่ว่างไม่เกิน 10 ช่องหลังย้ายของเข้าคลังแล้ว ยังไม่ได้เห็นมันเริ่มเองในเกมบนเวอร์ชันนี้

## รองรับเกม 1.4.3 (2026-12-24, v3.5.0)

เกม 1.4.3 (Steam build 27620430, BuildId 10403, profile `V143`) ชื่อ method ขนาดโค้ด field และ enum ที่ trainer ใช้เหมือน 1.4.2 ทั้งหมด มีแค่ address ที่เลื่อน
RVA ของ ACTk ทั้ง 6 ตัวตรงกับ 1.4.2 จึงแยกสองเวอร์ชันด้วย `BuildProbe` (prologue ของ `zt.xr.lyz`) trainer v3.4.1 และเก่ากว่าจะจำ 1.4.3 เป็น 1.4.2 แล้วใช้ address ผิด
ทดสอบในเกมจริงแล้ว: connect, ล็อกฮีโร่, one-hit, เปิดกล่อง, Empty bag, speed x5, Corrode now (คลังวัตถุดิบยังไม่เห็นรับของเข้าบน 1.4.3)

## รองรับเกม 1.4.2 (2026-12-22, v3.4.0)

เกม 1.4.2 (Steam build 27565965, BuildId 10402, profile `V142`) ชื่อ class/method เลื่อนไป 1-2 ตัวอักษรจาก 1.4.0
file offset = RVA - 0x1800 ค่า RVA ทั้งหมดอยู่ใน `GameBuildProfile.cs` และ `TBHHook\dllmain.cpp`

ทดสอบในเกมแล้ว: Connect, ปิด ACTk, Max stats, god mode, one-hit kill, Speedhack 5x, เปิดกล่องอัตโนมัติ, อ่านค่าปนเปื้อน

แมปแล้วแต่ยังไม่เห็นทำงานจริงบน 1.4.2:

- กัดกร่อน: ผ่านแค่ dry run (อ่านสถานะ Cube และรายการของ ยังไม่ได้กัดกร่อนของจริง)
- Bag -> stash, Sort stash by tabs, เพิ่มของเข้าคลังวัตถุดิบ DLC

## รองรับเกม 1.4.0 (2026-12-17, ออกใน v3.3.0)

เกม 1.4.0 (Steam build 27463933) เป็นอัปเดตใหญ่: คลาสเพิ่มจาก 23,713 เป็น 26,511, มีด่านใหม่ (crack, dungeon, guild boss),
Cube ถูกเขียนใหม่ (166 → 310 method) และ **เกมมีระบบกัดกร่อนอัตโนมัติของตัวเอง** (Cube auto trigger / AutoCorrosion)

จับคู่จาก Il2CppDumper dump ของ 1.4.0 เทียบกับ 1.3.1: คลาสจับด้วยรูปร่าง (ชนิด field + signature ของ method),
method จับด้วย signature ในคลาส แล้วแยกตัวปลอม (clone) ด้วยจำนวน call site `E8` ใน GameAssembly.dll — file offset = RVA - 0x1600

| ส่วน | 1.4.0 |
|---|---|
| ACTk 6 ตัว | ตรง prologue ทั้ง 6 (boei / boej / boek / bodm / Update / OnApplicationPause) |
| Hero stats, god mode, one-hit | Unit field ที่ใช้ไม่ขยับ (0x100–0x2F8), health controller pp → qa layout เดิม, max HP +0x50 |
| เปิดกล่อง | zt.xl.lub (ตัวที่ StageBox ใช้, 94 call) |
| Bag → stash, ช่อง, คลัง | tc.kcx (drop), tc.kej (uid), zt.Stash.nhh |
| คลังวัตถุดิบ DLC | zt.xy.mbu (DLC), mca (นับ), mbx (เพิ่ม) |
| ค่าบัญชี | AccountStatus.who / whp |
| จัดเรียงคลัง/กระเป๋า | zt.Stash.nhf, zt.xl.lsv |
| ค่าปนเปื้อน, นับการสุ่มกล่อง, ดูฮีโร่ตาย | mfr / mef, StageManager.kvx, Hero.ifm |
| **กัดกร่อน (ปุ่ม + สวิตช์)** | **ปิดไว้บน 1.4.0** — Cube เปลี่ยนเกือบทั้งคลาส ยังไม่ได้แมปตัวกด/สถานะ cube |

### กัดกร่อนบน 1.4.0 — ใช้ได้แล้ว (2026-12-18)

ปุ่ม Corrode < lv90 now และสวิตช์ Auto corrode เปิดให้ใช้บน 1.4.0 แล้ว

| หน้าที่ | 1.4.0 | ยืนยันจาก |
|---|---|---|
| นับของใน Cube | `zt.Cube.les()` 0xA6B0C0 | โค้ด: นับ CubeInData ที่ IsEmpty = false |
| เลือกสูตร | `zt.Cube.lhl(ERecipeType)` 0xA70BF0 | |
| ใส่ของ | `zt.Cube.lkb(ESlotType,int)` 0xA7A700 | EAddCubeResult เพิ่มค่า 24-29 ต่อท้าย |
| กดกัดกร่อน | `zt.Cube.liv(bool)` 0xA75BB0 เรียกแบบ `liv(false)` | ตัวเดียวกับที่ระบบ auto corrosion ของเกมเรียก |
| Cube ทำงานอยู่ | `zt.Cube.leo()` 0xA6ADD0 | ระบบ auto ของเกมรอจนเป็น false |
| สูตรปัจจุบัน | static `bwlr` (zu), `zu.nlr()` 0xBE19F0 → ERecipeType (CORROSION = 9) | อ่านสด |
| พร้อมกด | static `bool bwmj` | อ่านสด: false ตอนว่าง, true ตอนมีของ |

หาจาก hook คำสั่ง **74** (อ่าน static field ของ Cube อย่างเดียว, `tools\cube_probe.ps1`) สามรอบ: ว่าง / ใส่ของ lv80 / เอาออก
แล้วเทียบกับโค้ดของ `RunAutoAlchemyAndCorrosionRoundAsync`

ทดสอบ 2026-12-18 ด้วย `tools\corrosion_test.ps1 -Run -Slot 4 -Key 531171` (Uncommon lv80): เลือกสูตร → ใส่ของ Success →
trigger → 1.5 วินาทีของถูกลบ, Cube ว่าง, ค่าปนเปื้อน 187 → 188

god mode: `pw.igj` (damage override ของ health controller ฝั่ง monster/hero บางตัว) เปลี่ยน prologue เป็น
`mov rax,rsp; mov [rax+8],rbx; mov [rax+10h],rdi; push rbp` — detour รับได้ทั้งแบบเก่าและแบบนี้ (12 byte, ไม่มี RIP-relative)

**ยังไม่ได้ทดสอบในเกม**

## เปลี่ยนแปลงใน v3.2.0 (2026-12-01)

นำเข้าจาก `TBH-Trainer-3.0.0-local-src-20261130.zip` (ฐาน v3.1.0) แล้ว merge กับ v3.1.1 หัวข้อย่อยด้านล่างคัดมาจาก README ของ build นั้นตามเดิม ยกเว้นเรื่องปิด auto update ที่ไม่ได้นำมา

### ต่อจากงานของเพื่อน: สวิตช์กัดกร่อน, ปุ่มกัดกร่อน, ปุ่มจัดคลัง (2026-11-30)

กลุ่ม **4. Boxes & Stash** มีของใหม่ 3 อย่าง (กัดกร่อนใช้ได้เฉพาะเกม 1.3.2):

| ตัว | ทำอะไร |
|---|---|
| **Auto corrode gear < lv90 when the bag is full** | สวิตช์ของ auto corrode ของเพื่อน **ค่าเริ่มต้นปิด** ติ๊กแล้วเปิดทันที ไม่มี popup ถาม เงื่อนไขเดิม: กล่องเปิดไม่ได้ + ย้ายเข้าคลังแล้วกระเป๋ายังเหลือว่างไม่เกิน 10 ช่อง → กัดกร่อน 10 ชิ้น |
| **Corrode < lv90 now** | กัดกร่อนอุปกรณ์ lv1–89 ทั้งหมดในกระเป๋าทันทีไม่ต้องรอเต็ม กดแล้วเริ่มทันทีไม่มี popup ถาม (log บอกจำนวนแยกระดับ) กดซ้ำระหว่างทำ = หยุด (ชิ้นที่อยู่ใน cube แล้วจะทำจนจบ) ทำงานได้แม้ปิด auto bag |
| **Sort stash by tabs** | จัดของที่อยู่ในคลังแล้วตามผังเดียวกับ bag → stash: อาวุธ/เกราะ 1→4→7, เครื่องประดับ 2→5→7, วัตถุโบราณ 3→6→7, อื่นๆ 7 แล้วกดเรียงของเกมทุกหน้า |

กติกาที่ใช้ร่วมกัน: ไม่แตะวัตถุโบราณ (gear lv ≤ 0) และ gear lv90+ เลย, cube ต้องว่าง, ทีละชิ้น

**จัดคลังกับคลังวัตถุดิบ (DLC):** ขั้นแรกย้ายวัตถุดิบที่อยู่ในคลังปกติเข้าคลังวัตถุดิบก่อน
- ย้ายเข้าคลังวัตถุดิบพิสูจน์แล้วเฉพาะจากกระเป๋า จึงทำเป็น คลัง → ช่องว่างในกระเป๋า (ภายในขนาดกระเป๋าจริง) → คลังวัตถุดิบ
- ตรวจทุกขั้น: ช่องต้นทางต้องว่าง, จำนวนในคลังวัตถุดิบต้องเพิ่ม; ถ้าจำนวนเพิ่มแต่ของยังอยู่ (= ของซ้ำ) หรือของหายระหว่างทาง → หยุดทั้งงานทันทีและบอกสาเหตุ
- ชนิดที่คลังวัตถุดิบไม่รับ (เช่น OFFERING / ETC) → ย้ายกลับช่องเดิม และจำไว้ไม่ลองซ้ำ จากนั้นไปอยู่หน้า 7 ตามผัง
- ย้ายระหว่างหน้าเฉพาะลงช่องว่าง ถ้าเกมสลับของแทนการย้าย → หยุดทั้งงาน
- ต้องมีช่องว่างในกระเป๋าอย่างน้อย 1 ช่อง ไม่งั้นข้ามขั้นวัตถุดิบ (บอกใน log)

คำสั่ง hook: 71 corrode now (0 = นับ/สถานะ, 1 = เริ่ม, 2 = หยุด), 72 auto corrode เปิด/ปิด,
73 sort stash (1 = เริ่ม, 0 = สถานะ/รายงาน) — trainer ถามสถานะทุก 1.5–2 วินาทีบน UI thread
ทดสอบในเกม 1.3.2 แล้ว (2026-12-01)

### สรุปงานวันที่ 2026-11-23

แก้เฉพาะ hook — วางไฟล์ 16:33 hash ตรง รายละเอียดในหัวข้อ "Auto bag กัดกร่อนอุปกรณ์ < lv90 อัตโนมัติ"

| เรื่อง | ผล |
|---|---|
| รอบ x5 3:18 ชม. | 212,414 kills, 84 กล่อง (50 ธรรมดา, 34 บอส) 0.42/นาที, บอส 401, ฮีโร่ไม่ตาย, ค่าปนเปื้อน -57/ชม. |
| Auto corrode ทำงานจริงครั้งแรก | กัดกร่อน 10 ชิ้น ค่าปนเปื้อน +11 (ระดับต่ำก่อน) แล้วหยุด |
| สาเหตุที่หยุด 1 | เกมขึ้น INVEN FULL ตั้งแต่ 100/104 แต่เงื่อนไขเดิมรอครบ 104 |
| สาเหตุที่หยุด 2 | แท็บคลัง 1, 4, 7 เต็ม → auto bag เคลียร์หยุดกลางทาง → เงื่อนไขเดิมไม่กัดกร่อน → กระเป๋าค้าง 104/104 |
| แก้ | INVEN FULL (กล่องเปิดไม่ได้) → ย้ายของที่ย้ายได้ก่อน → ถ้ายังว่างไม่เกิน 10 ช่อง → กัดกร่อน 10 ชิ้น (รวมกรณีคลังเต็ม) |
| ต้องทำเอง | เคลียร์แท็บคลัง 1, 4, 7 — ไม่งั้นอุปกรณ์ lv90 ค้างในกระเป๋า; แท็บ 7 เต็มด้วยผลไม้โรคระบาด 150103 |
| ยังไม่ได้ยืนยัน | ตัวใหม่ทำงานในเกมหรือยัง — ดู `corroded N` ใน Self-check หลังเข้าด่าน |

### สรุปงานวันที่ 2026-11-20

รายละเอียดอยู่ในหัวข้อ "Auto bag กัดกร่อนอุปกรณ์ < lv90 อัตโนมัติ" และ "สำรวจ: กัดกร่อนอุปกรณ์ < lv90" ด้านล่าง
แก้เฉพาะ hook (`TBHHook.dll`) — trainer (`KEWI_TBH.exe`) ไม่ได้ build ใหม่ วางไฟล์ล่าสุด 11:02 hash ตรง

| เรื่อง | ผล |
|---|---|
| วิเคราะห์รอบ x5 13:14 ชม. | 390 กล่อง (~29.5/ชม.), กล่องธรรมดาทุก 3.29 นาที, กล่องบอส 11.8% ต่อบอส, ฮีโร่ไม่ตาย — อัตรากล่องขึ้นกับด่าน |
| อธิบาย auto bag | ย้ายเมื่อกล่องเปิดไม่ได้; อุปกรณ์ < lv90 ไม่ย้าย (ไม่มี API ขาย/ทิ้ง) จึงสะสมจนกระเป๋าเต็ม |
| ตัวเลข "N free" เดิมผิด | มาจากตาราง 260 แถวของเกม ไม่ใช่ความจุจริง — เปลี่ยนเป็น `N/104 slots used` |
| ความจุกระเป๋าจริง | `EAccountStatus.MaxInventorySlot` (25) + 20 ช่องพื้นฐาน: อ่านได้ 84, นับในเกมได้ 104 ช่อง (14×7 + 6) |
| หาคำสั่งกัดกร่อนในโค้ดเกม | กัดกร่อนทำผ่านคิวบ์ → `CorrosionFunction` (request ไปเซิร์ฟเวอร์); เส้นทาง jki → jmk → jle → jnr (RVA ในหัวข้อด้านล่าง) |
| คำสั่งทดสอบ 70 + `tools\corrosion_test.ps1` | dry run (ไม่เปลี่ยนอะไร) / `-Run -Slot n -Key k` กัดกร่อน 1 ชิ้น — ทดสอบในเกม 3 รอบ กัดกร่อนได้จริง |
| **รอบที่ 2 กัดกร่อนผิดชิ้น** | กระเป๋าเลื่อนระหว่าง dry run กับรันจริง → Arcana lv80 หายแทน Immortal ที่อนุมัติ — แก้: รันจริงต้องระบุ `-Key` |
| ค่าปนเปื้อนต่อชิ้น (lv80) | Uncommon +2, Immortal +10, Arcana +23 |
| ตัวตรวจผลการกัดกร่อน | เกมเคลียร์ช่องกระเป๋าช้ากว่า 15 วินาที — นับสำเร็จเมื่อคิวบ์ว่าง+ของหายจากตารางไอเทม (รอบ 3: 2.1 วินาที) |
| **Auto corrode ใน auto bag** | กล่องเปิดไม่ได้ + เคลียร์แล้วย้ายอะไรไม่ได้ + กระเป๋าเต็มถึงความจุ → กัดกร่อนครั้งละ ≤10 ชิ้น ระดับต่ำสุดก่อน, คิวบ์ต้องว่าง, มีของค้างในคิวบ์ → ปิดตัวเอง |
| ยังไม่ได้ทดสอบ | เส้นทางอัตโนมัติ (ต้องรอกระเป๋าเต็มจริง ~26 ชม. ที่ ~3.7 ชิ้น/ชม.) — ดู `corroded N` ใน Self-check |

### สรุปงานวันที่ 2026-10-28

รายละเอียดอยู่ในหัวข้อย่อยด้านล่าง ทั้งหมดทดสอบในเกม 1.3.2 แล้ว

| เรื่อง | ผล |
|---|---|
| ฮีโร่ตายทั้งที่ god mode เปิด | แก้แล้ว: detour `pl.hby` เพิ่ม + เขียน stat dictionary บน main thread — x5 2.4 ชม. ไม่ตายเลย |
| มอนตายช้าเมื่อปิด one-hit kill | แก้แล้ว: Attack Damage / Damage Addition เขียนลง stat dictionary (field บน Unit เป็นแค่สำเนา) |
| `StageCount Error` ใน Player.log | ไม่ใช่บั๊ก trainer — เกมเขียนเอง 1 ครั้งต่อการผ่านด่าน Plague |
| วัตถุโบราณไม่เข้าคลัง | แก้แล้ว: relic (gear lv ≤ 0) ย้ายเข้าคลังเสมอ |
| แยกของลงหน้าคลัง | อาวุธ/เกราะ 1→4→7, เครื่องประดับ 2→5→7, วัตถุโบราณ 3→6→7, อื่นๆ 7 (gear < lv90 ยังอยู่ในกระเป๋า) |
| เรียงคลัง + กระเป๋าอัตโนมัติ | เรียกปุ่มเรียงของเกมเองหลังย้ายเสร็จ — เรียงทีละหน้า ไม่ปนหน้า |
| คลังเขียวรับอะไร | รับ DECORATION / SOULSTONE / ENGRAVING / INSCRIPTION / CRAFTING — ไม่รับ OFFERING / ETC (ไปคลังปกติหน้า 7) |
| ตัวนับบอสด่าน + ค่าปนเปื้อน | กล่องบอสตามจำนวนบอสที่ฆ่า (x5 ได้กล่องรวม ~1.3–1.9×), ค่าปนเปื้อนลดเอง ~57–60/ชม. ตามเวลาจริง |
| log สั้นลง | Connect 1 บรรทัด, Self-check ~9 บรรทัด, Empty bag ~3 บรรทัด, ทุกบล็อกมีบรรทัด `--- ...: end ---` |
| ไม่ทำ | เพิ่มอัตรากล่อง / บังคับระดับไอเทมตอนเปิดกล่อง (ดูหัวข้อ "ขอแล้วไม่ทำ") |

ไฟล์ zip source `D:\TrainerBuild\TBH-Trainer-3.0.0-local-src-20261028.zip` ทำไว้**ก่อน**งานส่วนใหญ่ในตารางนี้
(ยังไม่มี relic, หน้าคลัง, การเรียง, แก้ฮีโร่ตาย และ log สั้น) ผู้ใช้ตัดสินใจไม่ทำ zip ใหม่ — ถ้าจะส่งให้ KEWI ต้องทำใหม่ก่อน

**แปะ log มาคุย:** แปะเฉพาะตั้งแต่ `--- Self-check ...` ถึง `--- Self-check: end ---` ก็พอ (และบล็อก Empty bag ถ้าเกี่ยวกับคลัง)

### Auto bag กัดกร่อนอุปกรณ์ < lv90 อัตโนมัติ (2026-11-20, game 1.3.2 เท่านั้น)

ทำงานเป็นส่วนหนึ่งของ auto bag (เปิดอยู่เมื่อ auto bag ON) โค้ด: `AutoCorrodeStart` / `AutoCorrodeTick` ใน dllmain.cpp

- **เริ่มเมื่อไหร่ (แก้ 2026-11-23):** ตัวเปิดกล่องเปิดไม่ได้ → auto bag เคลียร์กระเป๋า → หลังเคลียร์**กระเป๋ายังเหลือว่างไม่เกิน 10 ช่อง**
  → กัดกร่อนอุปกรณ์ < lv90 ครั้งละไม่เกิน **10 ชิ้น**
  - ไม่ทำตอนกด Empty bag เอง
  - **ทำด้วยถ้าการเคลียร์หยุดเพราะแท็บคลังเต็ม** (ของ lv90+ ค้างในกระเป๋า กล่องก็เปิดไม่ได้เหมือนกัน)
  - ความจุกระเป๋า = `EAccountStatus.MaxInventorySlot` (25) **+ 20 ช่องพื้นฐาน** — ยืนยันแล้ว 2026-11-20:
    ค่าอ่านได้ 84, ในเกมนับได้ 104 ช่อง (14 แถว × 7 + แถวสุดท้าย 6 ช่อง, ช่องที่ 7 คือปุ่ม + ซื้อช่องเพิ่ม)
  - ถ้าอ่านความจุไม่ได้ → ใช้เงื่อนไขเดิม "เคลียร์แล้วย้ายอะไรไม่ได้เลย"
- **ทำไมต้องแก้ (2026-11-23, x5 3:18 ชม.):** ทำงานได้ 1 รอบ (`corroded 10`, ค่าปนเปื้อน +11) แล้วหยุด 2 สาเหตุ:
  1. เกมขึ้น "INVEN FULL" ตั้งแต่ 100/104 (กล่องต้องมีที่ว่างพอใส่ของข้างใน) แต่เงื่อนไขเดิมรอให้ครบ 104 → `bag is not full (100/104)`
  2. แท็บคลัง 1, 4, 7 เต็ม → การเคลียร์หยุดกลางทาง → เงื่อนไขเดิมไม่ทำ → กระเป๋า 104/104 ค้าง
     (แท็บ 7 เต็มไปด้วยผลไม้โรคระบาด 150103 ที่ Material Stash ไม่รับ และอุปกรณ์ lv90)
- **เลือกชิ้นไหน:** ระดับต่ำสุดก่อน แล้วเลเวลต่ำสุด เฉพาะอุปกรณ์ที่มีเลเวล 1–89 ไม่แตะ relic หรือ lv90+
- **ทีละชิ้น:** อ่านช่อง → เลือกสูตร → ใส่คิวบ์ → trigger ในเฟรมเดียว (กระเป๋าขยับระหว่างนั้นไม่ได้) แล้วรอคิวบ์ว่าง+ของหาย สูงสุด 15 วินาที
- **ความปลอดภัย:**
  - ทำเฉพาะตอนคิวบ์ว่างและไม่ busy (คิวบ์มีของของคุณอยู่ → ไม่ทำ)
  - ของที่คิวบ์ไม่รับ → จำ uid ไว้ ไม่ลองซ้ำ
  - ถ้ามีของค้างในคิวบ์ → ปิด auto corrode เองจนกว่าจะเปิดเกมใหม่
- เสร็จแล้วรีเซ็ตตัวเปิดกล่องให้ลองเปิดต่อทันที
- **Self-check** บรรทัด bag: `N/104 slots used` และ `corroded N (contamination +X)` ต่อท้ายด้วย refused / OFF / เหตุผลถ้ามี
  - จำนวนในกระเป๋าและความจุอ่านจาก main thread ทุก 5 วินาที (Self-check รันบน worker thread)
  - ตัวเลข "N free" แบบเก่ามาจากตาราง 260 แถวของเกม ไม่ใช่ความจุจริง จึงเอาออก
- ยังไม่ได้ทดสอบเส้นทางอัตโนมัติในเกม (ต้องรอกระเป๋าเต็มจริง) ตัวกัดกร่อนแกนเดียวกันทดสอบมือผ่านแล้ว (คำสั่ง 70 ด้านล่าง)

### สำรวจ: กัดกร่อนอุปกรณ์ < lv90 (2026-11-20)

ที่มา: auto bag ไม่ย้ายอุปกรณ์ต่ำกว่า lv90 ของพวกนี้จึงสะสมในกระเป๋าจนเต็ม แล้วกล่องเปิดไม่ได้
ขั้นแรกอ่านโค้ดเกม 1.3.2 ด้วย `tools\il2dump` + `dumpbin` (ไม่แตะเกม) แล้วทำคำสั่งทดสอบ 70 และ auto corrode ตามลำดับ

- การกัดกร่อนทำผ่าน**คิวบ์** และเป็น request ไปเซิร์ฟเวอร์ (`TaskbarHero.CorrosionFunction : InventoryFunction`)
  - `CorrosionFunctionRequest`: `items` (InventoryConsumeItem[]), `useBoxKeyList` (ulong[]), `cubeLev` (int)
  - `CorrosionFunctionResult`: `isSuccess`, `removed` (ของที่ถูกลบ), `counts`, `pollutionValue` (ค่าปนเปื้อนใหม่)
- เส้นทางของปุ่มในเกม (1.3.2 RVA):
  - `CubeTriggerToggleButton.ndp` / `UI_Cube.niy` → `xo.Cube.jle()` 0x968460
  - → `<TriggerCurrentRecipeLogic>` MoveNext 0x97FEC0: อ่านชนิดสูตรจาก `xp.lel()` (ERecipeType ของสูตรที่เลือกอยู่),
    เช็ก `PlaguelandsController.khc(ESTAGEDIFFICULTY)` ด้วย
  - → `xo.Cube.jnr()` 0x972340 = `TryCorrosionAsyncBackend` (MoveNext 0x983060, ยืนยันด้วย disassembly)
  - → `zw.lwo(List<ExchangeIngredient>, int cubeLev, Action<zh>, Action)` 0xAF1CE0 สร้าง `CorrosionFunctionRequest` แล้วส่ง
  - `ExchangeIngredient` = { ulong UniqueId, uint Quantity }
- ของที่จะกัดกร่อนต้องอยู่ในช่องคิวบ์ก่อน (`validCorrosionItems` สร้างจาก `CubeInData`)
  ใส่ของจากช่องกระเป๋าเข้าคิวบ์: `xo.Cube.jmk(ESlotType, int)` 0x96D000 → `EAddCubeResult` (calls=12)
- รุ่นก่อนเคยลองแล้วล้มเหลว (เรียกแค่ `Cube.izp()` แล้วคิวบ์ไม่ใช้ของ) — น่าจะเพราะไม่ได้ใส่ของเข้าคิวบ์
  หรือสูตรที่เลือกอยู่ไม่ใช่ CORROSION ต้องตรวจสองข้อนี้ก่อนทดสอบใหม่
- เงื่อนไขใน `TriggerCurrentRecipeLogic`: `Cube.jnw()` ต้องเป็น false (คิวบ์ไม่ busy), `Cube.bilc` (+0x219) ต้องเป็น true
  — เกมคำนวณเองใน `Cube.jku` ทุกครั้งที่ของในคิวบ์เปลี่ยน สำหรับ ALCHEMY และ CORROSION คือ `jjb()` (จำนวนของในคิวบ์) > 0
  จึงใส่ชิ้นเดียวก็พอ; jump table ของ jku ยืนยัน CORROSION = 9
- **คำสั่งทดสอบ 70 (hook เท่านั้น ไม่ต้อง build trainer ใหม่)** สั่งผ่าน `tools\corrosion_test.ps1`
  - `.\corrosion_test.ps1` = dry run: อ่านสถานะคิวบ์ (จำนวนของ, busy, สูตร, ready), ค่าปนเปื้อน และเลือกของ — ไม่เปลี่ยนอะไร
  - `.\corrosion_test.ps1 -Run [-Slot n]` = ทำจริงชิ้นเดียว: `jki(9)` เลือกสูตร → `jmk(INVENTORY, slot)` ใส่คิวบ์
    → ตรวจว่าคิวบ์มี 1 ชิ้นและ ready → `jle()` trigger → เฝ้าช่องกระเป๋าและค่าปนเปื้อนสูงสุด 15 วินาที
  - ไม่ยอมทำถ้าคิวบ์มีของอยู่ก่อน, คิวบ์ busy, ไม่ใช่เกม 1.3.2 (buildId 10302) หรือของไม่ใช่อุปกรณ์ที่มีเลเวล 1–89
  - หยุดทันทีถ้าขั้นไหนไม่ตรงที่คาด และบอกว่าของค้างอยู่ในคิวบ์หรือไม่
  - การกัดกร่อน**ลบของถาวร**และเป็นการกระทำที่ส่งไปเซิร์ฟเวอร์
- **ทดสอบในเกม 2026-11-20 — ได้ผล:** กระเป๋าช่อง 0 key=311171 Uncommon lv80
  - `jki(9)` คืน 1 สูตรเป็น 9 → `jmk` ได้ Success คิวบ์ 1 ชิ้น ready 1 → `jle()` คิวบ์ busy
  - ภายใน 15 วินาที คิวบ์ว่าง ไม่ busy ค่าปนเปื้อน 277 → 279 (+2)
  - dry run ถัดมา: อุปกรณ์ < lv90 ในกระเป๋า 8 → 7 ชิ้น ช่อง 0 ไม่มีของนั้นแล้ว และสูตรที่เลือกกลับเป็น -1 (เกมรีเซ็ตเอง)
  - ตัวตรวจผลรุ่นแรกรายงานผิดว่า "nothing happened" เพราะดูแค่ช่องกระเป๋า ซึ่งเกมเคลียร์ช้ากว่า 15 วินาที
    แก้แล้ว (ยังไม่ได้วางไฟล์): นับว่าสำเร็จเมื่อคิวบ์ว่างและไม่ busy และ (ช่องเปลี่ยน หรือของหายจากตารางไอเทม หรือค่าปนเปื้อนขยับ)
- **รอบที่ 2 (2026-11-20) — กัดกร่อนผิดชิ้น:** ผู้ใช้อนุมัติ Immortal lv80 ที่ dry run เห็นในช่อง 1
  แต่ตอนรันจริงกระเป๋าเลื่อนไปแล้ว ช่อง 1 กลายเป็น **Arcana lv80 (key=525173)** ซึ่งถูกกัดกร่อนแทน (ค่าปนเปื้อน 279 → 302, +23)
  ส่วน Immortal ย้ายไปช่อง 3 ไม่ถูกแตะ
  - แก้: รันจริงต้องระบุ `-Key` (รหัสไอเทมจาก dry run) ส่งไปที่ `reserved` (+28) ของ TBHTrainerHeroes
    hook หยุดถ้าของในช่องมี key ไม่ตรง และสคริปต์ไม่ยอม `-Run` ถ้าไม่มี `-Key`
  - วางไฟล์ hook ที่มีการเช็ก key และตัวตรวจผลใหม่แล้ว (2026-11-20 10:29, hash ตรง)
  - ค่าปนเปื้อนต่อชิ้นขึ้นกับระดับ: Uncommon lv80 = +2, Immortal lv80 = +10, Arcana lv80 = +23
- **รอบที่ 3 (2026-11-20) — สำเร็จ ตัวตรวจผลใหม่ทำงานถูก:** `-Run -Slot 3 -Key 354171` (Immortal lv80)
  key ตรง → เลือกสูตร → Success → trigger → **2.1 วินาที** คิวบ์ว่าง ของหายจากตารางไอเทม (ช่องกระเป๋ายังแสดงอยู่)
  ค่าปนเปื้อน 305 → 315 (+10) → `RESULT: the item was corroded`

### Bag → stash แยกของลงหน้าคลัง (2026-10-28)

คลังธรรมดาเป็นช่องเรียงต่อกัน UI แบ่งเป็น 7 หน้า หน้าละ 49 ช่อง (ช่อง i อยู่หน้า i / 49) กฎเดิมยังอยู่ทั้งหมด
(gear ต่ำกว่า lv90 ไม่ย้าย, relic ย้ายเสมอ, วัสดุเข้าคลังเขียวก่อน, วัสดุซ้อนกองเดิมได้ทุกหน้า) เปลี่ยนแค่การเลือกช่องว่าง:

| ของ | หน้าหลัก | ถ้าเต็ม |
|---|---|---|
| อาวุธ + เกราะ (category 4/5 จาก parts 1–6) | 1 | 4 → 7 |
| เครื่องประดับ (category 6 จาก parts 7–10) | 2 | 5 → 7 |
| วัตถุโบราณ (gear lv ≤ 0) | 3 | 6 → 7 |
| อื่นๆ (วัสดุที่คลังเขียวไม่รับ ฯลฯ) | 7 | — |

แต่ละกลุ่มมีหน้าสำรองของตัวเอง ไม่ปนกัน หน้า 7 เป็นที่สุดท้ายที่ใช้ร่วมกัน

~~ไม่มีที่ว่างในหน้าที่กำหนด → หยุดและบอกใน log ว่าหน้าไหนเต็ม~~ ของที่อยู่ในคลังแล้วไม่ถูกย้าย

**แก้ 2026-11-24 — Empty bag ย้ายได้ 0 ชิ้น:** หน้า 1, 4, 7 เต็ม แต่คลังรวมใช้แค่ 176/343
ของชิ้นแรกที่วางไม่ได้ (OFFERING 162006 → หน้า 7 เต็ม) ทำให้**หยุดทั้งรอบ** อาวุธ/เกราะ lv90 ค้างในกระเป๋า 30 ชิ้น กล่องเปิดไม่ได้
- หน้าที่กำหนดเต็มหมด → **วางหน้าไหนก็ได้ที่ว่าง** (หน้า 1 → 7 ช่องว่างแรก) นับใน Self-check: `N put on another tab (their tabs were full)`
- ไม่มีที่ว่างเลยทั้งคลัง / เกมไม่ยอมย้าย → **ข้ามชิ้นนั้นแล้วทำชิ้นต่อไป** ไม่หยุดทั้งรอบ
  note ท้ายรอบบอกจำนวน: `N left: the stash is full`, `N refused by the game`
- ยังหยุดทันทีเหมือนเดิมเมื่อเกมสลับของแทนการย้าย (กันพลาดซ้ำทั้งกระเป๋า)
- **ทดสอบในเกม 2026-11-24 11:11 — ผ่าน:** Empty bag ย้าย 51 ชิ้น (เดิม 0) กระเป๋าเหลือแต่ gear < lv90 46 ชิ้น คลัง 176 → 211/343

**เรียงคลังอัตโนมัติหลังเก็บของ:** ปุ่มเรียงของเกมเรียงเฉพาะหน้าที่เปิดอยู่ ไม่ปนหน้า (ผู้ใช้ทดสอบในเกม)
บน 1.3.2 ปุ่มนั้นคือ `xo.Stash.lal(int หน้า)` (0xA79360, เรียกจาก `UI_RemakeStash.ocv`) และเกมมี `xo.Stash.lak()` (0xA792C0)
ที่วน `lal` ทุกหน้าแต่ไม่ได้ใช้ → hook เรียก `lak()` ครั้งเดียวหลังการย้ายแต่ละรอบจบ (auto stash หรือ Empty bag)
ถ้ามีของถูกย้ายตั้งแต่ครั้งก่อน Self-check บอก `stash tabs sorted N time(s)` (ผู้ใช้ยืนยันว่าเรียงถูกและไม่ปนหน้า)

เรียงกระเป๋าด้วยหลังจากนั้น: `xo.vq.bfv()` (0x9A9B70) คือ routine เดียวกับ `Stash.lal` แต่ส่ง ESlotType 1 (INVENTORY)
ให้ `xo.xi.kvl` / `xy.llp` ตรงที่ `lal` ส่ง 2 เกมมีสำเนาเหมือนกันทุกไบต์ 5 ชุด (bfv, dfc, hiv, jtz, opr — calls=0 เพราะปุ่มเรียกผ่าน delegate)
ใช้ชุดแรก Self-check บอก `bag sorted N time(s)`

**ทดสอบในเกม 2026-10-28:** Empty bag → `stash tabs sorted 1 time(s), bag sorted 1 time(s)` ไม่มี error
กระเป๋าจากช่อง 0, 2–6, 9, 16 (กระจาย) กลายเป็น 0–8 ติดกัน เรียงตามระดับ Immortal → Legendary → Uncommon เหมือนปุ่มของเกม
คลังเรียงทุกหน้าแยกกัน ของไม่ข้ามหน้า (ผู้ใช้ยืนยัน)
ถ้าหน้าต่างคลังเปิดค้างอยู่ ปิดแล้วเปิดใหม่ถึงจะเห็นลำดับใหม่

**คลังเขียวรับอะไร:** ตัวเพิ่มของคลังเขียว (`xo.wb.kcc`, 0xA12260) ไม่ได้เช็ก EMaterialType ตรงๆ จึงวัดจากการย้ายจริงแทน
Inventory scan มีบรรทัด `Material Stash by type` (รับ/ปฏิเสธต่อชนิด) และ `Material Stash refused keys`
EMaterialType: 0 DECORATION, 1 SOULSTONE, 2 ENGRAVING, 3 INSCRIPTION, 4 OFFERING, 5 CRAFTING, 6 NONE, 7 ETC, 8 EVENTTICKET
ที่รู้แน่: 111001 (เศษออบซิเดียน) รับ, ชนิด 0–3 รับในการทดสอบ, 150106 (ผลไม้โรคระบาด, ETC) ปฏิเสธ

วัดจาก Empty bag 2026-10-28 (ย้าย 35 ชิ้น):
- **รับ:** DECORATION, CRAFTING, SOULSTONE (และ ENGRAVING / INSCRIPTION จากการทดสอบก่อนหน้า)
- **ไม่รับ:** ETC — ผลไม้โรคระบาด 150103 / 150105 / 150106;
  OFFERING — หีบวัตถุโบราณปนเปื้อน 161003 / 161004, วัตถุโบราณปนเปื้อน 162003 / 162004 / 162005, และ 160301 / 160302 (ไม่มีชื่อในตาราง)
- **ไม่รับ:** EVENTTICKET — 170103 บัตรของแจ็คโอ (ทรมาน) (เจอครั้งแรก 2026-10-29)
ของที่ไม่รับจะซ้อนกองเดิมในคลังธรรมดา ถ้าไม่มีกองเดิมไปหน้า 7

### log ตอน Connect สั้นลง (2026-10-28)

auto setup เคยพิมพ์ผล hero diagnostics scan ทั้งหมด (~130 บรรทัดต่อการ Connect) ทำให้ log ที่แปะมาคุยยาวเกินจำเป็น
ตอนนี้ตอน Connect พิมพ์บรรทัดเดียว `Heroes on the field: N[, M not spawned yet]` รายงานเต็มยังอยู่ในแท็บ Hero
และปุ่ม **Scan active heroes** ยังพิมพ์ทั้งหมดลง log เหมือนเดิม (`OnScanHeroes`: sender == null = มาจาก auto setup)

ย่อรอบสอง: Connect เหลือ ~3 บรรทัด และ Self-check เหลือ ~7 บรรทัด

- **ตอน Connect:** auto setup ทำงานแบบเงียบ (`_setupOn` ไม่เป็น null)
  - ACTk, inject และ bridge จะพิมพ์ก็ต่อเมื่อพลาด
  - คำตอบ `OK:` ของ Max stats, one-hit, god mode, กล่อง, กระเป๋า และ armor ไม่พิมพ์แยก (`LogSetupResult`) แต่สรุปรวมเป็นบรรทัดเดียว:
    `Auto setup done: ACTk off, hook in | N hero(es) on the field | ON: Max stats, one-hit kill, god mode, auto open boxes, bag to stash.`
  - error ยังพิมพ์เต็มเหมือนเดิม
  - ปุ่ม ACTk Bypass, Max stats และ toggle ต่างๆ เมื่อกดเองยังพิมพ์รายงานเต็ม
  - "Trainer ready" รวม build ที่ติดตั้งไว้แล้ว ส่วน "Connected" รวม PID กับ build แล้ว
- **Self-check:** `RunSelfCheck` ใน hook เขียนใหม่
  - ปกติจะได้บรรทัดเหล่านี้: hook ok, ฮีโร่ + god/one-hit, kills + hero deaths, กล่อง + guard, กระเป๋า + คลัง, x1/x5 อย่างละบรรทัด (`AppendDropStatsShort`), ค่าปนเปื้อน
  - ส่วนที่ผิดปกติยังเขียนชัดเจน เช่น hook หยุด, API ไม่ resolve, ฮีโร่ HP ไม่เต็มหรือช่องว่าง, guard BLOCKED, note ของกระเป๋า, รายละเอียดฮีโร่ตาย
  - Chest log (ปุ่ม / คำสั่ง 37 / `tools\drop_test.ps1`) ยังใช้ `AppendDropStats` แบบยาวเหมือนเดิม
- **Empty bag / bag scan (คำสั่ง 14):** ไม่พิมพ์ของทีละชิ้นแล้ว เหลือ 2 บรรทัด
  - `Bag now: N item(s) | X gear below lv90 (6 Immortal, 3 Legendary, ...) | stash a/b used`
  - `Material Stash: N in it | this session took ... | refused (went to the normal stash): ...`
  - ถ้ามีของที่ควรเข้าคลังแต่ยังค้างในกระเป๋า (lv90+ หรือ relic) จะได้บรรทัด `still in bag: ...` แยกต่างหาก
- **บอกจุดจบของ log:** บล็อกที่มีหลายบรรทัดมีบรรทัดปิด `--- <ชื่อ>: end ---`
  - Self-check, Empty bag, Bag scan, Hero diagnostics scan (ปุ่ม), ACTk Bypass (ปุ่ม), Chest upgrades, Chest log
- **ทดสอบในเกม 2026-10-28 17:04:** Connect 1 บรรทัดสรุป, Empty bag 5 บรรทัด (รวมหัว/ท้าย), Self-check 10 บรรทัด (รวมหัว/ท้าย) ข้อมูลครบ
  - ส่วน `guard a/b` ของบรรทัด boxes จะไม่ขึ้นถ้าเกมยังไม่ได้อ่านค่า guard (ช่วงแรกหลัง Connect) — ไม่ใช่ปัญหา

### ขอแล้วไม่ทำ: เพิ่มกล่อง / บังคับระดับไอเทม (2026-10-28)

- **เพิ่มอัตรากล่องดรอป:** เกมส่ง `pc.EReportType.Box_Normal_Rate` / `Box_StageBoss_Rate` ไปเซิร์ฟเวอร์
  และ v2.5.1 วัดแล้วว่าเขียนค่า +1,000,000% ก็ได้กล่องเท่าเดิม กล่องธรรมดาของ Plague ถูกจำกัดตามเวลาจริง (~4 นาที/ใบ)
  และมี AbuseGuard (ขอกล่อง 20 ครั้งใน 300 วินาที → บล็อก 10 นาที) → ทางที่ได้ผลจริงคือ x5 ฆ่าบอสด่านเร็วขึ้น ซึ่งทำอยู่แล้ว
- **บังคับระดับไอเทมตอนเปิดกล่องเป็น Celestial / Divine / Cosmic:** ผลสุ่มตอนเปิดกล่องมาจากฝั่งเซิร์ฟเวอร์
  และเกมมี `EReportType.Grade_Celestial / Grade_Divine / Grade_Cosmic` (รายงานการได้ของระดับสูง) รวมถึง `Save_Tampered`
  → แก้ฝั่งเครื่องไม่ได้ของจริง และเสี่ยงโดนตรวจ จึงไม่ทำ

## เปลี่ยนแปลงใน v3.1.1 (2026-10-30)

**แก้เกมกระตุกหลังกด Connect** (v3.1.0 ทำให้เกมเหลือ 2–3 fps เมื่อเล่นไปนานๆ)

- สาเหตุ: Auto open boxes เรียก `FindObjectsOfType` ทุก 250 ms และตัวอ่าน AbuseGuard (เพิ่มใน v3.1.0) เรียกทุก 1 วินาที
  คำสั่งนี้ไล่ค้น object ทั้งฉาก ในเซสชันที่เล่นมานานกินเวลาหลายร้อย ms ต่อครั้ง
  - วัดจากตัวนับเฟรมของ hook: Connect อยู่ 2–3 fps, สั่งพัก hook 60 fps, ปิดเฉพาะ Auto open boxes ~43 fps
- ตอนนี้เก็บผลค้นไว้หลัง GC handle แล้วค้นใหม่ทุก 10 วินาที (กล่อง) / 30 วินาที (guard) — ฟีเจอร์ไม่ได้ปิด กล่องยังเปิดทุก 2 วินาที
  - กล่องที่ถูกทำลายไปแล้ว (เปลี่ยนด่าน) ดูจาก `m_CachedPtr` (+0x10) จะถูกข้ามและสั่งค้นใหม่ทันที ไม่ให้เข้าใจผิดว่ากระเป๋าเต็ม
  - Unity 6: `il2cpp_gchandle_*` ใช้ handle ขนาด pointer (64 bit) ถ้าประกาศเป็น `uint32_t` เกม crash
- อ่าน AbuseGuard จาก static field ของ singleton `ob<T>` ก่อน ไม่ต้องค้นฉาก ไม่เรียก getter เพราะ getter (`gnl`) จะสร้าง GameObject ใหม่ถ้ายังไม่มี
  - guard มีอยู่จริงเมื่อเกมเรียก getter ครั้งแรกเท่านั้น จึงอาจขึ้น "not read yet" ช่วงต้นเซสชัน
- ค้นด้วย `FindObjectsByType(Type, FindObjectsSortMode.None)` แทน `FindObjectsOfType` (ไม่เรียงตาม instance ID)
  - วัด A/B ในเซสชันเดียวกัน วิธีละ 48 ครั้ง: 14.9 ms เฉลี่ย / 21.5 ms ช้าสุด → 8.3 ms / 11.1 ms
  - Self-check แสดงเวลาค้นของแต่ละวิธี
- ผลรวม: หลัง Connect เกมอยู่ 59–60 fps เปิดทุกฟีเจอร์

## เปลี่ยนแปลงใน v3.1.0 (2026-10-28)

เดิมเป็น build ที่แก้ในเครื่องต่อจาก v3.0.0 (ย้ายของที่แก้ใน `TBH-Trainer-2.4.0` มาใส่) ทดสอบในเกมแล้วใช้งานได้ดี
จึงตั้งเป็น source หลักและออกเป็น v3.1.0 หัวข้อย่อยด้านล่างคือทุกอย่างที่ต่างจาก v3.0.1

กฎของ v3.0.1 (ของที่ไม่มี level req เข้า stash) ยังได้ผลเหมือนเดิม: กฎเลเวล 90 ใช้กับ gear เท่านั้น
และ gear ที่ level ≤ 0 นับเป็น relic (ดู "Bag → stash ย้ายวัตถุโบราณ" ด้านล่าง)

### เปิด auto update กลับ

ตอนแก้ในเครื่องเคยปิด `Updater.CheckAsync` ไว้ไม่ให้ release เก่าโหลดมาทับ ตอนนี้ของที่แก้อยู่ใน release แล้ว
จึงเปิดคืนทั้งตอนเปิดโปรแกรม (`Shown`) และเมนู **Check for updates** ใน tray

### ไม่เขียนค่าที่เกมรายงานไปเซิร์ฟเวอร์

- คำสั่ง 34 (Chest upgrades / `do chestupgrades` / `do chestread`) **อ่านอย่างเดียว** ทุกกรณี
  - ไม่เขียน drop chance (29/30) ไม่เขียน Plague chest (42–44) และไม่รัน `RunCeilingProbe` ที่เขียนค่าทดสอบแล้วคืน
  - เหตุผล: เกมมี `pc.EReportType.Box_Normal_Rate` / `Box_StageBoss_Rate` ส่งอัตรากล่องไปเซิร์ฟเวอร์ และ v2.5.1 วัดแล้วว่าเขียนไปก็ไม่ได้กล่องเพิ่ม
- **Gold Amount (×1000) ออกจาก Max stats** (`BY_HAND`) จึงไม่ถูกใส่ตอน Connect อีก ยังตั้งเองได้จากแท็บ Hero Stats

### Bag → stash ย้ายวัตถุโบราณ (relic) ด้วย (2026-10-28)

relic เป็นไอเทมชนิด GEAR ที่ไม่มีเลเวล (lv=0, key 7xxxxx เช่น 712008, 722006, 752002, 792001, 792002, 793020, 794006)
กฎ "เก็บเฉพาะ gear เลเวล 90+" จึงทิ้งมันไว้ในกระเป๋า ทั้งที่ลากเข้าคลังเองได้ปกติ
- `BagMoveStep`: gear ที่ level ≤ 0 นับเป็น relic ไม่โดนกฎเลเวล ย้ายเข้าช่องว่างของคลังธรรมดาเหมือนของอื่น
- Inventory scan แสดงเป็น `RELIC ... <- move to stash` และข้อความใน log/tooltip เปลี่ยนเป็น "gear 90+ and relics"

### ค่าสเตตัสแบบ dictionary เขียนจาก main thread เท่านั้น (2026-10-28)

อาการ: ที่ x5 มีฮีโร่ตายและภาพกระตุก (god mode เปิด, 32 locks) — Player.log มี `[System.Stage] StageCount Error` 72 ครั้งใน ~40 นาที
(ทุกครั้งมาจาก `StageManager.jcb(...)` → coroutine → `xi.kxf`) ส่วนรอบก่อนหน้าที่เล่น x1 ราว 8 นาทีมี 7 ครั้ง

สิ่งที่แก้ (ยังไม่รู้แน่ว่าเป็นต้นเหตุ แต่เป็นบั๊กจริง):
- 3.0.0 เขียนสเตตัส 19 ค่า (ต้านทานธาตุ 4 + StatType dictionary 15) ผ่าน `Dictionary.set_Item` ของเกม **จาก worker thread** ทุก ~66 ms
  ไปพร้อมกับที่ main thread อ่าน dictionary เดียวกัน และ set_Item เพิ่ม version ทุกครั้ง ทำให้ enumeration ที่เกมเปิดค้างอยู่พังได้
- ตอนนี้ `ApplyHeroLocks` เขียนค่ากลุ่มนี้เฉพาะบน main thread (`g_mainThreadId` จาก frame hook) และไม่เกิน 2 ครั้ง/วินาที/ฮีโร่
  ค่าที่เป็น field ธรรมดายังเขียนถี่เท่าเดิม
- frame hook มีรอบ ApplyHeroLocks ทุก 10 เฟรมแม้ god mode ปิด (เดิมมีเฉพาะตอน god mode เปิด) เพื่อให้ค่ากลุ่ม dictionary ยังถูกเขียน
- `set_Item` ของ dictionary ทั้งสองชนิดถูก cache ไว้ (`DictSetItem`) ไม่ต้องหาด้วยชื่อทุกครั้ง

**StageCount Error ไม่ได้มาจาก one-hit kill (วัดเมื่อ 2026-10-28):** ปิด one-hit kill แล้วก็ยังเกิด 32 ครั้งใน 18 นาที
และจำนวนเท่ากับบอสด่านที่ฆ่าได้แทบพอดี (32 ต่อ 31 บอส รอบก่อน 72 ต่อ 68 บอส)
call stack คือ `StageManager.jcb` (มอนตาย) → coroutine → `xo.xi.kxf(int)` ซึ่งคืน `TryStageEnterTryResult` คือขั้นตอนลองเข้าด่านถัดไปหลังจบด่าน
→ เป็นข้อความที่เกมเขียนเองทุกครั้งที่ผ่านด่านใน Plague ยิ่งเร็วยิ่งมาก ไม่ใช่สัญญาณว่า trainer ทำพัง
(ข้อสังเกตใน v2.4.1 ว่าเกมค้างตอนถึง 86 ครั้ง และปิด one-hit kill แล้วหาย วัดบนสภาพคนละแบบ — ตอนนั้นยังไม่มี Max stats ที่ใช้งานได้)

### Attack Damage / Damage Addition เขียนลง stat dictionary ด้วย (2026-10-28)

ทดลองปิด one-hit kill แล้วมอน Plague ตายยากมาก ทั้งที่ Max stats ใส่ Attack Damage 1,000,000 ไว้
→ field บน Unit (`+0x104` AttackDamage, `+0x25C` DamageAddition) เป็นแค่สำเนาที่ `Hero.hbf` คัดลอกมาจาก dictionary
ตอนคำนวณดาเมจเกมไม่ได้ใช้ค่าที่เราเขียนลง field
- เพิ่มแถว `Attack Damage (stat)` (StatType 1) และ `Damage Addition (stat)` (StatType 41) แบบ `kStatDict` ค่า 1,000,000 อยู่ใน Max stats
- เขียนบน main thread ไม่เกิน 2 ครั้ง/วินาที เหมือนค่า dictionary ตัวอื่น
- **ได้ผล (2026-10-28):** ปิด one-hit kill ที่ x5 มอนตายเร็วเหมือนเดิม ไม่มีมอนค้างหน้าฮีโร่ ฆ่าบอสด่านได้ 1.74 ตัว/นาที
  (เปิด one-hit kill ได้ ~2.1) กล่อง 0.39 ใบ/นาที ฮีโร่ไม่ตาย
- ข้อจำกัด: ตัวนับ "monsters killed" และตัวจัดการมอนค้างทำงานเฉพาะตอนเปิด one-hit kill
- เทียบในเกมเดียวกันที่ x5 (หลังแก้ dictionary ให้เขียนบน main thread):

  | | one-hit kill ปิด (17:50) | one-hit kill เปิด (35:00) |
  |---|---|---|
  | บอสด่าน/นาที | 1.74 | 2.06 |
  | กล่อง/นาที | 0.39 | 0.43 |
  | มอนค้างที่ต้องช่วย | 5 | 0 |
  | ฮีโร่ตาย / กระตุก | ไม่มี | ไม่มี |

  StageCount Error 114 ครั้ง ≈ บอสที่ฆ่า 113 ตัว ไม่มี exception ใน Player.log → **ใช้ค่าเริ่มต้น (เปิด one-hit kill) ต่อ**

ทำไมตอนใช้ 2.4.0 ไม่เห็นปัญหานี้: one-hit kill ของ 2.4.0 มี detour บน damage ของมอน (`HookedMonsterDamage`)
ที่เปลี่ยนดาเมจจากหมัดฮีโร่เป็น 1e9 — มอนตายจากหมัดฮีโร่เสมอโดยไม่สนสเตตัส 3.0.0 ถอด detour นี้ออก เหลือแค่กด HP มอนเป็น 1 จาก worker thread

### แก้แล้ว: ฮีโร่ตายทั้งที่ god mode เปิด (2026-10-28)

**ผลหลังแก้:** x5 31 นาที — `hero deaths: 0`, มอนค้างไม่เพิ่มเลย (ยังเป็น 15 จากช่วง Connect ที่ฮีโร่ตายไปก่อนแล้ว),
ฮีโร่ฆ่าเอง 34,272 ตัว, บอสด่าน 2.05/นาที, ~56 fps

`do speedwatch` 3 รอบ × 120 วินาทีที่ x5: HP ต่ำสุด 2,000,000,000 ตลอด, god mode บล็อก **0** ครั้ง, เฟรมที่ HP เป็น 0 = 0
แต่จำนวนฮีโร่บนสนามลดเหลือ 2 และบางช่วงเหลือ 1 → ฮีโร่ถูกเอาออกโดย**ไม่ผ่าน HP** (ทฤษฎีค่าฮีลดัน HP ล้นจึงตกไป)

**ระวัง:** speedwatch (คำสั่ง 66) รอผลบน worker thread ทั้งช่วง ระหว่างนั้น heartbeat, one-hit kill และ lock ฝั่ง worker หยุดหมด
มอนจะกองหน้าฮีโร่ และ trainer จะพยายาม inject ใหม่ทุก 8 วินาที — อย่ารันยาวต่อกัน

ตัวดัก: detour `Hero.hbd(Unit killer)` ที่ 0xE19EF0 (1.3.2, คู่ของ `Monster.hbd` ที่ตัวจัดการมอนค้างใช้)
จด killer class, HP/MaxHP ตอนนั้น และ RVA ของ caller 6 ชั้น (`RtlCaptureStackBackTrace`) แล้วเรียกของเดิมต่อเสมอ
แสดงใน Self-check บรรทัด `hero deaths:`

**เจอต้นเหตุแล้ว** — ตาย 2 ครั้งใน 8 นาที เส้นทางเดียวกันทุกตำแหน่ง:
```
hp=0/2000000000 killer=Monster from 0xE41825 0xE3AE9C 0xE18254 0xE139E6
Hero.ele (0xE139B0) -> Hero.hal (0xE18160) -> Unit.hal (0xE3A2B0) -> pl.hby (0xE41730) -> Hero.hbd
```
health controller ของฮีโร่บางตัวเป็นชนิด `pl` และ `pl.hby` หัก HP แล้วสั่งตายเอง ไม่ผ่าน `pp.hby` ที่ god mode ดักไว้
(speedwatch จึงนับได้ 0 ครั้ง) → **แก้:** detour `pl.hby` ด้วย (`HookedPlDamage`, RVA จาก `MonsterDamageRva` ของ profile)
กลืนเฉพาะดาเมจที่เป้าเป็นฮีโร่ (`HealthBelongsToHero || IsHeroHealth`) มอนรับดาเมจตามปกติ
ติดตั้งพร้อม god mode ตอน Connect log จะขึ้น `damage blocked at the source (pp.hby + pl.hby)`

### ย้ายมาจาก 2.4.0

- ตัวนับกล่องแยกตามความเร็ว + อ่าน `StageBoxRequestAbuseGuard` (รายละเอียดด้านล่าง) และ `tools\drop_test.ps1`
- ส่วนอื่นที่แก้ใน 2.4.0 (god mode เฉพาะฮีโร่, ตัวจัดการมอนค้าง, frame hook, AoE 5, Material Stash, 1.3.2, speed 1x, il2dump) 3.0.0 มีอยู่แล้ว

## รองรับเกม 1.3.2 (hotfix, Steam build 26211490, 2026-10-27)

ACTk layout scan หาไม่เจอ (block ของ detector เปลี่ยนรูป: Compare ย้ายจาก +0x190 เป็น +0x340) trainer จึงไม่ inject hook เลย
ไม่มี Il2CppDumper ในเครื่อง และ GameAssembly.dll ของ 1.3.1 ถูก Steam ทับแล้ว เลยเขียนตัว dump เองที่ `tools\il2dump\`:

```
dotnet run --project tools\il2dump -c Release -- <GameAssembly.dll> <global-metadata.dat> dump.txt
dotnet run --project tools\il2dump -c Release -- callers <GameAssembly.dll> <rva-hex>...
```

- อ่าน metadata v31 + หา CodeGenModule (method pointer ต่อ image) และ MetadataRegistration (types, field offsets) ใน DLL
- ออกมาเป็นทุก class / field+offset / method+RVA+flags+ชนิดพารามิเตอร์ และ **จำนวน call site** ของแต่ละ method
- อ่านไฟล์อย่างเดียว ไม่ต้องเปิดเกม

ชื่อ obfuscate สุ่มใหม่ไม่เท่ากันทุก class: ส่วนใหญ่เลื่อน +3/+4 (`sj.iul→iuo`, `Stash.lai→lam`, `wb.kbv→kbz`, `vq.jvb→jvf`,
`vu.jzh→jzl`), AccountStatus +5 (`mnq→mnv`, `mnr→mnw`), method override คงชื่อเดิม (`Monster.hbd`, `pl.hby`, `pp.hby`)
ทุกตัวจับคู่ด้วย class + signature + จำนวน call แล้วเช็ค prologue ด้วย dumpbin — รายละเอียดอยู่ใน `GameBuildProfile.V132`

- ACTk: Check `bblv` 0x763DB0, Compare `bblw` 0x7640F0, CompareExt `bblx` 0x7641D0, SpeedHack Update 0x764D50 / OnApplicationPause 0x764CC0
- InjectionDetector บน IL2CPP เป็น stub ที่ log "not supported" ทุกตัวและเกมไม่เคยเรียกตรงๆ ใช้ `bbla()` (override void) เป็นช่องที่ 6
- Unit / health controller / item layout เหมือน 1.3.1 ทุก offset
- Material Stash ใน hook เลือก RVA ตาม build (`MatStashRva`): count `kcf` 0xA12840, adder `kcc` 0xA12260 (handler ส่ง TargetIndex เป็น key เหมือนเดิม 4 ใน 7 call site)
- ปุ่ม **Dump metadata** (คำสั่ง 43) ทำแบบเดียวกันจากในเกม แต่ใช้ได้เฉพาะตอน hook ถูก inject แล้ว
- **ทดสอบในเกมแล้ว:** ACTk 6/6, อ่านค่าฮีโร่ถูก, ที่ 5x ฮีโร่ฆ่าเอง 2,385 ตัว hook ไม่ต้องฆ่าเลย, เปิดกล่อง 24 กล่อง, Empty bag ย้าย 41 ชิ้น (เข้าแทปเขียว 5)
- **ต่อ trainer ใหม่กับเกมที่เปิดค้างอยู่ได้:** ACTk ขึ้น `Already patched` (ไม่เขียนซ้ำ), hook ตัวเดิมยังอยู่ ตัวนับใน Self-check
  จึงนับต่อจากรอบก่อน (รวม 7,780 ตัวโดยฮีโร่ / 30 ตัวโดย hook ≈ 99.6%) ฮีโร่ที่ยังไม่เกิดตอน Connect ได้ lock ครบเมื่อเกิด

### Speedhack ต่ำสุด 1x (2026-10-27)

แถบเลื่อนเดิมเริ่มที่ 0x ตอนนี้ช่วงเป็น **1x – 5x** (`MinSpeed = 1f` ใน `MainForm.cs`)
พิมพ์ค่าต่ำกว่า 1 ในช่อง Speed จะถูกปัดเป็น 1.00 ข้อความข้างแถบเป็น `(1x - 5x ...)` และขีดบนแถบทุก 1x
แก้เฉพาะ trainer ไม่ต้อง build hook ใหม่

### นับกล่องดรอปแยกตามความเร็ว + ดู AbuseGuard (2026-10-27)

ใช้ตอบว่าเปิด x5 แล้วได้กล่องมากกว่า x1 จริงไหม แก้ใน hook อย่างเดียว ดูผลได้ที่ **Self-check** หรือ `do chestlog` (ปุ่ม Chest log ถูกซ่อนใน 3.0.0 แต่คำสั่ง 37 ยังอยู่ ค่า value = 1 คือล้างตัวนับ)
หรือรัน `tools\drop_test.ps1` ให้สลับความเร็วและเก็บผลเอง

**สูตรดรอปของเกม** (แกะจาก 1.3.2: `0x933000`, `0xB666B0` กล่องธรรมดา, `0xB667A0` กล่องบอสด่าน)
- ทุกครั้งที่มอนตาย เกมสุ่ม `Random.Range(0,1)` เทียบกับโอกาส
  `(อัตราของด่าน + โบนัสคงที่/1000) × (1 + โบนัส%/1000 [+ โบนัส% Plague/1000])`
  - อัตราของด่านมาจาก `StageInfoData.MonsterDropItemRateM` / `BossDropItemRateM` ใน `sharedassets0.assets` เป็นส่วนในล้าน
  - โบนัสอ่านจาก `EAccountStatus`: 4/5 = DropChanceNormal/StageBossChest, 29/30 = ...Percent, 51/52 = ...Plague...Percent
  - ด่านที่ `EContentType = 2` ใช้อัตราพื้นฐานเฉยๆ ไม่บวกโบนัส
- อัตราพื้นฐาน (มอนธรรมดา / บอสด่าน):
  - Normal: 16% ไล่ลงถึง 2% / 100% ไล่ลงถึง 20%
  - Nightmare: 1.5% / 15%
  - Hell: 1% / 10%
  - Torment: 0.8% / 8%
  - Plague: 0.14% / 4%
- ในเกมมีรายงาน `pc.EReportType.Box_Normal_Rate` / `Box_StageBoss_Rate` ส่งไปเซิร์ฟเวอร์ → **ห้ามเขียนทับค่าโอกาสดรอป** (trainer แค่อ่าน)

**`TaskbarHero.StageBoxRequestAbuseGuard`** (`huh` 0x8BE480, `hug` 0x8BE380)
- ทุกครั้งที่ขอกล่อง เกมเก็บเวลาจริง (DateTime ticks) ลง `Queue<long>` และทิ้งรายการที่เก่ากว่า `m_detectionIntervalSeconds`
- ถ้าในคิวมีครบ `m_requestThreshold` จะตั้งเวลาบล็อก (field `long`) เป็น now + `m_blockDurationMinutes`
- ใช้เวลาจริง ไม่ใช่เวลาในเกม → เปิด x5 จะชนเพดานได้เร็วกว่า

**สิ่งที่ hook เพิ่ม**
- `ChestLogTick` สุ่มอ่านจำนวนกล่องที่ถืออยู่ทุก 250 ms (เดิม 1 วินาที)
  - อ่านอีกครั้งทันทีก่อนที่ auto open จะคลิกเปิดกล่อง กันไม่ให้การเปิดกล่องมาหักลบจนกล่องที่เพิ่งดรอปหายจากการนับ
  - ถ้ากล่องดรอปและระบบเปิดอัตโนมัติของเกมเองเปิดกล่องในช่วง 250 ms เดียวกัน ก็ยังนับพลาดได้
- `SpeedBucket` x1–x5 (ปัดเศษ timeScale) เก็บเวลาที่อยู่ในด่าน, จำนวนมอนที่ตาย, กล่องแต่ละชนิด, จำนวนครั้งที่โดน guard บล็อก และเวลาที่ถูกบล็อก
  - เวลาที่ไม่มีมอนตายเกิน 60 วินาที (เมนู/โหลดฉาก) ไม่นับ
  - นับมอนได้เฉพาะตอนเปิด one-hit kill
- `ReadGuard` อ่านค่าตั้ง, จำนวน request ในหน้าต่างเวลา และเวลาบล็อกจาก instance (หาใหม่ทุกวินาทีด้วย `FindObjectsOfType`)
  - field ที่ชื่อถูก obfuscate หาจากชนิดแทน: Queue ตัวเดียว และ long ตัวเดียว
  - อ่านอย่างเดียว ไม่เรียก method ของ guard

**ผลทดสอบ 2026-10-27** (สคริปต์ `drop_test.ps1` สั่ง speed + อ่าน Chest log ผ่าน shared memory, log อยู่ที่ `D:\TrainerBuild\drop_test_log.txt`)

AbuseGuard ของ 1.3.2 ตั้งไว้ที่ 20 request ใน 300 s → บล็อก 10 นาที ตลอดการทดสอบมี request ในคิวแค่ 1 และไม่โดนบล็อกเลย

ช่วง Plague เท่านั้น (นาทีแรกๆ ของ x1 เป็นด่านปกติ):

| | x1 (~19 นาที) | x5 (30 นาที) |
|---|---|---|
| ฆ่า/นาที | ~248 | ~1,027 |
| กล่อง Plague ธรรมดา | 5 = ทุก ~4 นาที | 8 = ทุก ~4 นาที |
| กล่อง Plague บอสด่าน | 2 | 6 |
| กล่องรวม/นาที | ~0.36 | ~0.47 |

- กล่อง Plague ธรรมดามาเป็นจังหวะตามเวลาจริงประมาณทุก 4 นาที ไม่ว่าจะเปิดความเร็วเท่าไร
  ถ้าเป็นการสุ่มทีละตัวจริง ระยะห่างจะไม่สม่ำเสมอแบบนี้ → มีตัวจำกัดตามเวลาจริงที่ยังหาไม่เจอ (ไม่ใช่ AbuseGuard)
- กล่องบอสด่านเพิ่มตาม x5 เพราะผ่านด่านได้เร็วขึ้น

รอบที่ 2 (ล้างตัวนับก่อน แล้วสลับ x1/x5 ช่วงละ 15 นาที × 2 รอบ อยู่ใน Plague ตลอด)
(log ของสองรอบนี้ลบไปแล้ว ผลอยู่ในตารางนี้)

รอบที่ 3 บน 3.0.0 (Max stats ใส่ได้จริงแล้ว 32 locks ต่อฮีโร่ รูปแบบเดียวกับรอบ 2 อยู่ใน Plague ตลอด)

| | x1 (30 นาที) | x5 (30 นาที) |
|---|---|---|
| ฆ่า/นาที | 276 | 1,119 |
| กล่อง Plague ธรรมดา | 7 | 8 |
| กล่อง Plague บอสด่าน | 5 | 5 |
| กล่องรวม/นาที | 0.40 | 0.43 |

- กล่องธรรมดายังออกทุก ~4 นาทีตามเวลาจริง (ช่วง x5: 15:36, 19:38, 23:33, 27:32 / 47:39, 51:34, 55:34, 59:47)
- กล่องบอสด่านออกทุก ~5–6 นาทีเท่ากันทั้ง x1 และ x5 — Max stats ทำให้ x1 ผ่านด่านเร็วพอแล้ว x5 จึงไม่ได้บอสเพิ่มอีก
- สรุปตอนนั้น: เมื่อใส่ Max stats ครบแล้ว x1 กับ x5 ได้กล่องเท่ากัน — **รอบ 4 แก้ข้อสรุปนี้** (ดูด้านล่าง)

รอบที่ 4 บน 3.0.0 พร้อมตัวนับบอส (รูปแบบเดียวกัน อยู่ใน Plague ตลอด)

| | x1 (30 นาที) | x5 (30 นาที) |
|---|---|---|
| ฆ่า/นาที | 278 | 1,121 |
| บอสด่านที่ฆ่า | 16 (0.53/นาที) | 64 (2.13/นาที) |
| กล่องบอสด่าน | 3 = 1 ใบต่อ 5.3 บอส | 8 = 1 ใบต่อ 8.0 บอส |
| กล่องธรรมดา | 7 | 8 |
| กล่องรวม/นาที | 0.33 | 0.53 |

- กล่องธรรมดายังออกทุก ~4 นาทีตามเวลาจริงเหมือนทุกรอบ
- **กล่องบอสด่านขึ้นกับจำนวนบอสที่ฆ่า ไม่ได้ถูกจำกัดตามเวลา** — x5 ฆ่าบอสมากขึ้น 4 เท่า ได้กล่องบอสมากขึ้น ~2.7 เท่า
  และมีช่วงที่ได้ 3 ใบภายใน 1.5 นาที (50:04, 51:01, 51:29) ถ้ามีคูลดาวน์จะไม่เกิดแบบนี้
- รอบ 3 ที่ได้กล่องบอส 5 = 5 จึงน่าจะเป็นความแกว่งของตัวเลขน้อย รวมรอบ 3+4 (60 นาทีต่อความเร็ว):
  x1 ได้กล่องบอส 8 / x5 ได้ 13 และกล่องรวม x1 22 ใบ (0.37/นาที) / x5 29 ใบ (0.48/นาที) → **x5 ได้มากกว่า ~1.3 เท่า มาจากกล่องบอสทั้งหมด**

**ตัวนับบอสด่าน (2026-10-28)** — ใช้แยกว่ากล่องบอสถูกจำกัดตามเวลา หรือตามจำนวนบอสที่ฆ่าได้
- detour บน `StageManager.jek` (0x932FF0, **1.3.2 เท่านั้น**) จุดที่เกมสุ่มกล่องของมอนที่ตาย
  - ลายเซ็น `(this, int, EStageType, int dropKey, float rate, EMonsterType)` เกมข้ามการสุ่มเมื่อ EStageType = 1 หรือ 3 (ด่านบอส Act) หรือ dropKey = 0
  - ถ้า EMonsterType = 1 (BOSS) เกมใช้สูตรกล่องบอสด่าน (`0xB667A0`) นอกนั้นใช้สูตรกล่องธรรมดา (`0xB666B0`)
- นับเฉพาะครั้งที่เกมสุ่มจริง แยกบอส/มอนธรรมดาตามความเร็ว แล้วเรียกฟังก์ชันเดิมด้วยค่าเดิมเสมอ ไม่ได้แก้อะไร
- ติดตั้งจาก `ChestLogTick` (main thread) หลัง trainer ส่งเลข build มาแล้ว prologue `48 89 5C 24 08 48 89 6C 24 10` ต้องตรงก่อนจึงจะ patch
  (ตัวแรกพยายามติดตั้งตั้งแต่เฟรมแรกที่ buildId ยังเป็น 0 เลยยอมแพ้ถาวร — แก้ให้รอ buildId ก่อน และ log บอกสาเหตุถ้าติดตั้งไม่ได้)
- แสดงใน Self-check / Chest log: `stage bosses killed N (x/min), 1 stage boss chest per y bosses`
  ถ้าไม่ใช่ 1.3.2 จะขึ้นว่า counter ไม่ได้ติดตั้ง

**ค่าปนเปื้อน (2026-10-28)** — เกมเรียกว่า pollution อ่านอย่างเดียว ไม่เรียกฟังก์ชันของเกม
- `xo.Plaguelands` มี static field เป็น `PlaguelandsController` และ controller + 0x20 คือ `xo.wh`
  ค่าเก็บเป็น ObscuredLong ที่ `wh + 0x10` คู่กับเวลาที่อัปเดตล่าสุด
- getter ของเกม (`kgs` 0xA01990 → `wh.khz` 0xA35DD0) เรียก `wh.kia(now)` ก่อน ซึ่ง**คำนวณค่าตามเวลาที่ผ่านไปแล้วเขียนกลับ**
  → ไม่เรียก แต่ถอดรหัสค่าที่เก็บไว้เองแบบเดียวกับ getter ของ ObscuredLong (0x7313D0):
  `struct { int salt; long hidden; long key; long fake; }`, value = `(hidden - key) ^ key`
- ค่าที่เก็บไว้ขยับเมื่อเกมรีเฟรชเอง (UI, จบด่าน) จึงใช้ดูภาพรวมรายชั่วโมงได้ แต่ไม่ใช่ค่าแบบ real-time ทุกวินาที
- อ่านทุก 5 วินาที แยกการเปลี่ยนแปลงตามความเร็ว แสดงใน Self-check / Chest log:
  `contamination now N | first read M, h ago: ±X (±Y/hour)` และต่อท้ายแต่ละความเร็วด้วย `contamination ±X (±Y/hour)`
- RVA / offset เป็นของ 1.3.2 เท่านั้น build อื่นขึ้นว่า reader needs game build 1.3.2
- ค่าเพิ่มได้จากการกัดกร่อนสิ่งของ (ผู้เล่นทำเอง) — ช่วงไหนกัดกร่อน ตัวเลขช่วงนั้นจะเป็นบวก ไม่ได้เกิดจากการฆ่ามอน
  ถ้าจะวัดว่าลดเองชั่วโมงละเท่าไร ให้วัดช่วงที่ไม่ได้กัดกร่อน
- วัดได้: ลดเอง **~57 ต่อชั่วโมง** (x5 18 นาที: 344 → 327, ไม่ได้กัดกร่อน; ช่วง x1 รอบก่อน 8 นาทีก็ได้ -57/ชม. เท่ากัน)
  ไม่ขึ้นกับความเร็วเกม — เป็นเวลาจริง

| | x1 (30 นาที) | x5 (30 นาที) |
|---|---|---|
| ฆ่า/นาที | 271 | 1,024 |
| กล่อง Plague ธรรมดา | 7 | 8 |
| กล่อง Plague บอสด่าน | 2 | 9 |
| กล่องรวม/นาที | 0.30 | 0.57 (×1.9) |

ได้ผลเหมือนรอบแรก กล่องธรรมดาออกทุก ~4 นาทีตามเวลาจริงตลอด 60 นาที ไม่ว่าจะ x1 หรือ x5 ส่วนที่ x5 ได้เพิ่มมาจากกล่องบอสด่าน

## เปลี่ยนแปลงใน v2.5.1

### แก้บั๊ก detour เขียนทับเกิน prologue

ตัวติดตั้ง detour เขียน patch คงที่ 8 ไบต์ทับ prologue ที่ส่งเข้ามา ถ้า prologue มีแค่ 6 ไบต์
สองไบต์ที่เกินจะไปทับคำสั่งถัดไป แล้ว trampoline กระโดดกลับเข้ากลางคำสั่งนั้น — **ทำเกม crash**

ตอนนี้เริ่มจากไบต์ที่มีอยู่เดิมแล้วทับเฉพาะส่วน prologue เท่านั้น

ของเดิมที่ใช้กับ god mode / one-hit ไม่ได้รับผลกระทบ เพราะ prologue ของสองตัวนั้นยาว 10 ไบต์พอดี

### ปุ่ม Chest upgrades ถูกลบ

ค่า drop chance ที่เขียนเข้าไป**ทำงานจริง** — วัดจากในเกมได้ว่า

```
ก่อนเขียน        base 0.008  ->  chance 0.04728   (0.008 × (1 + 4910/1000))
หลัง +1,000%     base 0.008  ->  chance 0.088     (0.008 × (1 + 10000/1000))
```

ตรงตามสมการที่ decompile ออกมาทั้งสองครั้ง และค่าอยู่คงที่ไม่ถูกเขียนกลับ

**แต่เพดานอยู่ที่อื่น** ที่ +1,000,000% ค่า chance จะราว 80 เทียบกับ `Random(0, 1.0)` ควรดรอปทุกตัว
แต่วัดจริงได้ 14 ใบจาก 25,187 ตัว ทั้งหมดเป็นหีบ Plaguelands — ตัวที่จำกัดคือ**โควต้าหีบต่อรอบ
ของ Plaguelands** ซึ่งเป็นสามค่าที่ฮุกยังไม่ยอมเขียน เพราะเคยใส่ 10 ลงไปแล้วหีบหยุดดรอปทั้งหมด

ปุ่มจึงถูกลบ ไม่ใช่เพราะเขียนไม่ได้ แต่เพราะผลถูกโควต้ากลืนจนผู้เล่นไม่เห็นความต่าง
`do chestupgrades` และ `do chestread` ยังอยู่ใน debug channel

### เครื่องมือใหม่

- `do droptap` — ดักอ่านสูตรดรอปตอนทำงานจริง บอก base ที่เข้าไปและ chance ที่ออกมา
- `do accptr` — เทียบ instance ของ AccountStatus (ยังไม่เสถียร)
- ย้ายเกมและ Trainer ไป Monitor 1 ให้อัตโนมัติ

## เปลี่ยนแปลงใน v2.5.0

### Max stats ครบทุกค่าฝั่ง Defense และ Gold

สเตตัสอย่าง Life Leech, HP Regen, HP per Hit/Kill, Max Dodge/Block, Gold **ไม่มี field บน `Unit`**
หาเท่าไหร่ก็ไม่เจอ เพราะหาผิดที่มาตลอด

Ghidra ไขให้: สเตตัสทั้ง **82 ค่าของ `StatType` อยู่ใน `Dictionary<StatType, float>`**

```
Hero + 0x3D8  ->  xs     <- field ชื่อ "cache" ไม่ถูก obfuscate
xs   + 0x10   ->  bcp
bcp  + 0x20   ->  Dictionary<StatType, float>
```

`Hero.hbf(StatType)` เป็นแค่ตัว **mirror** — switch ของ StatType 1-10 ที่ copy สิบค่าไปไว้ที่ field
บน `Unit` และแผนที่ของมันตรงกับตารางที่ฮุกใช้อยู่ทุกตัว ที่เหลือเกมอ่านจาก dictionary ตอนใช้งาน
เขียน field ยังไงก็ไม่มีผล

ตอนนี้เขียนผ่าน `set_Item` ของ dictionary เอง รูปแบบเดียวกับที่เขียนค่าต้านทานธาตุอยู่แล้ว

**15 ค่าที่เพิ่ม** — Max Dodge/Block Chance, Elemental Dodge, Max Elemental Dodge/Block,
Max Fire/Cold/Lightning/Chaos Resistance, Max All Elemental Resistance, Life Leech,
HP Regen/sec, HP per Hit, HP per Kill, **Gold Amount**

ตัว **Max** สำคัญที่สุด — Dodge/Block ตันที่ 75% การตั้ง Dodge = 100% จึงเสียเปล่า
ตัวที่ได้ผลจริงคือตัวขยายเพดาน

ยืนยันด้วยการอ่านกลับจาก dictionary ของเกม ไม่ใช่เชื่อตัวนับ ก่อน `HpRegenPerSec 210.2` และ
`AddHpPerHit 39` หลังเป็น `1e+06` ทั้งคู่ ส่วน Gold = 1000 เพราะเป็นตัวคูณ ฮีโร่ปกติอยู่แถว 1.0

`HeroLocks.extra[]` ขยาย 24 เป็น 48 พร้อม `static_assert` เพราะ array ถูก index ตามตำแหน่ง
ในตาราง เพิ่มแถวโดยไม่ขยายคือเขียนทะลุ struct

### Move Speed ออกจาก Max stats

ยังตั้งเองได้จากแท็บ Hero Stats

### Chest drop chance เลือกค่าได้

กล่องตัวเลือกใต้ปุ่ม Chest upgrades: +1,000% / +10,000% / +100,000% / +1,000,000%
ทุกการเขียนพิมพ์ค่าที่เขียนลง log ก่อนเสมอ

**ค่านี้ไม่ค้างถาวร** — รีสตาร์ตเกมแล้วกลับเป็นค่าเดิม (4910 / 8850) ต้องกดใหม่ทุกครั้ง

### Trainer รู้ตัวเมื่อ hook หยุดตอบ

เดิม `IsConnected` เช็คแค่ว่ามี view object อยู่ เกมรีสตาร์ตแล้ว view ค้าง ปุ่มยังกดได้ เขียนลงไป
ไม่ถึงใคร ดูเหมือนโปรแกรมค้าง ตอนนี้มี watchdog เทียบ heartbeat ทุก 4 วินาที บอกใน log
แล้วต่อใหม่ให้

## เปลี่ยนแปลงใน v2.4.2

### กด Connect ปุ่มเดียวพอแล้ว

auto setup เดิมเขียนแค่ 5 ค่า (HP, attack speed, crit chance, crit damage, CDR) ซึ่ง**ทิ้ง Skill Range
ไว้ที่ 0** และ Skill Range 20 คือตัวที่ทำให้ฮีโร่เอื้อมถึงมอนเอง ถ้าไม่มี มอนจะค้างแล้วตัวจัดการมอนค้าง
ของฮุกต้องอุ้มไปหาฮีโร่เป็นหมื่นครั้งต่อชั่วโมง — ต้องกด Max stats เองทุกครั้ง และถ้าลืมก็ไม่มีอะไรบอก

เปลี่ยนเป็นเรียก Max stats ตรงๆ ซึ่งครอบคลุม 5 ค่านั้นอยู่แล้ว Connect แล้วจะได้ **24 locks ต่อฮีโร่**

วัดจริงทั้งคืนด้วย Max stats: **90% ของมอน 393,171 ตัวถูกฆ่าโดยฮีโร่เอง ไม่ค้างเลยตลอด 6 ชั่วโมง**

ถ้าแรงเกินหรือจอรก กด **Clear Hero Locks** แล้วตั้งเองทีละค่าได้

## เปลี่ยนแปลงใน v2.4.1

**v2.4.0 มีบั๊กร้ายแรงสามตัว ทุกตัวเกิดจากของที่เพิ่มเข้าไปใน v2.4.0 เอง** ถ้าใช้ v2.4.0 อยู่ ให้อัปทันที

### 1. God mode ทำให้ฮีโร่ตีมอนไม่เข้า

อาการ: เปิด god mode แล้ว **ฮีโร่ทำดาเมจใส่มอนไม่ได้เลย** มอนทั้งหมดถูกฆ่าโดยตัวจัดการมอนค้างของฮุกแทน

สาเหตุ: `pl` (health ของมอน) สืบทอดจาก `pp` (health ของฮีโร่) และ `pl.hby` เรียก `base.hby` ต่อ
detour ที่ v2.4.0 วางไว้บน `pp.hby` จึงกลืนดาเมจของมอนไปด้วย

วัดได้ชัด: god mode เปิด → ฆ่าโดยฮีโร่ **0** ตัวจากมอนหลายพัน; ปิด 90 วินาที → **73** ตัวทันที

แก้โดยเช็คเจ้าของ health controller ก่อนกลืนดาเมจ (Unit ที่ `+0x30`, `b_isHero` ที่ `+0x100`)
อะไรที่ไม่ใช่ฮีโร่ก็รับดาเมจตามปกติ

**ตัวเลข "บล็อกไป 33,098 ครั้ง" ใน release notes ของ v2.4.0 อ่านผิด** — ส่วนใหญ่คือการบล็อก
ดาเมจที่ฮีโร่ตีมอน ไม่ใช่มอนตีฮีโร่

### 2. เลขคำสั่งทับกัน ทำให้ Max stats และสเตตัสฮีโร่พังเงียบ

คำสั่ง debug ที่เพิ่มใน v2.4.0 ใช้เลข 20-27 ซึ่งทับของเดิม: **24 = Max stats**, 22 = Move Speed,
23 = Cast Speed, 25-28 = AoE / Skill Range / Projectile Count / Multistrike

dispatcher ตรวจเลขใหม่ก่อน ของเดิมจึงไม่เคยทำงาน — กด Max stats แล้วได้ item search แทน และ
**Skill Range 20 ไม่เคยถูกใส่** ทั้งที่มันคือทางแก้อาการ wave ค้าง

ย้ายคำสั่ง debug ไป 60-67 แล้ว ตอนนี้ Max stats ใส่ครบ 24 locks

### 3. One-hit kill ซ้ำซ้อนกับของเดิม

v2.4.0 เพิ่ม detour ที่ทำให้หมัดของฮีโร่ถึงตาย ทั้งที่ `ApplyOneHitKill()` เดิมยังกดมอนเหลือ 1 HP
อยู่แล้ว กลายเป็นสองกลไกฆ่ามอนตัวเดียวกัน เอา detour ออก กลับไปใช้วิธีเดิม

### สิ่งที่ยังไม่แก้

`[System.Stage] StageCount Error` ยังเกิดราว 10 ครั้งต่อ 10 นาทีเมื่อเปิด one-hit kill และเกมเคย
**ค้าง** หนึ่งครั้งหลังสะสมถึง 86 ครั้ง อาการนี้**มีมาก่อน v2.4.0** (บันทึกไว้ตั้งแต่ v2.0.2) และวัดแล้วว่า
ไม่ได้เกิดจากสามข้อข้างบน — ปิด one-hit kill แล้วเป็นศูนย์ เปิดแล้วกลับมา ยังหาสาเหตุที่แท้จริงไม่เจอ

ถ้าเจอเกมค้าง ให้ปิด one-hit kill ไว้ก่อน

## เปลี่ยนแปลงใน v2.4.0

### ชื่อโปรแกรมเปลี่ยนเป็น KEWI_TBH

ไฟล์รันเปลี่ยนจาก `TBH Trainer.exe` เป็น `KEWI_TBH.exe` ชื่อหน้าต่าง ไอคอน tray และกล่องข้อความ
ทั้งหมดใช้ชื่อใหม่

**เฉพาะรอบนี้ต้องโหลดเองครั้งเดียว** — updater ของ v2.3.0 เช็คว่าใน zip ต้องมีไฟล์ชื่อ
`TBH Trainer.exe` เป๊ะๆ พอชื่อเปลี่ยนมันจะฟ้องว่า zip ไม่ถูกต้อง exe เป็น self-contained
ขนาด 118 MB จะใส่ทั้งสองชื่อในzipเดียวไม่ได้ (236 MB) updater ตัวใหม่เลิกผูกกับชื่อไฟล์แล้ว
หา `*.exe` ใน zip เอง และรีสตาร์ตตามชื่อที่อยู่ใน zip ไม่ใช่ชื่อตัวเอง — การเปลี่ยนชื่อ
ครั้งต่อไปจะไม่พังอีก

ถ้าแตก zip ทับโฟลเดอร์เดิม `TBH Trainer.exe` อันเก่าจะยังค้างอยู่ ลบทิ้งได้เลย

### รองรับเกม 1.3.1

เกมอัปเดตวันที่ 2026-10-23 (Steam build 26151704) จำนวนคลาสเท่าเดิมและ **ไม่มี field layout
ไหนขยับ** แต่ RVA ขยับหมดและ obfuscator สุ่มชื่อใหม่อีกรอบ

จุดที่ต่างจากทุก build ก่อนหน้า: **RVA − file offset เป็น 0x1200 ไม่ใช่ 0xE00** เลยอ่านจาก
PE section table แทนการ hardcode

วิธีหา RVA ใหม่: จับคู่ตาม **รูปร่างเมธอด** (modifier + return type + พารามิเตอร์) ในคลาสเดิม
เทียบกับ 1.3.0 แล้วยืนยันด้วย prologue bytes และนอกจากนั้น 1.3.1 ยังเปลี่ยนชื่อแบบ
**เลื่อนตัวอักษรท้าย +4** (`bblq` → `bblu`, `lae` → `lai`, `iuh` → `iul`) ซึ่งตรงกัน 10,064 เมธอด
เลยใช้ยืนยันซ้ำได้อีกชั้น

| | RVA | หลักฐาน |
|---|---|---|
| ACTk ทั้ง 6 ตัว | `0x73C670`–`0x742060` | prologue ตรงทั้ง 6 |
| AccStatusGet | `0xB32F00` | 128 calls, ชื่อ `mnm` → `mnq` |
| AccStatusSet | `0xB32F90` | 8 calls, `mnn` → `mnr` |
| BoxCount | `0x9A1980` | 63 calls |
| SlotUid | `0x906CC0` | 30 calls, `iuh` → `iul` |
| SlotMove | `0x901080` | 2 calls, `itb` → `itf` |
| ItemAdd | `0x9B2890` | 20 calls, `jzd` → `jzh` |
| StashCache | `0xA5C6D0` | 36 calls, `lae` → `lai` |
| MonsterDie | `0xE1BE60` | override เดียวที่มีรูปร่างนี้ |
| MonsterDamage | `0xE277C0` | override เดียวที่มีรูปร่างนี้ |
| MatStashDlc | `0x9CE130` | 19 calls (ของใหม่ ดูหัวข้อถัดไป) |

`xo.vq` ถูกเปลี่ยนชื่อยกคลาส (เหลือชื่อเดิม 50 จาก 160) การเลื่อนตัวอักษรใช้ไม่ได้ BoxCount
เลยตัดสินด้วย call count: ตัวที่ได้ 63 calls มี body ใหญ่ ส่วนตัวที่ได้ 44 calls ยาวถึง `ret`
แค่ 69 ไบต์และเรียกต่อแค่ที่เดียว — รูปร่าง forwarder แบบเดียวกับ decoy ที่เจอใน 1.3.0

Max HP ยังอยู่ที่ `+0x50` (คลาส `pp` ไม่ขยับ) และ `Unit` ทั้ง 94 fields เหมือน 1.3.0 ทุกไบต์
รวมถึง dictionary ความต้านทานที่ `0x260` — ฟีเจอร์ฮีโร่เลยยกมาได้ทั้งชุดไม่ต้องแก้

### Material Stash (DLC) และกฎ Bag → stash ใหม่

เกมมีแทปคลังใหม่สำหรับวัตถุดิบที่ stack ได้ (แร่ ของสกัด) ซึ่งเป็น **DLC แบบจ่ายเงิน** —
`ESlotType.MATERIALSTASH = 6` และถ้าไม่มี DLC เกมจะตอบ `EAddMaterialStashResult.NoDlc`
ทุกครั้งที่ย้ายของเข้าไป

Trainer เช็ค DLC ด้วย `xo.wb.kbv()` ครั้งเดียวแล้วจำไว้ ถ้ามี DLC วัตถุดิบจะเข้าแทป Material
Stash ถ้าไม่มี (หรือแทปยังไม่โหลด / เต็ม) จะตกไปเข้าคลังปกติเหมือนเดิม การย้ายใช้ `MoveSlot`
ตัวเดิมเพราะ `MoveRequest` มี `TargetType` อยู่แล้ว — ไม่ต้องหา RVA ของ API เพิ่มของคลังวัตถุดิบ
ซึ่งมี clone ที่ยังแยกไม่ออกสองตัว

**กฎการเก็บเปลี่ยนใหม่หมด** กฎเดิมคือหน้า 1 ของคลังเก็บได้แต่ soul stone อย่างอื่นต้องไปหน้า 2
ขึ้นไป กฎนั้นถูกยกเลิก ตอนนี้:

- วัตถุดิบที่ stack ได้ → แทป Material Stash (ถ้ามี DLC) ทับกองที่ key ตรงกันก่อน
- อุปกรณ์ → เก็บเฉพาะ **เลเวล 90 ขึ้นไป** ต่ำกว่านั้น **ทิ้งไว้ในกระเป๋า**
- อย่างอื่น → ช่องว่างช่องแรกของคลังปกติ ไม่เรียงอะไรแล้ว

ที่อุปกรณ์ต่ำกว่า 90 ต้องค้างอยู่ในกระเป๋าเพราะ **เกมไม่มี API ขายหรือทิ้งของ** — `ESlotAction`
มีแค่ย้าย / ใส่ / ล็อก ไม่มี sell หรือ discard ฉะนั้นถ้ากระเป๋ายังไม่ว่างหลังกด Empty bag
Trainer จะบอกจำนวนที่ค้างไว้ว่า `bag emptied; N gear below level 90 left behind` ต้องไปขายในเกมเอง

**SharedState เป็น 128 ไบต์** (เพิ่ม `rvaMatStashDlc` ที่ `0x7C`) ต้องอัปเดตทั้ง exe และ
`TBHHook.dll` อัปเดตข้างเดียวจะใช้ไม่ได้

### Debug channel (เครื่องนี้เท่านั้น)

Trainer เปิดช่องทางสั่งงานผ่านไฟล์ใน temp ของ user เอง เพื่อให้ตรวจ log และกดปุ่มได้โดยไม่ต้องมีคนนั่งหน้าจอ
**สตาร์ทเฉพาะเครื่องที่ hash ของ MachineGuid ตรงกับที่ฝังไว้** เครื่องอื่นเงียบสนิทไม่เปิดอะไรเลย

ใช้ไฟล์แทน named pipe เพราะ trainer รันแบบ admin — pipe ของ process ที่ยกสิทธิ์จะคุยกับ shell ธรรมดาไม่ได้
ส่วนไฟล์ใน temp ของ user เดียวกันอ่านเขียนได้ทั้งสองฝั่ง

คำสั่ง: `ping` `status` `log [n]` `help` และ `do <action>` โดย action มี
`attach bypass bagstash chestlog chestupgrades scanheroes maxstats clearmax selfcheck herolayout
invscan stashlist finditem spawn speedwatch`

### ค้นไอเทมด้วยชื่อไทย

ต่อเข้าฐานข้อมูลไอเทมของเกมได้แล้ว **7,031 ชิ้น** หา singleton เจอจาก field `itemInfoData` ซึ่งเกม
**ไม่ obfuscate** (ต่างจากชื่อคลาสที่สุ่มใหม่ทุก build) — build หน้าก็ยังหาเจอโดยไม่ต้องไล่ใหม่

ตัวฐานข้อมูลเก็บแค่คีย์ `ItemName_<itemKey>` ชื่อจริงอยู่ใน Unity Localization ซึ่งเป็น bundle บีบอัด
การไปเรียก async API ของ Unity จาก hook ไม่คุ้มกับตารางที่ไม่เคยเปลี่ยน เลยแกะออกมาครั้งเดียวด้วย UnityPy
เก็บเป็น `item_names.tsv` ฝังในโปรแกรม — **1,355 ชื่อไทย** ค้นแบบ offline ทันที

### Spawn item: เกมปฏิเสธ

`xo.vu.jzh` (0x9B2890) คือ API เพิ่มของตัวจริง — เป็นตัวเดียวในสี่ตัวที่รูปร่างเหมือนกันที่เกมเรียกจริง
(20 call sites อีกสามตัวศูนย์) เรียกแล้วมัน**อ่านไอเทมถูกต้อง** (คืน `quantityBefore` ตรงกับที่ถืออยู่จริง)
แต่คืน `AddResult=-1 added=0` ทุกครั้ง

ลองครบแล้ว: `EItemGetSourceType` ทั้ง 8 ค่า, bool ทั้งสองค่า, ลำดับอาร์กิวเมนต์ 5 แบบ — ไม่มีอันไหนเพิ่มของได้
ของในเกมนี้เป็น server-authoritative (`ServerItemEntry`, `IsDeletedInServer`, `InventoryAddItem : InventoryFunction`)
เลยเดาว่าตัวนี้ปฏิเสธของที่ไม่ได้มาจาก response ของ backend **ยังเพิ่มของไม่ได้บน 1.3.1**

### Material Stash: เติมไม่ได้โดยไม่ทำของซ้ำ

> **ข้อสรุปในหัวข้อนี้ผิด แก้แล้วใน v3.0.0** เก็บไว้เพื่อให้เห็นว่าพลาดตรงไหน
> probe ทั้งหมดข้างล่างส่ง `TargetIndex` เป็น 0 / −1 / ท้ายลิสต์ ซึ่ง**ไม่ใช่ค่าที่ถูก** ค่าที่ถูกคือ
> **item key** ทุกการทดลองจึงใช้สมมติฐานผิดอันเดียวกันหมด และได้ผลตรงกันเองโดยที่ไม่มีอันไหนถูก
> ดูหัวข้อ "เปลี่ยนแปลงใน v3.0.0 → Material Stash เติมได้จริง"

วัดจนจบแล้ว ปิดเป็นค่าเริ่มต้น:

| วิธี | ผล |
|---|---|
| `MoveSlot` → MATERIALSTASH | เกมรับคำสั่งแต่ไม่ทำอะไร ลอง DRAG/DIRECT × index 0/−1/ท้ายลิสต์ ไม่ไปสักแบบ |
| `xo.wb.kbx` (14 calls) | decoy — คืน Success แต่ `kcb()` ไม่ขยับ |
| `xo.wb.kby` (7 calls) | **ตัวจริง** `kcb()` 81 → 82 **แต่ไม่ลบของต้นทาง = ของซ้ำ** |

เกมไม่มี API ทิ้งของ (`ESlotAction` มีแค่ย้าย/ใส่/ล็อก) เลยไม่มีทางเก็บเศษที่เหลือ **ฟีเจอร์นี้จึงทำไม่ได้
อย่างซื่อสัตย์บน 1.3.1** วัตถุดิบตกไปเข้าคลังปกติแทน ซึ่งทำงานได้ปกติ

โค้ด probe ยังอยู่แต่ต้องสั่งเอง (`do matprobe`) เผื่อ build หน้าเกมแก้ให้ `kby` กินของต้นทาง — การลองหนึ่งครั้ง
มีราคาคือของซ้ำหนึ่งชิ้น เลยไม่ยอมให้มันติดเองโดยอัตโนมัติ

### แก้แล้ว: ฮีโร่ตายตอนเร่งความเร็ว

ปัญหานี้ค้างมาตั้งแต่ 1.3.0 และปิดได้แล้วด้วย `do speedwatch` ที่ Plaguelands 23-20

**สาเหตุ** — ตอนเปลี่ยนด่าน เกม**รีเซ็ตฮีโร่ทั้งสามตัวกลับเป็น HP พื้นฐานพร้อมกัน** ข้างใน update ของตัวเอง
แล้วเดินการจำลองต่อในเฟรมเดียวกัน ตัววัดจับได้ตรงๆ:

```
t+45.2s frame 2175: max HP is NOT ours - hero ...540 hp=4392 max=4392
t+45.2s frame 2175: max HP is NOT ours - hero ...000 hp=1260 max=1260
t+45.2s frame 2175: max HP is NOT ours - hero ...A80 hp=1270 max=1270
```

ทั้งสามตัว เฟรมเดียวกัน `hp == max` และ pointer เดิม — คือการรีเซ็ต ไม่ใช่เกิดใหม่

ช่องโหว่กว้างหนึ่งเฟรมเท่ากันทุกความเร็ว แต่ที่ 20x หนึ่งเฟรมกินเวลาจริง 313–2,094 ms ซึ่งเท่ากับ
**เวลาในเกม 6–40 วินาที** ที่ 5x เฟรมเดียวกันคิดเป็นเศษเสี้ยวเท่านั้น การไล่เขียน 2e9 ทุกเฟรมจึงช่วยไม่ได้
เพราะดาเมจลงไปแล้ว*ระหว่าง*สองเฟรม

**วิธีแก้ — เลิกไล่เขียน ไปดักดาเมจแทน**

| | ทำอะไร |
|---|---|
| God mode | detour `pp.hby(float, Unit)` แล้ว**ไม่เรียกของเดิม** ฮีโร่ไม่รับดาเมจเลย |
| One-hit kill | detour `pl.hby` เปลี่ยนดาเมจเป็น 1e9 **เฉพาะตอนผู้โจมตีเป็นฮีโร่** แล้วเรียกของเดิมต่อ |

มอนใช้ `pl` ฮีโร่ใช้ `pp` คนละ address กัน สองตัวนี้เลยไม่ชนกัน

**One-hit kill ต้องเรียกของเดิมต่อเสมอ** เพราะของดรอปเฉพาะตอนฮีโร่ฆ่าเอง การขยายดาเมจทำให้ยังวิ่งผ่าน
ทางฆ่าของเกม — วัดจริงได้ 1 หีบจาก 618 ครั้ง ตรงกับอัตรา ~0.06%/ตัวที่เคยวัดไว้ **ห้ามกลับไปฆ่ามอนตรงๆ**

ทั้งคู่ตรวจ prologue ก่อนแพตช์ และสลับแค่ 8 ไบต์แรกแบบ aligned ครั้งเดียวด้วย `InterlockedExchange64`
เธรดหลักจึงไม่มีทางวิ่งเข้า jump ที่เขียนค้างครึ่งตัว

**ผลหลังแก้: 90 วินาทีที่ 20x — 4,348 เฟรม บล็อกดาเมจ 33,098 ครั้ง ตาย 0** เพดาน 5x ไม่ใช่สิ่งที่กันฮีโร่ตาย
อีกต่อไปแล้ว แม้จะยังเป็นค่าเริ่มต้นอยู่

### API ตรวจปัญหาตอนเร่งความเร็ว

`do speedwatch <วินาที> [ความเร็ว]` เก็บตัวอย่างทุกเฟรมแล้วสรุปว่า: เฟรมเรต, เฟรมที่แย่ที่สุด, จำนวนฮีโร่,
HP ต่ำสุด, จำนวนที่ตาย, เฟรมที่มีฮีโร่ HP 0 และ **เฟรมที่ max HP ไม่ใช่ 2e9** (คือเฟรมที่ god mode ไม่ลง)

ถ้าให้ความเร็วมาด้วย มันจะเร่งเองในช่วงที่วัด **ทะลุเพดาน 5x ได้** แล้วคืนค่าเดิมเมื่อจบ เพราะเครื่องมือที่ไปถึง
20x ไม่ได้ ก็ตอบคำถามเรื่อง 20x ไม่ได้

ผลรอบแรกที่ด่าน 3-10: **20x นาน 25 วินาที 1,318 เฟรม ไม่มีใครตาย god mode ลงครบทุกเฟรม** แปลว่าอาการ
ที่เจอตอน 1.3.0 ไม่ได้เกิดจากความเร็วอย่างเดียว ต้องรันตัวนี้ตอนอยู่ Plaguelands 23-20 ถึงจะจับตัวการได้

## เปลี่ยนแปลงใน v2.3.0

### ฟีเจอร์ที่เหลือบน 1.3.0 ใช้ได้ครบแล้ว

ไล่หา RVA ของ API เกมที่เหลืออีก 10 ตัว โดยสร้าง index ของ call site ทั้งไบนารี
(197,792 ปลายทาง จาก 2.5 ล้าน `E8` call) แล้วเลือกตัวที่เกมเรียกจริงออกจาก decoy ที่หน้าตาเหมือนกัน

| | RVA | หลักฐาน |
|---|---|---|
| AccStatusGet | `0xB1E500` | 129 calls |
| AccStatusSet | `0xB1E590` | 5 calls (clone ได้ 0) |
| BoxCount | `0x9B4610` | 71 calls |
| SlotUid | `0x916C30` | 28 calls |
| SlotMove | `0x910FF0` | 2 calls |
| ItemAdd | `0x9C0870` | 23 calls |
| StashCache | `0xA6E130` | 35 calls |
| MonsterDie | `0xE02BC0` | มีตัวเดียวในคลาส |
| MonsterDamage | `0xE0E340` | มีตัวเดียวในคลาส |

**namespace เปลี่ยนจาก `wh` เป็น `xo`** ด้วย

BoxCount มีผู้สมัครสองตัว ตัวที่ถูกตัดทิ้งเป็นแค่ตัวส่งต่อไปเมธอดที่ return 5 ตาม box type —
นั่นคือเพดาน ไม่ใช่จำนวนที่ถืออยู่

ยืนยันในเกมจริงแล้ว: Chest log นับถูก, Chest upgrades อ่านได้ (`4910` / `8850`),
auto เปิดกล่องทำงาน, bag → stash ย้ายของได้, ตัวจัดการมอนค้างทำงานทั้งสองทาง

### ลบ Spawn item ออก

ของที่ spawn มาถูกเกมปักธงว่าขายไม่ได้ ฟีเจอร์นี้จึงสร้างของที่ดูเหมือนจริงแต่ไร้ค่า
ลบออกทั้งหมด ~440 บรรทัด (hook, trainer, bridge) รวม Export catalog กับ Scan items
ที่มีไว้ป้อน spawn อย่างเดียว

กลุ่ม 4 เปลี่ยนชื่อเป็น **Boxes & Stash** เหลือ auto เปิดกล่อง / bag → stash /
Empty bag now / Chest upgrades / Chest log

ช่อง `0x24..0x37` ใน `SharedState` เก็บไว้เป็น `reserved` ไม่ย้าย offset อื่น

### เพดานสปีดเหลือ 5x

ที่ 20x บน 1.3.0 ด่านยังค้างและฮีโร่ตายทั้งที่เปิด god mode ที่ 5x ไม่มีทั้งสองอาการ
เพดานถูกบังคับทั้งใน trainer และใน hook

**หมายเหตุ:** อาการฮีโร่ตายที่สปีดสูง**ยังไม่รู้สาเหตุ** การลดเพดานเป็นการเลี่ยง ไม่ใช่แก้

## เปลี่ยนแปลงใน v2.2.0

### รองรับเกม 1.3.0

เกมอัปเดตเป็น 1.3.0 (Steam build 26124855, 22/10/2026) แล้ว trainer ใช้ไม่ได้เลย — **ตัวสแกน
ACTk อัตโนมัติที่ควรพาข้ามการอัปเดตได้ ก็หาไม่เจอด้วย**

สาเหตุ: ตัวสแกนยืนยัน detector ทั้ง 6 ตัวด้วยระยะห่างคงที่จากตัวแรก รอบนี้สามตัวแรกยังห่างเท่าเดิม
(0x190 / 0x270) แต่ `InjectionDetector` ขยับจาก −0xAE0 เป็น **−0xA00** และ `SpeedHackDetector`
กระโดดจาก +0x4F10 เป็น **+0x103C0** พอตัวใดตัวหนึ่งไม่ตรงก็ตีว่าทั้งชุดไม่ใช่

RVA ชุดใหม่หาด้วยการจับคู่**รูปร่าง signature** ของเมธอดกับคลาสเดียวกันใน 1.2.8 (ชื่อถูก obfuscate
ทั้งคู่ ใช้ชื่อเทียบไม่ได้) แล้วยืนยันด้วย byte prologue ที่ตำแหน่งใหม่ — ตรงครบทั้ง 6 จุด

### Max HP ย้ายที่ — God mode เคยเขียนผิดช่อง

health controller ของ 1.3.0 **แทรก float เพิ่มมา 1 ตัว** (1.2.8 มี 6 ตัวที่ 0x38–0x4C แล้วต่อด้วย
object ที่ 0x50 ส่วน 1.3.0 มี 7 ตัวที่ 0x38–0x50) ทุกอย่างหลังจุดที่แทรกเลื่อนไป 4 byte

Max HP จึงย้ายจาก `+0x4C` ไป `+0x50` ยืนยันจากเกมจริง: ฮีโร่ HP เต็ม 1270 อ่าน `+4C=0` และ
`+50=1270` **ถ้าไม่แก้ God mode จะเขียน 2,000,000,000 ลง field ที่ไม่รู้ว่าคืออะไร** และไม่ได้
ตั้ง Max HP จริง

ตอนนี้ offset มาจาก build profile แทนที่จะ hard-code ไว้ใน hook (1.2.8 = `0x4C`, 1.3.0 = `0x50`)
และ Hero diagnostics พิมพ์ `+50` กับ `+54` พร้อมบอกว่าอ่าน Max HP จาก offset ไหน — เกมอัปเดต
ครั้งหน้าจะอ่านจาก log ได้เลยไม่ต้องเดา

`SharedState` เป็น **124 byte** — ต้องใช้ exe กับ hook เวอร์ชันเดียวกัน

### ใช้ได้ / ยังใช้ไม่ได้ บน 1.3.0

| ใช้ได้ | ยังใช้ไม่ได้ |
|---|---|
| ACTk bypass (6/6 verified) | Spawn item / Export catalog |
| Speedhack | Stash, Bag → Stash |
| God mode, One-hit kill | Auto เปิดกล่อง, Chest log, Chest upgrades |
| Hero locks, Max stats ครบ 22 ค่า | ตัวจัดการมอนค้าง |

ที่ยังใช้ไม่ได้เพราะ RVA ของ API เกม (ItemAdd, BoxCount, AccountStatus, Monster ฯลฯ) ชื่อถูก
obfuscate เปลี่ยนหมด ต้องไล่หาใหม่ทีละตัว — ฟีเจอร์เหล่านี้ปิดตัวเองและขึ้นข้อความบอกแทนที่จะ
ทำงานผิดเงียบๆ

บน 1.2.4–1.2.8 ทุกอย่างยังครบเหมือนเดิม

## เปลี่ยนแปลงใน v2.1.1

- **ไม่โผล่ใน Alt+Tab อีกต่อไป** — หน้าต่างถูกตั้งเป็น tool window (`WS_EX_TOOLWINDOW` ผ่าน
  `CreateParams`) ซึ่ง Windows ไม่เอาเข้ารายการสลับหน้าต่าง
- **ผลที่ตามมา: ไม่มีปุ่มบน taskbar และไม่มีปุ่ม minimize** — Windows ผูกสองอย่างนี้ไว้กับ Alt+Tab
  หน้าต่างที่ไม่อยู่ใน Alt+Tab ก็ไม่มีปุ่ม taskbar และ tool window ก็ไม่มีปุ่มย่อให้
- **ชดเชยด้วย:** ปุ่ม **Hide to tray** ที่มุมขวาบนของ banner, เมนู **Hide to tray** ตอนคลิกขวา
  ไอคอนใน tray, และ**ไอคอน tray อยู่ตลอดเวลา**แล้ว (เดิมโผล่เฉพาะตอนย่อ) เพราะถ้าหน้าต่างไป
  อยู่หลังโปรแกรมอื่นจะไม่มีทางอื่นเรียกกลับมาเลย
- วิธีแรกที่ลองคือผูก owner ให้หน้าต่าง (ซึ่งเก็บแถบ title แบบปกติไว้ได้) แต่ใช้ไม่ได้จริง:
  หน้าต่างเปิดมาแบบย่อ และ **style หลุดทุกครั้งที่ WinForms สร้าง handle ใหม่** ตอนเรียกกลับจาก
  tray ก็เลยโผล่ใน Alt+Tab อีก — `CreateParams` ถูกเรียกใหม่ทุกครั้งที่สร้างหน้าต่าง จึงไม่หลุด

## เปลี่ยนแปลงใน v2.1.0

### Max stats ครอบ 22 ค่า

เพิ่ม Damage Reduction, Damage Absorption, Dodge Chance, Block Chance, Elemental Block,
Damage Addition และ **ต้านทานธาตุทั้ง 4** (ไฟ / น้ำแข็ง / สายฟ้า / เคออส)

ต้านทานธาตุไม่ใช่ field เหมือนสเตตัสอื่น เกมเก็บไว้ใน `Dictionary<EDamageAttribute, float>`
ที่ `+0x260` (Fire 1, Cold 2, Lightning 3, Chaos 4) จึงต้องเรียก `set_Item` ของ Dictionary เอง
ไม่ใช่เขียนหน่วยความจำทับ — ป้ายทับดิบๆ จะพัง bucket ข้างใน

**ไม่แตะ exp** และ **ไม่แตะ `BaseAttackCountReduction`** (เป็นตัวนับที่ระบบโจมตีนับถอยหลัง
ดันขึ้นแล้วการโจมตีพังแทนที่จะดีขึ้น)

หมายเหตุ: ค่าที่ Trainer เขียนจะไม่ปรากฏในหน้า "สถิติโดยละเอียด" ของเกม เพราะหน้านั้นคำนวณจาก
ของสวมใส่ + เลเวล คนละแหล่งกับค่าจริงในสนาม — เกราะกับ HP ที่ล็อกไว้ก็ไม่ขึ้นในหน้านั้นเหมือนกัน
แต่ทำงานจริง

### สิ่งที่ค้นพบ: มีแต่ฮีโร่ฆ่าเท่านั้นที่ของดร็อบ

ทดสอบวัดผลจริง 4 รอบ รอบละ 10 นาทีที่ด่าน 23-20 (Chest log + ตัวนับการตายแยกตามวิธี):

| วิธีที่ hook ใช้จัดการมอนค้าง | ฮีโร่ได้ฆ่า | กล่องจากมอนธรรมดา |
|---|---|---|
| `Monster.gwm()` เรียกตรง | 8.5% | 2 |
| ยิง damage ผ่าน `pl.gxf()` | 12.4% | 5 |
| ยกมอนไปวางข้างฮีโร่ | 14.0% | 2 |
| **ไม่แตะเลย ปล่อยฮีโร่ฆ่า** | **100%** | — |

ทุกรอบจำนวนกล่องเท่ากับที่ทำนายได้จาก **จำนวน hero kill เพียงอย่างเดียว** (~0.06% ต่อตัว)
ส่วนมอนที่ hook ฆ่าเองให้ของ **0 ใบ** ไม่ว่าจะเรียกผ่านเส้นทางไหน

**สรุป: การฆ่าที่ hook เป็นคนสั่ง ไม่ทอยของ** ต่อให้เรียกเมธอดเดียวกับที่ฮีโร่เรียกก็ตาม

### ตัวจัดการมอนค้างกลายเป็นตาข่ายนิรภัยอีกครั้ง

v2.0.4 ตั้งเวลารอไว้ 100 ms ซึ่งทำให้ hook ฆ่ามอน **เกือบทุกตัว** (วัดได้ 58,443 ตัวในเซสชันเดียว)
เท่ากับแย่งของดร็อบจากฮีโร่ไปเกือบหมดโดยไม่มีใครรู้

ตอนนี้รอ **1 วินาที** แล้วค่อยเริ่ม และลำดับการจัดการเปลี่ยนเป็น:

```
1.0 วิ   → ยกมอนไปวางที่ฮีโร่ (ฮีโร่ฆ่าเอง = ได้ของ)
+0.25 วิ → ยกอีก สูงสุด 3 ครั้ง
+0.25 วิ → ยิง damage
+0.25 วิ → ฆ่าปิดท้าย (ไม่ได้ของ แต่ไม่ค้าง)
```

และ **Skill Range ใน Max stats ขึ้นเป็น 20** ซึ่งเป็นตัวที่แก้อาการค้างได้จริง — ที่สปีดต่ำกว่า ~5x
แทบไม่มีมอนค้างให้ hook ต้องแตะเลย ของจึงดร็อบครบ

ตัวนับใน Self-check บอกตรงๆ ว่าใครฆ่า: `monsters killed: N by a hero, M by our damage, K by the death call`
นับตอนมอนหายไปจาก unit list จริง ไม่ใช่ตอน "เรียกแล้วไม่ error"

### กินแรมน้อยลง 93%

Trainer ที่เปิดทิ้งไว้เคยกิน working set ~109 MB ตอนนี้ **~8 MB** — คืนหน่วยความจำให้ Windows
เมื่อย่อลง tray และอัตโนมัติอีกครั้งหลังเปิดโปรแกรม 60 วินาที (CPU ตอน idle เป็น 0% อยู่แล้ว
ทั้งก่อนและหลัง ไม่มีอะไรให้ลด)

- log ไม่โตไม่สิ้นสุดอีกต่อไป ตัดครึ่งเก่าทิ้งเมื่อเกิน 24,000 ตัวอักษร
- ปิด concurrent GC และ EventSource ที่ไม่ได้ใช้

### build.bat เลิกโกหก

`TBH_Trainer\build.bat` เคยขึ้น `BUILD OK` ทั้งที่ copy ไป `TrainerBuild` ล้มเหลว (เพราะ trainer
หรือเกมล็อกไฟล์อยู่) ทำให้เอาไฟล์เก่าไปทดสอบโดยไม่รู้ตัว ตอนนี้เช็ค errorlevel ทุกจุด

และพบว่า .NET SDK **เลิก copy `TBHHook.dll` ลง `publish` แล้ว** ซึ่งถ้า package จากโฟลเดอร์นั้น
zip จะไม่มี hook เลย — ตอนนี้ build.bat ดึง hook จาก `TBHHook\TBHHook.dll` ตรงๆ ทั้งสองปลายทาง

### บั๊กที่จับได้ก่อนปล่อย

v2.0.5 (ไม่เคยขึ้น release) เปิด `InvariantGlobalization` เพื่อประหยัดแรม ผลคือ **สลับคีย์บอร์ด
เป็นภาษาไทยแล้ว Trainer ตายทันที** — WinForms สร้าง `CultureInfo(1054)` ตอนได้รับ
`WM_INPUTLANGCHANGE` ซึ่งทำไม่ได้ใน invariant mode ถอดออกแล้ว พร้อม comment กำกับว่าห้ามใส่กลับ

อีกตัว: `TrimMemory()` เคยเรียก `GC.WaitForPendingFinalizers()` บน UI thread ทำให้ Windows
ปิดโปรแกรมเพราะ AppHang ย้ายไป thread pool แล้ว

### อื่นๆ

- `SharedState` เป็น **120 byte** (เพิ่ม `rvaMonsterDamage`) — **ต้องอัปเดตทั้ง exe และ hook**
- Hero diagnostics พิมพ์ค่าต้านทานธาตุทั้ง 4 ที่อ่านจาก Dictionary ออกมาด้วย

## เปลี่ยนแปลงใน v2.0.4

- **มอนค้างตายเร็วขึ้นมาก** — หน่วงรวมจาก ~0.5–0.75 วิ เหลือ **~0.1 วิ** ตอนเร่งสปีด
  เกิดจากสามอย่างรวมกัน: เวลารอ 500 ms → 100 ms, รอบสแกนจากทุก 250 ms → **ทุกเฟรม**
  และจากจัดการได้ 1 ตัวต่อรอบ → **8 ตัว** เผื่อกรณีค้างหลายตัวพร้อมกัน
- **ที่ไม่ลดเหลือ 0 ms** เพราะมอนที่ spawn เฟรมนั้นเลยจะตายก่อน wave manager ลงทะเบียนเสร็จ
  ช่อง 100 ms ที่เหลือไว้จึงไม่ใช่ "รอดูว่าค้างจริงไหม" แต่เป็นระยะให้ spawn ลงทะเบียนเสร็จ — ที่ 20x
  มันคือ 2 วินาทีในเกม เหลือเฟือ
- ความเร็วปกติ (1x) ไม่แตะ ยังรอ 2.5 วิ เพราะที่ 1x ไม่มีอาการค้าง
  การไปฆ่ามอนแทนฮีโร่ที่นั่นแค่เปลี่ยนเกมโดยไม่มีเหตุผล
- **`TBHHook\build.bat` เลิกขึ้น `BUILD OK` เวลา copy ไม่สำเร็จ** — เกมล็อก
  `TBHHook.dll` ไว้หลัง inject ถ้าเกมเปิดอยู่ copy ไป `TrainerBuild` จะล้มเหลว
  แต่ script ก็ยังขึ้น BUILD OK อยู่ดี เท่ากับเอา dll ตัวเก่าไปทดสอบโดยไม่รู้ตัว
  ตอนนี้เช็ค errorlevel แล้ว ขึ้น `COPY FAILED` แล้ว exit 1
- **ต้องอัปเดตทั้ง `TBH Trainer.exe` และ `TBHHook.dll`** รอบนี้ hook เปลี่ยน
  (`SharedState` ยัง 116 byte เท่าเดิม จึงไม่พังถ้าอัปไม่ครบ แต่ก็จะไม่ได้ของใหม่)

## เปลี่ยนแปลงใน v2.0.3

- **อัปเดตอัตโนมัติใช้ได้กับทุกคนแล้ว** — repo เปิดเป็น public ตั้งแต่ v2.0.1 แต่ตัวเช็กอัปเดต
  ยังเขียนไว้ตามสมัยที่ repo เป็น private คือบังคับต้องมี GitHub token ถ้าเครื่องไม่มี git login
  เก็บไว้ ตอนเปิดโปรแกรมจะข้ามการเช็กไปเลย และถ้ากด Check for updates เองก็จะเด้งถาม token
  ทั้งที่ไม่จำเป็นอีกแล้ว ตอนนี้เรียก GitHub API แบบไม่ส่ง `Authorization` เลย
- **เลิกใช้ token และลบของเก่าทิ้ง** — ตัดโค้ดอ่าน token จาก Windows Credential Manager,
  หน้าต่างขอ token และการเก็บ token ออกทั้งหมด (`Updater.cs` จาก 350 เหลือ 208 บรรทัด)
  ถ้าเคยใส่ token ไว้ เปิดเวอร์ชันนี้ครั้งแรกจะลบ credential `TBH Trainer/GitHub` ให้
  เพราะไม่มีประโยชน์แล้ว ไม่ควรทิ้ง token ค้างไว้ในเครื่อง
- ข้อความแจ้งเตือนเลิกพูดถึง "invited users" ทั้งหมด
- **คนที่ใช้ v2.0.2 หรือเก่ากว่าต้องโหลด zip เองครั้งนี้ครั้งเดียว** เพราะตัวเช็กอัปเดตของเวอร์ชันเก่า
  มองไม่เห็น release ถ้าเครื่องไม่มี token หลังจากนี้อัปเดตอัตโนมัติจะทำงานเอง
- hook ไม่เปลี่ยน `SharedState` ยังเป็น 116 byte เหมือน v2.0.2

## เปลี่ยนแปลงใน v2.0.2

- **แก้อาการเร่งสปีดแล้วด่านค้าง** เล่นที่ 20x ได้ต่อเนื่องแล้ว

  One-hit kill ลด HP มอนเหลือ 1 แล้วปล่อยให้ฮีโร่ตีให้ตาย เพื่อให้การตาย ดรอป และการนับ
  วิ่งตามเส้นทางปกติของเกม พอเร่งสปีด มอนบางตัวที่ฮีโร่ไปไม่ถึงจะ**นั่งอยู่ที่ 1 HP ตลอดไป**
  ด่านรอการตายที่ไม่มีวันเกิด progress เลยค้างโดยขาดไปแค่ตัวเดียว

  ตอนนี้มอนที่ค้างอยู่ที่ 1 HP โดยไม่มีใครเก็บ จะถูกสั่งตายด้วย `Monster.gwm(killer)` ซึ่งเป็น
  **เมธอดเดียวกับที่ฮีโร่เรียกตอนตีตาย** spawn manager กับตัวนับด่านจึงเห็นการตายแบบปกติ
  ไม่ใช่การลบมอนทิ้ง และส่ง killer เป็นฮีโร่เพื่อให้เครดิต/ดรอป/EXP ยังถูกต้อง

  - รอ **0.5 วินาที** ตอนเปิด speedhack (ที่ 20x คือ 10 วินาทีในเกม นานเกินพอ)
  - รอ **2.5 วินาที** ตอนความเร็วปกติ ที่ความเร็วปกติไม่มีอาการนี้ จึงปล่อยให้ฮีโร่ฆ่าเองตามเดิม
  - เก็บกวาดทีละ 1 ตัวต่อรอบ (ทุก 0.25 วินาที)
  - ทำงานใน frame hook เท่านั้น — เรียกเมธอดของเกมจาก worker thread ทำให้ Unity พัง
  - Self-check มีบรรทัด `stuck monsters finished: N` ให้ดูว่ามันทำงานไปกี่ครั้ง

## เปลี่ยนแปลงใน v2.0.1

- ปุ่ม **☕ Support on Ko-fi** มุมขวาบนของแบนเนอร์ กดแล้วเปิด [ko-fi.com/kewiv](https://ko-fi.com/kewiv) ในเบราว์เซอร์
- ไม่มีการเปลี่ยนแปลงอย่างอื่น hook เหมือน v2.0.0 ทุกประการ

## เปลี่ยนแปลงใน v2.0.0

- **God mode ตามทันตอนเร่งสปีด** — เดิมเติม HP จาก worker thread ทุก ~33 ms ตามเวลาจริง
  ซึ่งใช้ไม่ได้ที่ 10x–20x เพราะเกมคำนวณการต่อสู้ไป 10–20 เท่าระหว่างสองรอบเติม ฮีโร่จึงตาย
  ก่อนรอบถัดไปจะมาถึง ตอนนี้เติมจาก frame hook **ทุกเฟรม** ผูกกับ update ของเกมเอง
  (ตัวจับเวลาเดิมยังอยู่เป็น fallback สำหรับ build ที่ติดตั้ง frame hook ไม่ได้)
- **Chest log** (ปุ่ม *Chest log*) — ไทม์ไลน์ว่ากล่องดร็อบและถูกเปิดเมื่อไหร่ ครอบทั้ง 6 ชนิด
  (โรคระบาด × 3 + ปกติ × 3) พร้อมยอดรวมและอัตรา "กล่องละกี่วินาที" อ่านจากจำนวนกล่องที่เกม
  เก็บอยู่แล้ว สุ่มทุก 1 วินาทีจาก main thread **ไม่เขียนอะไรลงเกมเลย** กด Shift ค้างตอนคลิก
  เพื่อล้างแล้วเริ่มนับใหม่
- **Chest upgrades** (ปุ่ม *Chest upgrades*) — อ่านค่า `EAccountStatus` ที่เกี่ยวกับกล่อง:
  โอกาสดรอปกล่อง (มอนธรรมดา / บอสด่าน) และค่าที่ผูกกับเพดานการถือครองกล่องโรคระบาด
  ทั้ง 3 ชนิด พร้อม**จำนวนกล่องที่ถืออยู่จริง** อ่านผ่านเมธอดของเกมเอง ค่าถูก encode แบบ
  ObscuredInt ตามเดิม
- Self-check เพิ่มบรรทัดจำนวนกล่องโรคระบาดที่ถืออยู่
- **ลบโค้ด auto corrode ออก** — ทดลองป้อนของเข้าคิวบ์เพื่อทำแต้มปนเปื้อนอัตโนมัติ แต่สั่งรัน
  สูตรไม่สำเร็จ (เรียก `wh.Cube.izp()` แล้วคิวบ์ไม่ใช้ของเลย) จึงถอดออกทั้งหมดแทนที่จะทิ้ง
  โค้ดที่เรียกไม่ถึงไว้ใน release
- `SharedState` เป็น 112 byte — ต้องใช้ hook กับ trainer เวอร์ชันเดียวกัน

### สิ่งที่รู้เพิ่มเกี่ยวกับกล่องโรคระบาด

- กล่องมี**เพดานการถือครอง** ถ้าถือครบแล้วไม่เปิด **กล่องใหม่จะไม่ดร็อบเลย** (ไม่ใช่ดร็อบน้อยลง)
  เป็นข้อจำกัดของที่เก็บ ไม่ใช่เรื่อง drop rate
- ค่าที่เก็บใน `MaxAmountPlagueNormalChest` อ่านได้ 5 ขณะที่เพดานจริงคือ 20 และค่านี้ไม่ขยับ
  ตอนเก็บกล่อง จึง**ไม่ใช่จำนวนกล่อง** — น่าจะเป็นเลเวลอัปเกรด ยังไม่ได้พิสูจน์
- เขียนค่าพวกนี้แล้ว**ไม่ติดข้ามการปิดเปิดเกม** โหลดใหม่จากเซฟทุกครั้ง
- เกมไม่ clamp ค่าเหล่านี้เลย (เขียน 1,000,000,000 ก็รับ) จึงไม่มี "เพดานที่เกมออกแบบไว้"
  ให้ดันไปหา ตัวโอกาสดรอปกล่องจึงเป็น **อ่านอย่างเดียว**
- ชนิดกล่องคือ `EBoxType` (NORMAL 0 / BOSS 1 / ACTBOSS 2) × `EContentType` (NONE 0 / PLAGUE 1)
- ตอนจบด่านเกมยิง request ไป backend (`StageClearFunction`) แล้วรอคำตอบ เป็นเวลาจริงที่
  เร่งสปีดไม่ช่วย จึงเป็นพื้นตายตัวของรอบการเล่น

## เปลี่ยนแปลงใน v1.7.0

- **Bag → stash เมื่อกระเป๋าเต็ม** (checkbox ติ๊กไว้ตั้งแต่เปิดโปรแกรม) เปิดกล่องรัวได้โดยไม่ต้องมาเคลียร์กระเป๋าเอง
  - **หน้า 1 ของคลังเป็นหินวิญญาณเท่านั้น**: หินวิญญาณลงหน้า 1 เสมอ (ลองวางซ้อนกองเดิมก่อน กองละ 5), ของอื่นลงหน้า 2 เป็นต้นไป, ของที่ไม่ใช่หินวิญญาณซึ่งค้างอยู่ในหน้า 1 จะถูกย้ายออก
  - นอกนั้นไม่จัดเรียงอะไรเลย
  - ปุ่ม **Empty bag now** เคลียร์กระเป๋าทันทีโดยไม่ต้องรอเต็ม
  - ย้ายด้วย `rz.ije(MoveRequest, Action<MoveResult>)` แบบเดียวกับผู้เล่นลากวาง เกมจึงเช็คเงื่อนไขของมันเองครบ (เฉพาะ **1.2.8** build อื่นยังไม่ได้ map RVA)
  - ตัวจับ "กระเป๋าเต็ม" ใช้สัญญาณจากตัวเปิดกล่อง (กด 2 ครั้งแล้วจำนวนกล่องไม่ลด) เพราะ slot API ตอบความจุเป็น 260 แถวของตาราง ไม่ใช่ความจุจริงที่ผู้เล่นปลดล็อก
- `SharedState` กลับมาเป็น 104 byte (`rvaSlotMove` 0x64) — ต้องใช้ hook กับ trainer เวอร์ชันเดียวกัน

## เปลี่ยนแปลงใน v1.6.0

- **Max stats เพิ่มเป็น 12 ค่า**: เพิ่ม Area of Effect 8, Skill Range 3, Projectile Count 5, Multistrike 3 (ของเดิม Attack Dmg 1,000,000 / Attack Speed 50 / Crit Chance 1.0 / Crit Damage 100 / CDR 10 / Armor 5,000,000 / Move Speed 60 / Cast Speed 10)
  - offset ทุกตัวดึงมาจาก `Hero.gwo(StatType)` ซึ่งเป็น switch ที่เกมใช้เขียนค่าลง Unit เอง ไม่ได้เดา และยืนยัน Move/Cast Speed ที่หาไว้ใน v1.5.0 ซ้ำอีกรอบ
  - Projectile Count กับ Multistrike ตั้งไว้น้อยตั้งใจ เพราะแต่ละหน่วยคือกระสุน/การตีจริง ใส่เยอะเป็นปัญหา FPS ไม่ใช่ความแรง
  - stat ไม่ได้เป็น ObscuredFloat ทั้งหมด: Skill Range เป็น float ธรรมดา, Projectile Count กับ Multistrike เป็น int ธรรมดา (Multistrike เขียน 2 ที่), Additional EXP เป็น ObscuredInt
  - **แก้บั๊ก ObscuredInt**: ACTk เก็บเป็น `hidden = (value ^ key) + key` ไม่ใช่ XOR ธรรมดา ตอนแรกอ่าน/เขียนผิดทำให้ค่าออกมาเป็นขยะ (เช่น `-1.85e+09` แทน `0`)
  - lock แยกราย stat เพิ่มใน dropdown: Area of Effect / Skill Range / Projectile Count / Multistrike
  - EXP (Increase EXP / Additional EXP) หา offset ได้แล้วแต่ยังไม่ใส่ใน Max stats เพราะเลเวลตันหมดแล้ว ทดสอบไม่ได้ (ยังเห็นค่าได้ใน Scan)
- **ปุ่ม Self-check** (แท็บ Hero): หน้าเดียวจบ แทนการอ่าน log ยาว ๆ — hook ยังตอบไหม, เกมเดินเฟรมกี่ fps, il2cpp/Time/Stash resolve หรือยัง, HP และจำนวน lock ของฮีโร่แต่ละตัว, box API + error, จำนวนช่อง Stash

- **เกมอัปเดตแล้วยังใช้ได้ทันที ไม่ต้องรอ trainer เวอร์ชันใหม่**: ถ้าไม่มี profile ไหนตรง trainer จะ scan หา detector ACTk ทั้ง 6 ตัวใน `GameAssembly.dll` เอง
  - ทั้ง 6 ตัวเรียงตัวเหมือนเดิมทุก build ตั้งแต่ 1.00.08 ถึง 1.2.8 (ระยะห่างจาก `ObscuredCheatingDetector.Check` เท่ากันเป๊ะ) จึงหาโดยจับคู่ prologue ทั้งชุด
  - ต้องเจอ **ตำแหน่งเดียว** และครบทั้ง 6 ตัวเท่านั้นถึงจะยอมใช้ ถ้าเจอหลายที่หรือไม่ครบจะไม่เดา (เขียน RET ผิดที่ = แก้โค้ดเกมมั่ว)
  - build ที่ scan ได้จะเปิดให้แค่ **ACTk bypass + Speedhack** ส่วน Hero stats / Item spawn / Scan ยังปิดไว้จนกว่าจะยืนยัน offset ของ build นั้น
  - ตอนเปิดโปรแกรมจะบอกไว้เลยว่า build ที่ติดตั้งอยู่รู้จักไหม และถ้าไม่รู้จัก scan ผ่านหรือเปล่า
- แก้ **Injector** รายงานผลตรงขึ้น (จาก v1.5.0) และ hook รอ il2cpp นานขึ้น

## เปลี่ยนแปลงใน v1.5.1

- ถอดฟีเจอร์จัดของออกทั้งหมดตามที่สั่ง: **Organize Stash (7 pages)**, checkbox **Organize after opening boxes**, **Sort Stash** และ **Auto Stash (Lv90+)** — ลบทั้งปุ่มและโค้ดใน hook (slot move API, organizer, UI click, auto-stash job)
- เหลือ **Auto open boxes (every 2s)** ไว้อย่างเดียวในกลุ่มนั้น
- `SharedState` เหลือ 100 byte: ตัด `rvaSlotObj` / `rvaSlotCtx` / `rvaSlotAction` / `rvaStashSortAll` / `rvaSlotMove` ที่ไม่มีใครใช้แล้ว (ต้องใช้ hook กับ trainer เวอร์ชันเดียวกัน)
- คำสั่งที่เหลือของ hook: 0 scan, 7 layout dump, 3/4/5/6/8-11/22/23 hero stat lock, 12 one-hit kill, 13 god mode, 14 inventory scan, 16 auto open boxes, 19 stash list (read-only), 24 max stats

## เปลี่ยนแปลงใน v1.5.0

- **Max stats (all heroes)**: ปุ่มเดียวตั้งค่าสถานะสูงสุดให้ฮีโร่ทุกตัวในทีม แล้ว lock ไว้ (hook เขียนซ้ำทุก ~0.2 วิ ฮีโร่ที่เกิดใหม่/ฟื้นก็ได้ด้วย) กด **Release** เพื่อปลด
  - ค่าที่ใช้: Attack Damage 1,000,000 / Attack Speed 50 / Crit Chance 1.0 (100%) / Crit Damage 100 / CDR 10 / Armor 5,000,000 / Move Speed 60 / Cast Speed 10
  - เป็นค่าสูงสุดเท่าที่เกมยังเล่นได้ปกติ (ค่าจริงในเกมตอนนี้ราว ๆ Move Speed 16-30, Cast Speed 0.7-3.6)
- เพิ่ม lock แยกราย stat: **Attack Dmg / Move Speed / Cast Speed** ในกล่อง dropdown (Move Speed = Unit +0x154, Cast Speed = Unit +0x12C ยืนยันจาก property getter ของ 1.2.8)
- แก้ **Injector**: ใช้ full path และเช็คผลของ `LoadLibraryW` จริง เมื่อก่อนถ้าโหลดไม่สำเร็จจะยังขึ้นว่า "DLL injected." แล้วไปพังทีหลังตอนทุกคำสั่ง timeout
- hook รอ il2cpp นานขึ้น (10 วิ → 2 นาที) สำหรับตอนเปิดเกมครั้งแรกหลังรีสตาร์ตเครื่องที่โหลดช้า

## เปลี่ยนแปลงใน v1.4.9

- **Organize Stash (7 pages)**: หน้า 1 Soul stone, 2 ตกแต่ง, 3 สลัก, 4 จารึก, 5 อาวุธหลัก+รอง, 6 หมวก/เกราะ/มือ/เท้า, 7 สร้อย/ต่างหู/แหวน/กำไล
  - ก่อนจัดจะย้ายเกียร์ Lv90+ และวัสดุ 4 หมวดข้างบนจากกระเป๋าเข้า Stash และลากวัสดุชนิดเดียวกันมารวมกอง (สูงสุด 5)
  - ในหน้าเกียร์เรียงตามชิ้น แล้วเกรดสูงก่อน แล้วเลเวล; วัสดุเรียงตามรหัสไอเทม
  - ของที่ไม่อยู่ในหมวด (Crafting / Offering / ETC) และส่วนที่เกิน 49 ชิ้นไปอยู่ท้าย Stash
  - checkbox **Organize after opening boxes**: จัดอัตโนมัติ 4 วินาทีหลังเปิดกล่องใบสุดท้าย
  - ย้ายด้วย `rz.ije(MoveRequest, Action<MoveResult>)` แบบเดียวกับผู้เล่นลากวาง (DRAG = สลับ / รวมกอง)
- `SharedState` ขยายเป็น 120 byte (`rvaSlotMove` 0x74)
- ปุ่ม Sort Stash (Sort ของเกม) จะจัดกลับเป็นแบบของเกม ถ้ากดแล้วให้กด Organize ใหม่

## เปลี่ยนแปลงใน v1.4.8

- แก้ hook ค้าง (ทุกคำสั่ง timeout, อมตะหยุด): เดิม hook เห็น `WM_DESTROY` ของหน้าต่างไหนก็ได้บน thread ของเกม แล้วคิดว่าเกมกำลังปิด แต่หน้าต่าง IME (`MSCTFIME UI`) ถูกปิดและสร้างใหม่เองระหว่างเล่น ตอนนี้ดูเฉพาะหน้าต่างหลักของ Unity, `WM_QUIT` และ `WM_ENDSESSION` เท่านั้น
- Sort Stash เรียก handler ของปุ่ม Sort (`wh.Stash.kcb`) ตรงๆ จัดทุกหน้า ไม่ต้องเปิดหน้า Stash ก่อน
- ระหว่างรองาน main thread (Auto Stash / Sort) ยังเติม HP และ lock ต่อ
- `SharedState` ขยายเป็น 116 byte (`rvaStashSortAll` 0x70)

## เปลี่ยนแปลงใน v1.4.7

- รองรับเกม 1.2.8 (Steam build 25454993, profile `V128`)
- ปุ่ม **Sort Stash**: กดปุ่ม Sort ของหน้า Stash ในเกมแทนผู้เล่น (invoke `UI_Stash.SortingButton` → `Button.onClick` บน main thread)

## เปลี่ยนแปลงใน v1.4.6

- God mode เติม HP ให้ **hero ทุกตัวในด่าน** ทุก ~33 ms (หาจาก `DamageableType.Hero` เหมือนตีทีเดียวตาย) ไม่ผูกกับช่อง UI กัน hero ตายในดินแดนโรคระบาด Torment
- HP lock เพิ่มจาก 10,000,000 เป็น **2,000,000,000** (ต่ำกว่า int.MaxValue เผื่อเกมแปลง HP เป็น int)

## เปลี่ยนแปลงใน v1.4.5

- แก้ hook ค้าง (ทุกคำสั่ง timeout, Stash API not ready) บนบางเครื่อง: เลิกเช็ก frame จาก `SlotInteractionManager.Update` แล้วย้ายตัวดัก per-frame ไปที่ `InputManager.Update` (Auto เปิดกล่องไม่ต้องเปิดหน้ากระเป๋าแล้ว)
- กด Disconnect แล้ว hook ปลด thread ออกจาก il2cpp (`il2cpp_thread_detach`) ปิดเกมแล้วไม่ค้าง Not responding

## เปลี่ยนแปลงใน v1.4.4

- รองรับเกม 1.2.7 (Steam build 25453330, profile `V127`) แก้เฉพาะ trainer, hook เหมือน v1.4.3

## เปลี่ยนแปลงใน v1.4.3

- Auto เปิดกล่อง (checkbox **Auto open boxes (every 2s)** ติ๊กไว้ตั้งแต่เปิดโปรแกรม) เรียก click handler ของ `StageBox` แบบเดียวกับคลิกซ้าย เกมจึงยังเช็กกระเป๋าเต็มเอง ถ้าจำนวนกล่องไม่ลด 5 ครั้งติดจะพัก 30 วิ
- Auto Stash (Lv90+) ย้ายของผ่าน `SlotInteractionManager` บน main thread (detour `SlotInteractionManager.Update`)
- Scan items นับเฉพาะช่อง Stash ที่ปลดล็อกแล้ว (แต่ละคนมีไม่เท่ากัน)
- ปุ่ม Launch Game
- Disconnect / ปิด trainer สั่ง hook ให้หยุด และมี remark ให้กด Disconnect ก่อนปิดเกม
- `SharedState` ขยายเป็น 112 byte (`rvaBoxCount` 0x68, `trainerPaused` 0x6C) ต้องใช้ hook กับ trainer เวอร์ชันเดียวกัน

---

# 3. ข้อมูล offset ของ 1.2.6

Profile: `GameBuildProfile.V126` (BuildId 10206) — layout เหมือน 1.2.4 ทุกอย่าง ต่างกันแค่ address
section `il2cpp` ใช้สูตร file offset = RVA − 0x1400

| Detector | RVA | Disk offset |
|---|---|---|
| ObscuredCheatingDetector.Check | 0x738DE0 | 0x7379E0 |
| ObscuredCheatingDetector.Compare | 0x738F70 | 0x737B70 |
| ObscuredCheatingDetector.CompareExt | 0x739050 | 0x737C50 |
| InjectionDetector.Check | 0x738300 | 0x736F00 |
| SpeedHackDetector.Update | 0x73DCF0 | 0x73C8F0 |
| SpeedHackDetector.OnApplicationPause | 0x73DC60 | 0x73C860 |

| หน้าที่ | Method | RVA |
|---|---|---|
| เพิ่ม item | `wh.vc.jmk(int itemKey, ulong uid, EItemGetSourceType, int count, bool)` | 0x978030 |
| หา item จาก key | `wh.vc.jmu(int)` | 0x979070 |

ตั้งแต่ 1.2.6 obfuscator **โคลน** method เพิ่ม item ออกมา 4 ชุด (`eep`, `jmk`, `hja`, `bva`) และตัวหา item 2 ชุด (`ecq`, `jmu`)
ทุกชุดขนาดเท่ากันและเรียก function ข้างในชุดเดียวกัน (`jml` / `jmm` / `jmn`) จึงใช้ตัวไหนก็ได้ เลือกกลุ่ม `jm*` ไว้
Hero, `StageManager`, `ItemInfoData`, `EGradeType` และ `EItemGetSourceType.MonsterDieReward = 6` เหมือน 1.2.4

---

# 3.1 ข้อมูล offset ของ 1.2.4

Profile: `GameBuildProfile.V124` (BuildId 10204)
วิธี detect: เทียบ signature ของ ACTk ใน memory ก่อน แล้วค่อยเทียบ memory กับ disk และตอนเปิด trainer จะ detect จากไฟล์บน disk เพื่อขึ้น pop-up บอกเวอร์ชัน

## ACTk (หาด้วยการ scan รูปแบบ prologue ใน GameAssembly.dll)

Detector ทั้ง 6 ตัวเรียงตัวเหมือน 1.00.09 แค่เลื่อนไป **+0x807B0** ทั้งชุด
section `il2cpp` ใช้สูตร file offset = RVA − 0x1A00

| Detector | RVA | Disk offset |
|---|---|---|
| ObscuredCheatingDetector.Check | 0x741FF0 | 0x7405F0 |
| ObscuredCheatingDetector.Compare | 0x742180 | 0x740780 |
| ObscuredCheatingDetector.CompareExt | 0x742260 | 0x740860 |
| InjectionDetector.Check | 0x741510 | 0x73FB10 |
| SpeedHackDetector.Update | 0x746F00 | 0x745500 |
| SpeedHackDetector.OnApplicationPause | 0x746E70 | 0x745470 |

## Item API (ได้จาก dump ใน `dump_1.2.4/`)

| หน้าที่ | 1.00.09 | 1.2.4 | RVA |
|---|---|---|---|
| เพิ่ม item | `ue.ti.blk(int, ulong, bool)` | `we.va.jiv(int itemKey, ulong uid, EItemGetSourceType, int count, bool)` | 0x96E930 |
| หา item จาก key | `ue.ti.isr(int)` | `we.va.jjc(int)` | 0x96F2D0 |

- Spawn ส่งเป็น `MonsterDieReward` (source 6) ครั้งละ 1 ชิ้น
- `AddItemResult` ไม่เปลี่ยน (`AddResult` อยู่ที่ +0x4)
- Stash map ไว้แล้วแต่ยังไม่ได้ใช้ (spawn เข้า inventory ตรงๆ): `we.Stash.jxs` 0x9A76C0 (insert), `jyb` 0x9A8B40 (slot), `jxn` 0x9A6C30 (init), `StashSaveData.ctor(int)` 0xA93070

## Hero (ยืนยันด้วย Dump hero layout ในเกม)

เหมือน 1.00.09 ทุกตำแหน่ง:

| ส่วน | Offset |
|---|---|
| `StageManager.HeroList` | +0x30 |
| `Unit.UnitHealthController` (type `pf` → `pq`) | +0xB0 |
| `Unit.b_isHero` | +0x100 |
| Attack Damage (ObscuredFloat) | +0x104 |
| Attack Speed | +0x118 |
| Cast Speed | +0x12C |
| Armor | +0x140 |
| Crit Chance | +0x168 |
| Crit Damage | +0x17C |
| Cooldown Reduction | +0x190 |
| HP ปัจจุบัน / HP สูงสุด (ใน health controller) | +0x40 / +0x4C |

มอนสเตอร์อ่านจาก `Dictionary<DamageableType, HashSet<Unit>>` ของ `StageManager` (+0x58 บน 1.2.4) โดยหา**จาก type ของ field** ไม่ใช้ชื่อ และ `DamageableType.Monster` = 2

---

# 4. สิ่งที่แก้ใน hook ให้ทนการอัปเดตเกม

- **1.2.4 ไม่ export `il2cpp_method_get_pointer`** จึงใช้ `MethodPointer()` อ่านจาก `MethodInfo->methodPointer` (field แรก) แทน ถ้าไม่มีส่วนนี้ การหา method จาก RVA จะล้มเหลวเงียบๆ ทั้งหมด
- **หา item API จาก RVA ไม่ใช้ชื่อ** เพราะ 1.2.4 เอาชื่อสั้นเดิมไปใช้กับ class อื่น (`ti` กลายเป็น class save data) และมี method หลอกที่ signature ซ้ำกัน
- **หา singleton จาก type**: `FindSingletonInstance()` รับ static field ที่ทั้ง type และ class ของค่าเป็น class นั้นเอง ชื่อ field อย่าง `bbwm` เปลี่ยนก็ไม่พัง
- **หา database item จากชื่อ field** (`itemInfoData` + `currencyInfoData`) ที่ obfuscator ไม่แตะ (`yq` บน 1.00.09 = `bco` บน 1.2.4)
- **ตัด fallback ไป 1.00.08 ทิ้ง** พอ trainer ส่ง profile แล้ว RVA ที่ไม่มีจะเป็น 0 แทนที่จะไปเรียก address เก่าซึ่งทำให้เกม crash
- Hero lock เก็บตามช่อง แล้วใส่ค่าซ้ำทุก ~0.2 วินาที (~33 ms ตอน God mode) รวมถึง hero ที่ spawn หรือฟื้นทีหลัง
- `SharedState` ขยายเป็น 84 byte (`rvaItemInfo` ที่ 0x50)

## สิ่งที่แก้ใน trainer

- **Connect ทำครบทุกขั้นในปุ่มเดียว**
- แท็บ Hero Stats: lock ได้ทุก stat รายตัว, `Clear Hero Locks`, checkbox ตีทีเดียวตาย / God mode และปุ่ม **Dump hero layout** สำหรับ build ที่ยังไม่ verify (อ่านแค่ metadata ปลอดภัยทุกเวอร์ชัน)
- Pop-up ตอนเปิดโปรแกรมและตอน Connect บอกว่าเวอร์ชันนี้ใช้อะไรไม่ได้บ้าง
- Minimize ยุบลง system tray
- หาเกมใน Steam library ทุก drive จาก `libraryfolders.vdf`
- `SafeComboBox` กัน crash จาก bug ของ WinForms ตอนกด Ctrl+Backspace ใน dropdown
- ลบแท็บ Extra Features และ `StaticPatcher` ออกแล้ว

---

# 5. ข้อจำกัดบน 1.2.4

## Item ที่ขายบน Steam Market ได้ spawn แล้วใช้ไม่ได้

เกมปฏิเสธของที่ spawn ซึ่งมี flag `IsCanExchangeMarketable = True` โดยขึ้นว่า "ไอเทมไม่ถูกต้อง" เพราะของพวกนี้ต้องมีตัวจริงอยู่ใน Steam Inventory ได้แก่:

- อุปกรณ์รุ่นที่ ItemKey ลงท้าย **`…193`**
- **วัสดุใส่รู**ทุกตัว: ตกแต่ง `11xxxx`, สลัก `12xxxx`, จารึก `13xxxx`
- **วัสดุเพิ่มแต้มกัดกร่อน**: `1501xx`, `1900xx`, `1901xx`
- วัสดุคราฟต์และเครื่องบูชา

**ให้ใช้รุ่น `…191` / `…192` แทน** stat เท่ากันแต่ไม่ติด flag นี้

การทำให้ของ spawn ขายบน Market ได้ เพิ่ม drop rate หรือเพิ่ม % สังเคราะห์ในคิวบ์ สามารถทำได้

## อื่นๆ

- **Scan items** ต้อง map class stash/save ก่อน
- **Attack Damage lock** เปลี่ยนตัวเลขที่แสดง แต่ดาเมจจริงไม่เปลี่ยน (เป็นแบบนี้ตั้งแต่ 1.00.09) จึงไม่เปิดใน UI

---

# 6. ข้อมูลเกมที่ extract ไว้

- `dump_1.2.4/` — ผลจาก Il2CppDumper (`dump.cs`, `il2cpp.h`, `script.json`)
- `dump_1.2.4/csv/` — ตาราง data ของเกม 48 ตาราง ที่ดึงจาก `sharedassets0.assets` เช่น `ItemInfoData`, `GearInfoData`, `HeroInfoData`, `UniqueModInfoData`, `MaterialInfoData`, `StatModInfoData` ใช้หา item ได้โดยไม่ต้องเปิดเกม

## การอ่าน ItemKey ของอุปกรณ์

รูปแบบ `PPGLLV`: 2 หลักแรกคือประเภท, หลักที่ 3 คือ grade, 2 หลักถัดมาคือ level, หลักสุดท้ายคือ variant
ตัวอย่าง `319191` = ธนู, Cosmic (9), Lv90, variant 1

| Grade | เลข | Grade | เลข |
|---|---|---|---|
| ทั่วไป (Common) | 0 | อาร์คานา (Arcana) | 5 |
| ไม่ธรรมดา (Uncommon) | 1 | เหนือกว่า (Beyond) | 6 |
| หายาก (Rare) | 2 | สวรรค์ (Celestial) | 7 |
| ตำนาน (Legendary) | 3 | ศักดิ์สิทธิ์ (Divine) | 8 |
| อมตะ (Immortal) | 4 | จักรวาล (Cosmic) | 9 |

## อาวุธของแต่ละอาชีพ

| อาชีพ | อาวุธหลัก | อาวุธรอง | ตัวอย่างชุด Cosmic Lv90 |
|---|---|---|---|
| Knight | SWORD | SHIELD | `309191` `409191` |
| Ranger | BOW | ARROW | `319191` `419191` |
| Sorcerer | STAFF | ORB | `329192` `429191` |
| Priest | SCEPTER | TOME | `339192` `439192` |
| Hunter | CROSSBOW | BOLT | `349191` `449192` |
| Slayer (DLC) | AXE | HATCHET | `359191` `459192` |

เกราะและเครื่องประดับใช้ร่วมกันได้ทุกอาชีพ: หมวก `509192`, เกราะ `519191`, ถุงมือ `529191`, รองเท้า `539191`, สร้อย `609191`, ต่างหู `619192`, แหวน `629191`, กำไล `639191`

---

# 7. วิธี migrate เมื่อเกมอัปเดตครั้งหน้า

ทุกครั้งที่เกมอัปเดต `GameAssembly.dll` จะถูก compile ใหม่ RVA และชื่อที่ obfuscate ไว้จะเปลี่ยนหมด
Trainer จะปฏิเสธการ patch เมื่อ byte ไม่ตรง (ปลอดภัย) และขึ้น pop-up บอกว่าไม่รองรับ

## ขั้นที่ 1 — ตรวจเวอร์ชัน

อ่าน `Version.txt` ในโฟลเดอร์เกม และ `buildid` ใน `steamapps/appmanifest_3678970.acf`

**ระยะ RVA → file offset เปลี่ยนทุก build** ต้องหาใหม่เสมอ ห้ามเอาของ build ก่อนมาใช้

| build | delta |
|---|---|
| ≤ 1.3.0 | `0xE00` |
| 1.3.1 | `0x1200` |
| 1.3.2 | `0x1A00` |

**และ `Version.txt` ไม่พอ** — 27 ต.ค. 2026 Steam เขียน `GameAssembly.dll` กับ `global-metadata.dat`
ใหม่ทั้งคู่โดยที่ `Version.txt` ยังเป็น `1.3.2` เหมือนเดิม วิธีที่เชื่อได้คืออ่านไบต์ที่ file offset ของ
ACTk ทั้ง 6 ตัวแล้วเทียบกับ prologue ใน profile ถ้าตรงครบแปลว่าเป็นการ revalidate ไม่ใช่ patch

## ขั้นที่ 2 — หา ACTk RVA ชุดใหม่

Detector ทั้ง 6 ตัวมักเรียงตัวเหมือนเดิมและเลื่อนไปพร้อมกันทั้งชุด ใช้วิธี scan หา prologue 6 byte ของทั้ง 6 ตัวที่ระยะห่างสัมพัทธ์เท่าเดิม แล้วยืนยันว่าเจอตำแหน่งเดียว จากนั้นกรอกลง `GameBuildProfile` เป็น profile ใหม่

prologue ที่ใช้:

| Detector | Signature |
|---|---|
| ObscuredCheatingDetector.Check | `41 56 48 83 EC 20` |
| ObscuredCheatingDetector.Compare / CompareExt | `48 89 5C 24 10 48` |
| InjectionDetector.Check | `40 53 48 83 EC 20` |
| SpeedHackDetector.Update | `40 56 48 83 EC 70` |
| SpeedHackDetector.OnApplicationPause | `48 89 5C 24 08 57` |

อย่าลืมคำนวณ disk offset ใหม่จาก section header (`RVA − (VirtualAddress − PointerToRawData)` ของ section `il2cpp`)

## ขั้นที่ 3 — ยืนยัน layout ของ hero

ต่อเกมแล้วกด **Dump hero layout** ในแท็บ Hero Stats จะได้ field/offset/RVA ของ `StageManager`, `Hero`, `Unit`, health controller และ `ObscuredFloat` โดยอ่านแค่ metadata ไม่แตะ memory ของ object จึงปลอดภัยทุกเวอร์ชัน ไฟล์จะถูกบันทึกไว้ข้างๆ trainer

## ขั้นที่ 4 — หา item API ใหม่

รัน Il2CppDumper กับ `GameAssembly.dll` + `TaskBarHero_Data/il2cpp_data/Metadata/global-metadata.dat` แล้วหาใน `dump.cs`:

- method ที่คืนค่า `AddItemResult` (ตัวเพิ่ม item) → ใส่ `ItemAddRva`
- method static ที่รับ `int` แล้วคืน `ItemInfoData` (ตัวหา item) → ใส่ `ItemInfoRva`

ระวัง: obfuscator ใส่ method หลอกที่ signature ซ้ำกันไว้เยอะ ให้เลือกตัวที่ไม่ซ้ำ และตรวจว่า RVA นั้นไม่ถูกใช้ซ้ำกับ method อื่น
ถ้าเจอหลายตัวที่ signature เหมือนกัน (แบบ 1.2.6) ให้เทียบขนาด function จาก `.pdata` และ call target ข้างใน ถ้าเรียก function ชุดเดียวกันคือโคลนที่ใช้แทนกันได้

## ขั้นที่ 5 — ดึง CSV ของเกม (ถ้าต้องการข้อมูล item)

ตาราง data เก็บเป็น CSV แบบอ่านได้ใน `TaskBarHero_Data/sharedassets0.assets` มองหา BOM (`EF BB BF`) แล้วอ่าน TextAsset ออกมา

## ขั้นที่ 6 — ทดสอบ

| จุดที่ต้องเช็ก | ผลที่ควรได้ |
|---|---|
| Connect | log ขึ้น `Detected game build: <เวอร์ชัน>` |
| ACTk | 6/6 OK |
| Speedhack | ความเร็วเกมเปลี่ยน |
| Hero lock | HP / Attack Speed เปลี่ยนจริงในเกม |
| ตีทีเดียวตาย | มอนตายในทีเดียว ดรอปของปกติ |
| Item spawn | ของเข้า inventory |

---

# 8. การหา pointer ด้วย Cheat Engine (วิธีสำรอง)

ใช้เมื่อ dump ไม่ได้ หรืออยากยืนยันค่าที่เจอ

1. เข้าเกมให้อยู่ในการต่อสู้ที่มี hero
2. Cheat Engine → Attach `TaskBarHero.exe`
3. **Mono → Activate mono features → Dissect mono**
4. ใน `Assembly-CSharp.dll` หา `TaskbarHero.StageManager` (ดู static field ที่เป็น singleton) หรือหา instance ของ `TaskbarHero.Hero` / `TaskbarHero.Unit`
5. ที่ hero: field `UnitHealthController` → ในนั้นหา float ที่เปลี่ยนตอนโดนตี = HP
6. คลิกขวาที่ float นั้น → **Pointer scan** แล้วกรองเฉพาะ chain ที่ base เป็น `GameAssembly.dll` และนิ่ง

**ข้อควรรู้:** ชื่อ class ใน Mono dissector (เช่น `ue.Stash`, `26432251c10 : ue.ti`) ใช้ยืนยันชื่อได้อย่างเดียว ตัวเลขนำหน้าเป็น pointer ของ metadata ไม่ใช่ offset ที่ใช้ใน trainer
ส่วน stat ของ hero เป็น `ObscuredFloat` ของ ACTk จะเห็นเป็นค่าที่เข้ารหัสไว้ ต้องถอดด้วย `hiddenValue XOR cryptoKey` (layout: hash +0x00, hiddenValue +0x04, cryptoKey +0x08, fakeValue +0x0C)

---

# 9. หลักความปลอดภัยของ trainer

- ทุกการเขียน memory และการเขียนไฟล์ผ่านการเช็ก byte signature ก่อน เวอร์ชันไม่ตรงจะปฏิเสธ ไม่เขียนทับมั่ว
- ACTk patch ถูกคืนค่าเดิมตอนกด Disable และตอนปิดโปรแกรม
- Feature ที่ยังไม่ verify กับเวอร์ชันนั้นจะถูกปิดทั้งฝั่ง trainer และฝั่ง hook เพื่อไม่ให้เรียก native code ที่ address ผิด
- ใช้กับการเล่นคนเดียวแบบ offline เท่านั้น

---

# 10. สิ่งที่ยังค้าง

1. Map class stash/save ถ้าอยากได้ Scan items กลับมา
2. ตรวจ offset ทั้งหมดใหม่หลังเกมอัปเดตครั้งหน้า (scan ACTk prologue → Il2CppDumper → Dump hero layout)
3. ~~สืบต่อเรื่อง Attack Damage ว่าเกมอ่านค่าดาเมจจริงจากตรงไหน~~ เจอแล้วใน v3.1.0: ดาเมจอ่านจาก stat dictionary (StatType 1 / 41)
4. วัด layout ของ Material Stash บน 1.3.2 ใหม่ — `kcb()` นับถูกแต่การเดิน entry ตอบ 0 และ qty ต่อ key ตอบ −1 (กระทบแค่การรายงาน)
5. ยืนยันกฎ relic (gear level ≤ 0 เข้า stash) ด้วยเกียร์ที่ไม่มี level req จริงสักชิ้น
6. ลองของที่ merge เข้ามาแต่ยังไม่ได้ใช้จริง: `kStuckNormalMs`, `tools/il2dump`
7. ย่อความสูงหน้าต่าง — เนื้อหาแท็บแรกจบที่ราว 450px แต่แท็บสูง 618px ต้องวัดแท็บ Hero Stats ก่อน

---

# เครดิต

- **JamalGames** — dump ของเกมและ ACTk
- **KusursuzHacker** — offset จากฟอรัมที่เคยเป็น Extra Features (ลบออกแล้ว)
- **BabyGroot** — CE script ที่เคยเป็น High EXP (ลบออกแล้วใน v1.4.0)

---

# Support

ถ้า trainer ตัวนี้ช่วยคุณได้ สนับสนุนกันได้ที่ **[ko-fi.com/kewiv](https://ko-fi.com/kewiv)** ☕
