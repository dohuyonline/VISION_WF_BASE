# Tracker / Shape 구조

## 1. 역할 개요

`Tracker` 폴더는 화면 위에서 선택·이동·크기 변경·회전할 수 있는 도형(Shape)을 관리한다.

- `IShape`: 모든 도형이 따라야 하는 공통 계약
- `cShapeBase`: 도형의 공통 상태와 마우스 변형 로직의 기반 클래스
- `cTrackers`: 여러 도형을 보관하고 선택·검색·변형·그리기를 중계하는 컬렉션
- `Shape/*`: 실제 도형별 핸들 배치, 외곽선 Geometry, 변형 규칙 구현

컨트롤 계층에서는 `cCtrDisplayTracker`가 `cTrackers`를 소유하고, 렌더링 시 `Tracker.Draw(...)`를 호출한다.

## 2. 클래스 관계

```text
IShape
  ▲
  │ 구현
cShapeBase
  ├─ cShapeBaseQuadrangle
  │   ├─ cShapeRectangle
  │   ├─ cShapeSquare
  │   └─ cShapeRound
  ├─ cShapeBaseNgon
  │   ├─ cShapeTriangle
  │   ├─ cShapeDiamond
  │   ├─ cShapePentagonal
  │   ├─ cShapeHexagon
  │   └─ cShapeOctagon
  ├─ cShapeCross
  ├─ cShapeHorizontal
  ├─ cShapeParallelogram
  ├─ cShapePolygons
  ├─ cShapeRuler
  ├─ cShapeWType
  └─ cShapeLineSearch

cTrackers : List<IShape>
```

일부 도형은 중간 기반 클래스에서 공통 형태를 재사용한다. 예를 들어 사각형 계열은 8개 방향 핸들과 회전 핸들을 `cShapeBaseQuadrangle`에서 공유한다.

## 3. `IShape` 계약

### 상태

| 항목 | 설명 |
|---|---|
| `Name` | 도형 식별용 이름 |
| `IsVisible` | 그리기·검색 대상 여부 |
| `IsSelected` | 현재 선택 여부 |
| `Center`, `Width`, `Height`, `Angle` | 도형의 기본 변환 상태 |
| `HandleCount` | 도형 핸들 수 |
| `Available*` | 중심 이동, 크기 변경, 회전 가능 여부 |
| `BorderGeometry` | Direct2D 외곽선 Geometry |
| `RenderTarget` | Geometry와 도형을 생성할 Direct2D 타깃 |

### 동작

- `Draw(...)`: Direct2D 또는 GDI+로 도형을 그린다.
- `Contains(...)`: 마우스 좌표가 도형 또는 핸들에 포함되는지 검사한다.
- `Transform(...)`: 드래그 입력으로 도형을 변형한다.
- `UpdateShape(...)`: 화면 이동점과 배율을 반영해 핸들과 외곽선을 다시 만든다.
- `GetBound()`: 도형의 외접 영역을 반환한다.

## 4. `cShapeBase`의 책임

`cShapeBase`는 도형별 모양 자체보다 공통 동작을 담당한다.

### 공통 데이터

- 중심점, 너비, 높이, 회전각
- 핸들 위치와 선택된 핸들 인덱스
- 외곽선 `GraphicsPath`와 Direct2D `Geometry`
- 선택/표시 상태
- 최소 너비·높이 제한
- 화면 배율과 이미지 기준 좌표

### 도형별 구현 지점

파생 클래스는 다음 메서드를 구현해 도형의 모양을 정의한다.

- `Initialize()`: 핸들 수와 기능 옵션 초기화
- `CreateHandlePoints()`: 핸들 좌표 생성
- `UpdateBorder(...)`: Direct2D 외곽선 Geometry 생성
- `SetGuidePoints(...)`: 드래그 시작 시 기준값 저장
- `Transform(...)`: 핸들 종류별 크기·중심·회전 계산

즉, 공통 흐름은 기반 클래스가 담당하고, “어떤 점이 어디에 있고 어떻게 변하는가”만 도형 클래스가 담당한다.

## 5. `cTrackers`의 책임

`cTrackers`는 `List<IShape>`를 상속한 도형 컨테이너다.

### 그리기

```text
cCtrDisplayTracker.RenderingTracker()
  → RenderingScreen(false)
  → Tracker.Draw(imagePoint, scale)
  → 각 Shape.Draw(imagePoint, scale)
  → EndRendering()
```

