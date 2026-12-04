# DrillCat_LSG

# 총잡이 고양이 모작

방치형 슈팅 게임 **총잡이 고양이**를 레퍼런스로 한 Unity 모작 프로젝트입니다.
영웅이 고정형 적(나무 등)을 자동으로 찾아가 사거리 안에 들어오면 화살을 발사하고,
골드로 영웅을 소환/합성/강화하며 환생을 통해 영구 성장하는 구조입니다.

## 개발 환경

| 항목 | 내용 |
|---|---|
| 엔진 | Unity 6 (6000) |
| IDE | Visual Studio 2022 |
| UI | TextMeshPro (TMP) |
| 렌더링 | 2D (Physics 2D, Collider2D / Rigidbody2D) |

## 게임 루프

```mermaid
flowchart TD
    A["적 처치"] --> B["골드 / 경험치 획득"]
    B --> C["골드 강화 · 영웅 소환 · 영웅 합성"]
    C --> D["더 강한 화력으로 더 많은 적 처치"]
    D --> E["환생: 경험치 → 환생 재화, 이번 회차 초기화"]
    E --> F["환생 재화로 영구 공격력 강화"]
    F --> A
```

1. 기본 영웅 1명(1단계 무기)으로 시작합니다.
2. 영웅은 탐지 범위 안의 가장 가까운 적을 쫓아가 사거리 안에서 발사합니다.
3. 적을 처치하면 골드와 경험치를 얻습니다.
4. 골드로 **공격력/공속 강화**, **영웅 소환**을 합니다.
5. 같은 무기를 든 영웅 2명을 **합성**하면 다음 단계 무기를 든 영웅 1명이 됩니다.
6. **환생**하면 이번 회차의 진행(골드, 경험치, 강화 레벨, 영웅)이 초기화되고 경험치의 10%가 환생 재화로 지급됩니다.
7. 환생 재화로 **영구 공격력 강화**를 구매합니다. 이 강화는 환생해도 유지됩니다.

## 핵심 설계 원칙

### 1. 데이터 주도 설계 (ScriptableObject)

무기와 적의 수치는 ScriptableObject로 분리했습니다. 무기마다 다른 것이 수치뿐이므로
무기별 클래스 상속 대신 SO 에셋 복제로 무기를 추가합니다.
필드는 `private [SerializeField]` + 읽기 전용 프로퍼티로 노출해, 런타임에 공유 원본이 수정되지 않게 했습니다.

### 2. 이벤트 버스 + 요청/승인 패턴

UI와 게임 로직은 `EventBus`로만 통신합니다.

```
UI 버튼 → [요청 이벤트] → System (검증 · 비용 차감 · 상태 변경) → [상태 이벤트] → UI 갱신
```

- UI는 **요청만 발행**합니다. 비용 확인과 차감을 건너뛰고 레벨이 오르는 일이 없습니다.
- 이벤트는 `readonly struct`로 정의해 힙 할당을 피합니다.
- 구독은 `OnEnable`, 해지는 `OnDisable`에서 반드시 짝으로 합니다.

### 3. 싱글턴 사용 기준

런타임에 생성되는 오브젝트(`Weapon`, `Enemy`, `Hero`)가 접근해야 하는 클래스는 씬 종속 싱글턴으로 둡니다.
씬에 배치된 UI끼리의 접근은 가능하면 인스펙터 참조를 권장합니다.
`DontDestroyOnLoad`는 쓰지 않아 씬이 끝나면 함께 정리됩니다.

### 4. 책임 분리

| 담당 | 하는 일 |
|---|---|
| `Hero` | 적 탐색, 이동 (공격은 모름) |
| `Weapon` | 쿨타임, 조준, 발사 수, **최종 데미지 계산** |
| `Projectile` | 직진, 적중, 풀 반환 (데미지 계산은 모름) |
| `Enemy` | HP, 방어력, 사망 이벤트 발행 (보상 지급은 모름) |

## 클래스 구성

### 전투

