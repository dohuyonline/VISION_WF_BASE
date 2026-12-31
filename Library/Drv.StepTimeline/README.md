# Drv.StepTimeline

.NET Framework 4.8 WinForms 타임라인 Control 라이브러리입니다. VisionBase, Cognex, 장비 제어 코드에 대한 프로젝트 의존성 없이 사용할 수 있습니다.

## 구성

| 파일 | 역할 |
| --- | --- |
| `cCtrStepTimeline.cs` | 외부 폼에 배치하는 공개 Control. 확대·이동, 선택, 행 높이, A/B 측정선 제공 |
| `cStepTimelineDxRenderer.cs` | 내부 Direct3D 11 막대·좌표 계산, Direct2D 선·영역, DirectWrite 문자 표시 |
| `cStepTimelineScene.cs` | 내부 구간 검색 자료와 확대 단계별 요약 |
| `cStepTimelineLog.cs` | 공개 입력 데이터와 기존 STEP 로그 읽기 기능 |

SharpDX 4.2.0 참조는 이 LIB의 `Drv.StepTimeline.csproj`와 `packages.config`에 있습니다. 사용하는 프로그램은 `Drv.StepTimeline` 프로젝트 또는 DLL을 참조합니다. DLL로 배포할 때는 빌드 출력의 SharpDX 관련 DLL도 함께 배포합니다.

## 폼에 Control 배치

`Drv.StepTimeline` 참조 후 `cCtrStepTimeline`을 폼 디자이너에서 배치하거나 코드로 생성합니다. 디자이너에서는 DX 장치를 만들지 않습니다. 실행 중에는 로그가 없는 안내 화면부터 DX로 표시합니다.

VisionBase의 `cFrmHistoryStepTimeline`은 `Designer.cs`와 `resx`를 갖는 폼입니다. 로그 열기·왼쪽 시퀀스 선택 목록은 WinForms 디자이너에서 편집하며, 그래프 영역에 이 컨트롤을 배치합니다. 시퀀스 목록은 세로로 스크롤하며 체크한 시퀀스만 표시하고, 목록 위에는 전체 선택·전체 해제 버튼을 둡니다. 제목·안내·상태·상세·통계 영역 없이 타임라인이 남은 공간을 채우며, 측정선 정보만 하단에 표시합니다. 로그를 열면 전체 기간을 표시합니다. 폼의 행 높이는 24px로 고정하고, 확대·축소는 Ctrl+마우스 휠을 사용합니다. 그래프의 막대·문자·측정선·세로 스크롤·마우스 안내는 DX에서 그립니다. 그래프 내부에는 WinForms 스크롤바나 툴팁, GDI 대체 그리기를 사용하지 않습니다. 외부의 시간 이동 스크롤바는 폼에서 `ScrollTo`에 연결합니다.

```csharp
using Drv.StepTimeline;

private readonly cCtrStepTimeline timeline = new cCtrStepTimeline
{
    Dock = DockStyle.Fill,
    RowHeight = 24,
    ThresholdMs = 600
};

public MyForm()
{
    InitializeComponent();
    Controls.Add(timeline);
    Load += (sender, args) =>
    {
        DateTime start = DateTime.Today.AddHours(10);
        var entries = new[]
        {
            new cStepTimelineEntry("INSP_2D", "IMAGE_PROCESS", start, start.AddMilliseconds(700)),
            new cStepTimelineEntry("INSP_3D", "IMAGE_PROCESS", start.AddMilliseconds(200), start.AddMilliseconds(1050))
        };
        timeline.SetData(entries, start, start.AddSeconds(2));
    };
}
```

`SetData`는 폼이 만들어진 후 UI 쓰레드에서 호출합니다. 검색 자료와 요약 준비는 백그라운드에서 수행하며, 새 데이터를 넣으면 이전 준비 작업을 취소합니다. 입력 객체의 속성은 외부에서 변경하지 못하도록 되어 있습니다. 데이터가 바뀌면 새 항목을 만들어 `SetData`로 전달합니다.

## 주요 API

- `SetData(entries, start, end)`: 시간 구간과 시퀀스별 자료 표시
- `Fit()`, `Zoom(factor)`, `ScrollTo(fraction)`: 화면 조작
- `RowHeight`: 96 DPI 기준 24~72px, 기본 24px. Windows 배율에 맞춰 실제 표시 높이를 조정하며, VisionBase에서는 24px로 고정합니다.
- `ThresholdMs`: 시간 강조를 켰을 때 적용할 기준 시간
- `HighlightLongSteps`: 기준 시간 이상의 스텝 강조 여부. VisionBase 화면에서는 끄고 강조 입력도 표시하지 않습니다.
- `ResetMeasurement()`: 현재 화면의 25%, 75% 위치에 A/B선 놓기
- `ClearMeasurement()`: 측정선 해제
- `MeasurementA`, `MeasurementB`, `MeasurementDurationMs`: 측정 시각과 시간 차이
- `MeasurementChanged`, `SelectionChanged`, `ViewChanged`: 외부 UI 갱신 이벤트
- `SelectedEntry`, `SelectEntry(entry)`: 원본 항목 선택 및 해당 스텝으로 이동
- `RenderStatus`, `RenderStatusChanged`: 준비 상태, GPU/WARP 모드와 오류 안내

일반 마우스 휠은 시퀀스 행을 위아래로 이동합니다. 그래프 위에서 Ctrl+휠을 사용하면 포인터가 가리키는 시간을 기준으로 가로 시간축을 확대·축소합니다. 가로 이동은 드래그로 합니다. 세로 스크롤의 손잡이 드래그와 트랙 클릭도 지원합니다. 스텝 위에 잠시 마우스를 두면 DX 상세 안내를 표시합니다. A/B선 또는 위쪽 손잡이를 각각 드래그하면 시각이 바뀝니다. Shift+드래그로 두 선을 다시 설정하고 Esc로 해제합니다. 확대·이동 중 측정 시각, 행 높이와 글자 크기는 유지합니다.

## STEP 로그 읽기

`cStepTimelineLog.Read(paths, cancellationToken, progress)`를 백그라운드에서 호출한 뒤 반환된 `Entries`를 Control에 전달할 수 있습니다. 형식은 탭으로 구분한 `기록 시각 / 시퀀스 / 상태 / 경과(ms) / 이전 스텝 / 다음 스텝`입니다.

기록 시각은 스텝 전환 시각이며, 이전 스텝의 시작은 기록 시각에서 경과 시간을 빼서 추정합니다. 종료를 알 수 없는 항목은 점 형태로 표시합니다. 축소 요약은 작은 시간 구간의 밀집도를 보여 주며 개별 스텝의 상세 정보는 원본을 유지합니다.

원본·요약 자료는 GPU 버퍼로 재사용하고, 확대·이동 시 시간 범위와 배율을 전달합니다. 화면 문자와 선택 검색은 제한된 표시 구간만 CPU에서 처리합니다. 하드웨어 장치를 사용할 수 없을 때는 WARP를 시도하며, 이 경우 상태에 소프트웨어 그리기로 표시합니다.
