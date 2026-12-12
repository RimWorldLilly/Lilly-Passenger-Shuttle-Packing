# AI 작업 가이드

## 프로젝트
- 모드 이름: Lilly Passenger Shuttle Packing
- PackageId: `lilly.passengershuttlepacking`
- Harmony ID: `lilly.passengershuttlepacking`
- 대상: RimWorld 1.7 / Odyssey
- 현재 버전: 1.1.4

작업 시작 전에 이 문서와 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 모두 읽는다. 공통 빌드·경로·버전·CHANGELOG 규칙은 베이스 README를 따른다.

## 기능 범위
이 모드는 여객 왕복선 적재창에 두 개의 선택 버튼만 추가한다.

1. **모든 물품 최대치**: `ThingCategory.Pawn`이 아닌 `TransferableOneWay` 항목에 `GetMaximumToTransfer()`를 적용한다.
2. **사람·동물 최대치**: `ThingCategory.Pawn`인 항목에만 같은 최대 수량 설정을 적용한다. 사람, 동물, 메카노이드 등 Pawn 범주가 모두 포함된다.

## 구현
- `Source/Patches/DialogLoadTransportersPatch.cs`
  - `Dialog_LoadTransporters.DoBottomButtons(Rect)`의 Harmony Postfix에서 버튼을 그린다.
  - 실제 여객 왕복선인지 `CompShuttle` 컴포넌트로 확인한다. 일반 수송 포드의 적재창에는 버튼을 표시하지 않는다.
  - 바닐라 초기화 버튼과 적재 버튼 사이의 빈 공간을 사용하며, 창 너비가 부족하면 버튼을 표시하지 않아 바닐라 버튼과 겹치지 않게 한다.
  - 선택 수량 변경 후 비공개 `CountToTransferChanged()`를 호출해 적재량·질량 등 캐시를 갱신한다.
- `Source/Mod.cs`: Harmony 초기화.
- 번역: `Languages/Korean/Keyed/`, `Languages/English/Keyed/`.

## 유지 및 제외 원칙
- 바닐라 초기화, 적재, 취소 동작을 대체하거나 제거하지 않는다.
- 두 선택 버튼은 각자 지정된 범주만 변경한다.
- Ancient Hatch Packing 모드에 의존하거나 해당 모드를 수정하지 않는다.
- 고대 저장고, 수송 포드, 기타 운송 창에는 기능을 추가하지 않는다.
- 자동 적재, 자동 출발, 적재 규칙 저장 등 별도 기능을 추가하지 않는다.

## API 참고
- RimWorldLib의 `Assembly-CSharp/RimWorld/Dialog_LoadTransporters.cs`에서 1.7 구현을 확인한다.
- `Dialog_LoadTransporters`의 `transferables`와 `CountToTransferChanged()`는 비공개 멤버이므로 Harmony AccessTools를 통해 접근한다.
- 실제 빌드 및 인게임 테스트 여부를 확인하지 않고 성공했다고 보고하지 않는다.