`Draw()`는 컬렉션 순서대로 모든 Shape에 그리기를 위임한다. 뒤에 추가된 도형이 앞쪽 도형처럼 보일 수 있으므로 도형 순서가 겹침 표시 순서에 영향을 준다.

### 선택과 검색

- `SearchShapeHandleIdx(point)`: 보이는 도형 중 핸들 검색
- `SearchShape(point, select)`: 보이는 도형 중 포함된 도형 검색
- 여러 도형이 겹치면 마지막으로 검색된 도형을 반환한다.
- `SelectShape(point)`: 기존 선택을 모두 해제한 뒤 대상 도형을 선택한다.
- `GetSelectedShape()`: 첫 번째 선택 도형 반환

### 변형

```text
마우스 입력
  → SelectShape / SearchShapeHandleIdx
  → TransformTracker(...)
  → 선택 Shape.Transform(...)
  → MoveEvent
  → 컨트롤 Rendering()
```

`TransformTracker()`는 선택된 도형 하나만 변형하고, 변형 후 `MoveEvent`를 발생시킨다.

### 마지막 상태

`Clear()`는 현재 목록을 `mLastTracker`에 복사한 후 비운다. `TurnLastTracker()`는 저장된 목록을 다시 현재 목록으로 되돌린다. 이 기능은 “전체 삭제 후 복구” 용도로 사용된다.

## 6. 좌표계와 배율

Shape는 이미지 기준 좌표를 사용한다. 화면 입력은 컨트롤에서 이미지 좌표로 변환한 뒤 Shape에 전달한다.

- `pPan`: 이미지가 화면에서 이동한 위치
- `pScale`: 이미지 표시 배율
- Shape 내부의 중심·크기·핸들은 이미지 좌표 기준
- `UpdateShape(pPan, pScale)`가 현재 화면 위치에 맞는 핸들과 Geometry를 재생성

따라서 도형의 위치를 직접 화면 픽셀로 저장하지 말고, 이미지 기준 좌표인 `Center`, `Width`, `Height`를 갱신해야 한다.

## 7. Direct2D 리소스 수명

Shape는 `RenderTarget`을 기반으로 `BorderGeometry`, `HandleGeometry`, `CenterMarkGeometry`를 만든다.

RenderTarget이 재생성되면 기존 Geometry는 새 타깃과 호환되지 않을 수 있다. 따라서 다음 순서를 지켜야 한다.

1. 새 `RenderTarget`을 Shape에 설정한다.
2. `UpdateShape(...)`를 호출해 Geometry를 새로 만든다.
3. 이후 `Draw(...)`를 호출한다.

기존 Geometry와 Brush는 더 이상 사용하지 않을 때 Dispose해야 한다. Shape를 제거하거나 RenderTarget을 재생성할 때 Geometry가 오래 살아 있지 않도록 주의한다.

## 8. 새 Shape 추가 절차

1. `cShapeBase` 또는 적절한 중간 기반 클래스 선택
2. `Initialize()`에서 핸들 수와 기능 옵션 설정
3. `CreateHandlePoints()` 구현
4. `UpdateBorder(...)` 구현
5. `SetGuidePoints(...)` 구현
6. `Transform(...)`에서 핸들별 변형 계산
7. 필요하면 `Contains()` 동작을 기반 클래스 규칙에 맞게 조정
8. 컨트롤에서 생성 후 `Tracker.Add(shape)`
9. `shape.RenderTarget` 설정 후 `UpdateShape(imagePoint, scale)` 호출
10. `Rendering()` 호출

## 9. 유지보수 시 주의사항

- `IsVisible == false`인 Shape는 그리기와 마우스 검색에서 제외된다.
- `RenderTarget`이 `null`인 상태에서 Geometry를 만들면 안 된다.
- Shape의 Geometry를 교체할 때 기존 Geometry를 먼저 Dispose해야 한다.
- `cTrackers`를 다른 스레드에서 동시에 수정하지 않는다. UI 입력과 렌더링은 같은 UI 흐름에서 처리하는 것이 안전하다.
- 도형의 속성을 직접 변경한 뒤에는 `UpdateShape(...)`와 `Rendering()`이 필요할 수 있다.
- 컬렉션 순서를 바꾸면 겹친 도형의 선택 우선순위와 화면 표시 순서가 함께 바뀐다.