| 스크립트 | 역할 |
|---|---|
| `Hero` | 탐지 범위(`detectRange`) 안의 가장 가까운 적을 0.2초 간격으로 탐색, 사거리 밖이면 이동, 안이면 `Weapon.TryFire` 호출 |
| `Weapon` | 회전하는 피봇에 부착. 타겟 조준, 쿨타임, 다발 발사(각도 퍼짐), 최종 데미지 계산 |
| `WeaponDataSO` | 무기 원본 수치 (아래 데이터 참고) |
| `Projectile` | 발사 방향으로 직진하는 화살. `IDamageable`에 데미지 전달 후 풀 반환 |
| `ProjectilePool` | 프리팹별 `ObjectPool` 관리. 처음 접근 시 자동 생성, `Prewarm`/`Clear` 지원 |
| `Enemy` | `IDamageable` 구현. 방어력 적용, 사망 시 `EnemyDiedEvent` 발행 후 비활성화 |
| `EnemyDataSO` | 적 HP, 방어력, 보상 |
| `StageEnemyManager` | 활성 적 목록(`ActiveEnemies`) 관리, 전멸 시 `AllEnemiesClearedEvent` 발행 |
| `IDamageable` | `TakeDamage(float)` 인터페이스. 화살이 적 클래스에 의존하지 않게 함 |

### 성장 / 재화

| 스크립트 | 역할 |
|---|---|
| `CurrencyManager` | 골드, 경험치, 환생 재화 보유. `TrySpend` / `TrySpendRebirthPoints`, 적 처치 보상 지급 |
| `UpgradeSystem` | 골드 강화(공격/공속) 레벨, 영구 공격력 강화 레벨 관리 |
| `HeroRoster` | 영웅 소환, 합성, 환생 시 초기화. 영웅 무게중심 조회 |
| `RebirthSystem` | 환생 요청 검증, 보상 지급, `RebirthPerformedEvent` 발행 |

### UI / 카메라

| 스크립트 | 역할 |
|---|---|
| `UpgradeUI` | 공격/공속/영구 강화 버튼, 레벨·비용 표시, 골드/환생 재화 부족 시 버튼 비활성화 |
| `HeroUI` | 소환 버튼(비용 표시), 합성 버튼(합성 가능한 영웅이 있을 때만 활성화) |
| `CurrencyUI` | 골드, 경험치 표시 |
| `RebirthUI` | 환생 버튼, 예상 보상 미리보기, 보유 환생 재화, 확인 팝업 |
| `HeroCameraFollow` | 모든 영웅의 무게중심을 `SmoothDamp`로 추적, 이동 범위 제한 옵션 |

### 인프라

| 스크립트 | 역할 |
|---|---|
| `EventBus` | 타입별 구독 관리. 강한 참조, 발행 시 스냅샷 복사, 구독자 예외 격리, 파괴된 오브젝트 콜백 제거 |
| `GameEvents` | 이벤트 구조체 모음 |

## 데이터 명세

### WeaponDataSO

| 필드 | 설명 |
|---|---|
| `Id`, `DisplayName`, `Icon` | 식별 / 표시 정보 |
| `BaseAttack` | 기본 공격력 |
| `AttackSpeed` | 초당 발사 횟수 |
| `AttackRange` | 사거리 |
| `ProjectileCount` | 한 번에 발사하는 화살 수 (1발 / 2발 / 3발) |
| `SpreadAngle` | 다발일 때 화살 사이 각도 |
| `ProjectilePrefab` | 화살 프리팹 |
| `Grade` | 무기 단계 |
| `NextWeapon` | 합성 결과 무기 (최종 단계는 비움) |

무기를 추가할 때는 SO 에셋을 복제해 수치를 바꾸고, `NextWeapon`으로 단계를 이어 줍니다.

### EnemyDataSO

| 필드 | 설명 |
|---|---|
| `Id`, `DisplayName` | 식별 / 표시 정보 |
| `BaseHp`, `Defense` | 체력, 방어력 |
| `RewardGold`, `RewardExp` | 처치 보상 |

## 핵심 공식

| 항목 | 공식 |
|---|---|
| 최종 데미지 | `무기 BaseAttack × (1 + 공격 레벨 / 5) × 영구 배율` |
| 영구 배율 | `1 + 영구 레벨 × 레벨당 보너스(기본 0.1)` |
| 최종 공속 | `무기 AttackSpeed × (1 + 공속 레벨 / 5)` (발사 간격 = 1 / 공속) |
| 적이 받는 데미지 | `데미지 × 100 / (100 + 방어력)` |
| 강화 비용 | `기본값 × 증가율^레벨` (공격 10 / 공속 15 / 영구 10, 증가율 1.15 / 1.15 / 1.2) |
| 소환 비용 | `기본값(50) × 1.1^소환 횟수` |
| 환생 보상 | `floor(경험치 × rewardPerExp)` (10% 지급 = `rewardPerExp 0.1`) |

## 환생 시 초기화 범위

