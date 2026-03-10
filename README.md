# Aion2DpsMeter

아이온2 (AION2) 실시간 DPS 미터기 — .NET Framework 4.8 WinForms

> 원본 프로젝트 [AION2Meter4J](https://github.com/tbread/AION2Meter4J) (Kotlin + JavaFX) 를 C# WinForms로 변환한 버전입니다.

---

## 스크린샷

> 오버레이 창은 게임 화면 위에 반투명하게 표시됩니다.

---

## 주요 기능

- **실시간 DPS 계산** — 네트워크 패킷을 캡처해 딜량·기여도·DPS를 0.5초마다 갱신
- **투명 오버레이 UI** — 테두리 없는 반투명 창 (투명도 85%), 항상 최상위 표시
- **직업 아이콘 표시** — 검성·수호성·살성·궁성·마도성·치유성·정령성·호법성 자동 판별
- **스킬 상세 창** — 플레이어 행 클릭 시 스킬별 피해량·치명타·백어택·완벽·강타 비율 표시
- **배틀타임 상태** — Fighting / Grace / Ended 상태를 색상 도트로 표시
- **스냅샷 저장** — 📷 버튼으로 현재 DPS 데이터를 텍스트 파일로 저장 (`snapshots/` 폴더)
- **단축키 리셋** — 기본 `Ctrl+R` (설정 패널에서 변경 가능)
- **접기/펼치기** — ▲ 버튼으로 미터 영역을 헤더만 남기고 접기

---

## 요구사항

| 항목 | 버전 |
|---|---|
| .NET Framework | 4.8 이상 |
| WinPcap / Npcap | 최신 버전 |
| SharpPcap | 4.5.0 |
| PacketDotNet | 1.4.8 |
| OS | Windows 10 / 11 (64비트) |

> **Npcap** 설치: https://npcap.com/#download
> **관리자 권한**으로 실행해야 패킷 캡처가 가능합니다.

---

## 설치 및 실행

```
1. Npcap 설치 (또는 WinPcap)
2. Aion2DpsMeter.exe 를 관리자 권한으로 실행
3. 아이온2 게임 실행 후 전투 진입
```

> 빌드 시: Visual Studio 2019+ 에서 `Aion2DpsMeter.sln` 열기 → NuGet 복원 → 빌드

---

## 프로젝트 구조

```
Aion2DpsMeter/
├── Forms/
│   ├── MainForm          — 메인 오버레이 창
│   └── DetailsForm       — 스킬 상세 정보 창
├── Controls/
│   └── MeterRowControl   — DPS 행 커스텀 컨트롤 (커스텀 페인팅)
├── Models/               — 데이터 모델 (ParsedDamagePacket, PersonalData 등)
├── Services/
│   ├── StreamProcessor   — 패킷 파싱 핵심 로직 (VarInt, KMP)
│   ├── StreamAssembler   — 패킷 조립 (매직 패킷 0x06 0x00 0x36 경계)
│   ├── DpsCalculator     — DPS 계산 + SKILL_MAP 450+ 항목
│   ├── PacketCaptureService — SharpPcap 기반 패킷 캡처
│   └── SnapshotService   — 스냅샷 텍스트 저장
└── Utils/
    ├── HotkeyManager     — Win32 RegisterHotKey P/Invoke
    ├── PacketAccumulator — 바이트 버퍼 관리 (최대 2MB)
    └── PropertyHandler   — UTF-8 INI 설정 파일
```

---

## 설정 파일

실행 파일과 같은 경로의 `settings.ini` 에서 설정을 변경할 수 있습니다.

```ini
server.ip=206.127.156.0/24
server.port=13328
server.timeout=10
server.maxSnapshotSize=65536
hotkey=modifiers=2,vkCode=82
```

---

## 원본과의 차이점

| 항목 | 원본 (Kotlin) | 이 버전 (C#) |
|---|---|---|
| UI | JavaFX WebView (HTML/JS) | WinForms 커스텀 페인팅 |
| 패킷 캡처 | pcap4j | SharpPcap 4.5.0 |
| 단축키 | JNA RegisterHotKey | P/Invoke RegisterHotKey |
| 오류 처리 | `exitProcess(1)` | `OnError` 이벤트 → MessageBox |
| 버전 | 하드코딩 "0.2.6" | AssemblyInfo 자동 참조 |
| 스냅샷 | 없음 | 추가 기능 |

---

## 라이선스

원본 프로젝트의 라이선스를 따릅니다.