| 항목 | 환생 시 |
|---|---|
| 골드 | 초기화 |
| 경험치 | 환생 재화로 전환 후 초기화 |
| 골드 강화 레벨 (공격/공속) | 초기화 |
| 필드 영웅 / 합성 결과 | 전부 제거 후 1단계 영웅 1명 재소환 |
| 소환 비용 | 초기화 |
| **환생 재화** | **유지** |
| **영구 공격력 강화** | **유지** |

초기화는 `RebirthSystem`이 한 번에 처리하지 않고, `RebirthPerformedEvent`를 받은 각 시스템이 **스스로** 수행합니다.

## 주요 이벤트

| 이벤트 | 발행 | 구독 |
|---|---|---|
| `EnemyDiedEvent` | `Enemy` | `CurrencyManager`, `StageEnemyManager` |
| `AllEnemiesClearedEvent` | `StageEnemyManager` | (확장용) |
| `AttackUpgradeRequestedEvent` / `SpeedUpgradeRequestedEvent` | `UpgradeUI` | `UpgradeSystem` |
| `PermanentAttackUpgradeRequestedEvent` | `UpgradeUI` | `UpgradeSystem` |
| `UpgradeStateChangedEvent` / `PermanentUpgradeStateChangedEvent` | `UpgradeSystem` | `UpgradeUI` |
| `SummonHeroRequestedEvent` / `MergeHeroRequestedEvent` | `HeroUI` | `HeroRoster` |
| `HeroRosterChangedEvent` | `HeroRoster` | `HeroUI` |
| `GoldChangedEvent` / `ExpChangedEvent` | `CurrencyManager` | `CurrencyUI`, `UpgradeUI`, `HeroUI`, `RebirthUI` |
| `RebirthPointsChangedEvent` | `CurrencyManager` | `RebirthUI`, `UpgradeUI` |
| `RebirthRequestedEvent` | `RebirthUI` | `RebirthSystem` |
| `RebirthPerformedEvent` | `RebirthSystem` | `UpgradeSystem`, `HeroRoster` |

## 씬 / 프리팹 설정 체크리스트

### 씬에 직접 배치해야 하는 오브젝트

자동 생성되지 않으므로 없으면 해당 기능이 조용히 동작하지 않습니다.

- [ ] `CurrencyManager` (없으면 처치 보상이 지급되지 않음)
- [ ] `UpgradeSystem`
- [ ] `HeroRoster` (영웅 프리팹, 시작 무기 연결)
- [ ] `RebirthSystem`
- [ ] UI: `UpgradeUI`, `HeroUI`, `CurrencyUI`, `RebirthUI`
- [ ] `HeroCameraFollow` (메인 카메라에 부착, `MainCamera` 태그 필요)

`ProjectilePool`, `StageEnemyManager`는 처음 접근할 때 자동 생성됩니다.

### 영웅 프리팹

```
Hero (Hero 스크립트)
└─ WeaponPivot (Weapon 스크립트, 이 오브젝트가 회전)
   ├─ 무기 스프라이트
   └─ FirePoint (빈 오브젝트, 화살이 나가는 위치)
```

- `Hero`의 `Weapon` 슬롯에 `WeaponPivot` 연결
- `Weapon`의 `Data`는 **비워 둡니다.** `HeroRoster`가 소환 직후 장착합니다.

### 화살 프리팹

| 컴포넌트 | 설정 |
|---|---|
| `Projectile` | `speed`, `lifeTime` |
| `Rigidbody2D` | Body Type **Kinematic**, Simulated 체크 |
| `Collider2D` (루트) | **Is Trigger** 체크 |
| 스프라이트 (자식) | 스프라이트가 대각선이면 자식의 Rotation Z를 보정해 +X 방향으로 맞춤 |

### 적

- `Enemy` 스크립트와 `Collider2D`가 **같은 오브젝트**에 있어야 합니다.
- `Enemy`의 `Data`에 `EnemyDataSO` 연결 (비어 있으면 HP 0으로 간주되어 타겟에서 제외됨)

## 트러블슈팅

| 증상 | 원인 / 해결 |
|---|---|
| `OnTriggerEnter2D`가 호출되지 않음 | 3D `Box Collider` 사용 여부 확인(반드시 `Collider2D`), 화살의 `Rigidbody2D` 누락, Physics 2D 레이어 충돌 매트릭스 확인 |
| 영웅이 가만히 있음 | `Hero`의 `Weapon` 슬롯이 비어 있음, 적의 `Data` 미연결(HP 0), 적이 `detectRange` 밖 |
| 적이 0명으로 탐색됨 | `Enemy` 스크립트가 최신 버전이 아님(`OnEnable` 등록 없음), 적 오브젝트 비활성 |
| 처치 보상이 안 들어옴 | 씬에 `CurrencyManager`가 없음 |
| 화살이 발사되지 않음 | 무기 SO의 `ProjectilePrefab` 비어 있음, `Weapon.Data` 비어 있음 |
| 합성 버튼이 계속 비활성 | 같은 무기를 든 영웅이 2명 미만, 무기 SO의 `NextWeapon` 미연결(최종 단계), `Grade` 필드 누락 |
| 환생 버튼이 계속 비활성 | `RebirthSystem`이 씬에 없음, 경험치 0, 10% 반올림으로 보상이 0 (경험치 10 미만) |
| 인스펙터 값을 바꿨는데 반영 안 됨 | 이미 씬에 붙은 컴포넌트는 코드 기본값보다 **인스펙터에 저장된 값**이 우선 |
| `GoldChangedEvent` 중복 정의 컴파일 에러 | `CurrencyManager.cs`와 `GameEvents.cs` 중 한 곳에만 정의 |
| Unity에서 스크립트를 열 때마다 VS 새 창 | External Tools 설정, Visual Studio Editor 패키지, `.sln` 재생성 |

## 설계 변경 히스토리

| 변경 | 이유 |
|---|---|
| `Unit` 상속 제거 | 영웅과 적을 독립 클래스로. 공통 기능은 `IDamageable`로 해결 |
| `HeroDataSO` 제거, 하드코딩 | 영웅 수치가 무기 중심이라 별도 데이터가 불필요 |
| 무기 클래스 상속 → SO 데이터 | 무기 간 차이가 수치뿐이라 에셋 복제로 충분 |
| 추적형 투사체 → 직선 투사체 | 적이 고정형이라 추적이 불필요, 다발 퍼짐 연출 가능 |
| `Instantiate` → 오브젝트 풀링 (화살) | 초당 수십 발 생성으로 인한 GC 스파이크 방지 |
| 풀을 `Weapon`에 합치는 안 → `ProjectilePool` 분리 | 영웅/무기가 늘어도 같은 화살 프리팹의 풀 공유 |
| `WeakReference` 이벤트 버스 → 강한 참조 | 델리게이트가 GC에 수거되어 구독이 조용히 끊기는 문제 |
| 무기 인벤토리(장착 방식) → 영웅 로스터(소환/합성) | 레퍼런스가 영웅을 소환하고 합치는 구조 |
| 강화 레벨을 `Weapon` → `UpgradeSystem` | 합성으로 영웅이 사라져도 강화가 유지되고, 새 영웅에도 즉시 적용 |
| `Hero`에서 공격을 `Weapon`으로 분리 | 탐색/이동과 공격/데미지 계산의 책임 분리 |
| 영구 강화를 별도 클래스 → `UpgradeSystem`에 통합 | 규모가 작아 클래스를 나눌 이득이 없고 싱글턴이 늘어남 |
| 스폰 거점 제거 → 카메라 중심 기준 | 영웅이 이동하므로 고정 거점이 의미 없음, 항상 화면 안에 소환 |
| 카메라는 특정 영웅 추적 ✗ → 무게중심 추적 | 합성으로 영웅이 사라져도 카메라가 튀지 않음 |
| 영웅 오브젝트 풀링 ✗ | 생성 빈도가 낮아 이득이 없고 상태 초기화 버그 위험만 늘어남 |

## 알려진 한계 / TODO

- [ ] **저장/불러오기**: 환생 재화, 영구 강화 레벨, 보유 상태가 게임 종료 시 사라짐 (세이브 로드 시스템 부재)
- [ ] **적 스폰 / 스테이지 진행**: 현재는 씬에 고정 배치한 적이 죽으면 비활성화되며, 탐지 범위 내 적이 전부 소멸 시 진행되는 스테이지가 없음
- [ ] **환생 재화 용도 확장**: 현재는 영구 공격력 강화 하나뿐
- [ ] **타겟 분산**: 영웅들이 같은 적에게 몰려 초과 데미지가 낭비될 수 있음
- [ ] **합성 방식 결정**: 버튼 합성 vs 자동 합성 (현재는 버튼을 눌러 직접 합성하는 방식)
- [ ] **공속 상한**: 레벨이 계속 오르면 쿨타임이 프레임보다 짧아질 수 있음
- [ ] **수치 오버플로**: 후반 수치가 `int` 범위를 넘으면 `long` 또는 큰 수 처리 필요
- [ ] **연출**: 데미지 숫자, 피격 이펙트, 골드 획득 연출 (추가 시 화살처럼 풀링 권장)
