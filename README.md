# Hue-Shift
색을 바꿔 싸우는 3인칭 3D 액션 게임

[플레이 영상](링크) · [다운로드 (Windows)](Releases 링크)

## 핵심 기능
| 기능 | 내용 |
|---|---|
| 색 규칙 전투 | 같은 색 적에게만 피해, 다른 색 공격에만 피격 |
| 열쇠 매복 | 열쇠를 먹으면 기둥이 입구를 막고 매복 몹 등장, 구역의 몹을 전부 처치해야 해제 |
| 보스전 | 3페이즈, 스킬 4종 (오브, 대각선 낙하, 지속 장판, 소환), 무력화 → 페이즈 전환 쉴드 |
| 설정 | BGM·SFX 볼륨, 마우스 감도, 전체화면/창모드 (저장 유지) |

## 기술 포인트
| 주제 | 구현 |
|---|---|
| 보스 스킬 구조 | 데이터(ScriptableObject) / 실행(BossSkill) / 판정(프리팹) 3층 분리, 패턴 SO로 순서 지정 |
| 애니메이션 동기화 | 대기 구간은 루프 상태로 처리하고, 코드는 시작·발동·종료 시점에만 애니를 전환 |
| 피해 처리 | `IDamageable.TakeDamage`가 실제 피해 여부를 반환 → 색 불일치·무적 시 이펙트 생략, 무적 중 쉴드 반응 |
| 이펙트 수명 | 생성하는 쪽은 Instantiate만, 수명은 이펙트가 스스로 관리 (파티클 Stop Action / 연출 컴포넌트) |
| 플레이어 이동 | Rigidbody 이동의 경사면 등반·튕김 문제를 확인하고 CharacterController로 전환 |
| 씬 전환 | 로딩 화면 + 화면 페이드와 함께 소리 페이드 (로딩 중 무음 유지) |
| 설정 | 설정값은 전역(static + PlayerPrefs), UI는 각 씬이 보유 → 일시정지 상태와 자연스럽게 동기화 |

## 성능
Development Build 보스전 기준 프레임당 CPU 작업 1~2ms (60fps 유지), 오브젝트 수 일정 유지 (생성·삭제 누수 없음)
(Profiler 스크린샷)

## 크레딧
- BGM: Google Gemini로 생성
- 외부 에셋: 아래 "외부 에셋 설치" 표 참고

## 조작 방법
| 키 | 동작 |
|---|---|
| W A S D | 이동 |
| E | 색 변경 (빨 → 파 → 초) |
| Space | 점프 |
| ESC | 일시정지 / 해제 |
| 마우스 | 시점 회전 |
| 마우스 왼쪽 | 공격 (현재 색의 투사체 발사) |

## 색 규칙
| 상황 | 데미지 조건 |
|---|---|
| 플레이어 → 적 | 같은 색일 때만 |
| 적 → 플레이어 | 다른 색일 때만 |
| 보스 공격 색 | 보스 몸 색을 제외한 2색 중 랜덤 |

## 개발 환경
- Unity 6000.3.18f1 (URP)
- Input System 1.19.0
- AI Navigation 2.0.13
- ProBuilder 6.0.9 (맵 외곽 Boundary 제작)

## 프로젝트 열기 전: 외부 에셋 설치
이 저장소에는 유니티 에셋스토어 에셋이 포함되어 있지 않습니다. (재배포 불가 라이선스)
`Assets/99_Resources/` 폴더는 `.gitignore`로 제외되어 있어, 아래 에셋을 직접 설치해야 모델과 애니메이션이 표시됩니다.

| 용도 | 에셋 | 링크 |
|---|---|---|
| 플레이어 모델·애니메이션 | Battle Wizard Poly Art | https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/battle-wizard-poly-art-128097 |
| 일반몹 - 데몬 (빨강) | [FreeTrail] Fantasy Monster 37 Game Ready Creatures | PixeliusVita | https://assetstore.unity.com/packages/3d/characters/creatures/freetrail-fantasy-monster-37-game-ready-creatures-pixeliusvita-382234 |
| 일반몹 - 해골 (파랑) | Mini Simple Characters | Skeleton | Free Demo | https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/mini-simple-characters-skeleton-free-demo-262897 |
| 보스 모델·애니메이션 | Fire Demon | https://assetstore.unity.com/packages/3d/characters/creatures/fire-demon-43668 |
| 레벨 디자인 (지형·장식) | Inferno World Free - Low Poly 3D Models | https://assetstore.unity.com/packages/3d/environments/fantasy/inferno-world-free-low-poly-3d-models-328402 |
| 몬스터 아우라 이펙트  | Little Enchant Mesh VFX | https://assetstore.unity.com/packages/vfx/particles/little-enchant-mesh-vfx-247587|
| 보스 페이즈 전환 이펙트  | URP/HDRP Shields VFX | https://assetstore.unity.com/packages/vfx/particles/urp-hdrp-shields-vfx-186549 |
| 보스 오브 스킬 시전 이펙트 ㆍ플레이어 컬러 오브  | Stylized Fantasy Orb VFX – URP | https://assetstore.unity.com/packages/vfx/stylized-fantasy-orb-vfx-urp-378756 |



### 설치 방법
1. 프로젝트를 Unity로 엽니다. (이 시점에는 모델이 비어 보이는 것이 정상입니다)
2. `Window > Package Manager > My Assets`에서 위 에셋을 Import 합니다.
3. 임포트된 폴더를 **Unity Project 창에서** `Assets/99_Resources/` 아래로 드래그해 옮깁니다.
   - 탐색기에서 옮기면 참조가 끊어집니다.
   - 옮기지 않으면 `.gitignore`에 걸리지 않아 Git에 수천 개의 파일이 변경으로 표시됩니다.

에셋 파일의 고유 ID(GUID)가 패키지에 포함되어 있어, 임포트만 하면 씬·프리팹·애니메이터의 참조는 자동으로 다시 연결됩니다.

### 에셋 원본에 적용한 설정 (직접 적용 필요)
아래 설정은 `99_Resources` 안에 저장되므로 저장소에 포함되지 않습니다.
게임 실행 전 설정이 맞게 되어있는지 확인해주세요.

**플레이어**

| 대상 | 설정 | 이유 |
|---|---|---|
| 공격 애니메이션 클립 (StandAttack, MoveAttack) | Loop Time **해제** | 공격 1회 재생 |
| 이동 애니메이션 클립 | Loop Time **체크** | 이동 반복 재생 |
| 플레이어 머티리얼 | Emission **체크**, 색 검정 | 피격 시 흰색 번쩍임 (HitFlash) |

**일반몹 (데몬, 해골)**

| 대상 | 설정 | 이유 |
|---|---|---|
| 데몬·해골 머티리얼 | Emission **체크**, 색 검정 | 피격 시 흰색 번쩍임 (HitFlash) |

**보스**

| 대상 | 설정 | 이유 |
|---|---|---|
| Idle 클립 | Animation > Loop Time **체크** | 대기 반복 |
| TakeDamage 클립 | Animation > Loop Time / Loop Pose **둘 다 체크** | 무력화 중 느린 휘청임 반복 |
| CastSpell 클립 | Animation > Clips + :: CastSpell_Start 0–10 / CastSpell_Loop 10-16 (Loop Time·Loop Pose 체크) / CastSpell_End 16-45 | 페이즈 전환: 시작 → 쉴드 유지 동안 반복 → 종료 |
| Die 클립 분할 | Animation > Clips + :: Die_Start 0–9 / Die_Loop 9–24 (Loop Time·Loop Pose 체크) / Stagger 30–42 (Loop Time·Loop Pose 체크) | 사망: 서 있는 구간 → 반복하며 용암으로 가라앉음 / 무력화: 휘청임 반복 |
| FireBreathAttack 클립 | Animation > Clips + :: Breath_Start 0–14 / Breath_Loop 14–27 (Loop Time·Loop Pose 체크) / Breath_End 27-35 | 오브 스킬 시작·반복·끝 |
| CrushAttack 클립 | Animation > Clips + :: Crush_Ready 0–12 / Crush_Hold 12-16 (Loop Time·Loop Pose 체크) / Crush_Clap 16-40 | 지속 장판 준비·대기·발동 |
| MeleeAttack02 클립 | Animation > Clips + :: Swipe_Ready 0-5 / Swipe_Hold 5-7 (Loop Time·Loop Pose 체크) / Swipe_Strike 7-35 | 낙하 스킬 준비·대기·발동 |

### 보스 페이즈 색 텍스처 (저장소에 없음)
보스는 페이즈마다 몸 머티리얼을 Assets/04_Materials/Boss/의 빨강·파랑·초록 머티리얼로 교체합니다. 파랑·초록 텍스처는 에셋 원본 텍스처의 색을 바꾼 변형본이라 재배포할 수 없어 저장소에 포함하지 않았습니다. 텍스처가 없으면 파랑·초록 페이즈에서 보스 머티리얼의 텍스처가 비어 보입니다. 

### Mixamo 애니메이션
일부 애니메이션은 [Mixamo](https://www.mixamo.com)에서 받았습니다. (Adobe 계정 필요, 무료)
Mixamo는 애니메이션별 고정 링크가 없으므로, 아래 이름으로 검색해 다운로드해 주세요.

| 사용처 | Animator 상태 | Mixamo 검색 이름 | In Place |
|---|---|---|---|
| 데몬/해골 | Idle | Breathing Idle | - |
| 데몬/해골 | Chase | Unarmed Run Forward | ✅ 체크 |
| 데몬/해골 | Attack | Standing Melee Attack | - |
| 데몬/해골 | Die | Sword And Shield Death | - |

**다운로드 옵션**

| 항목 | 값 |
|---|---|
| Format | FBX for Unity (.fbx) |
| Skin | Without Skin |
| Frames per Second | 30 |
| In Place | 이동 애니메이션만 체크 (이동은 NavMeshAgent가 하므로 제자리 재생) |

**저장 위치·이름**: `Assets/99_Resources/Mixamo/[몬스터명]/` 아래에 **표의 Animator 상태 이름과 같은 파일명**으로 저장합니다. (예: `Demon/Chase.fbx`)

**임포트 후 설정 (필수)**

| 대상 | 위치 (Inspector) | 설정 | 이유 |
|---|---|---|---|
| 몬스터 모델 FBX | Rig > Animation Type | **Humanoid** | Mixamo 애니메이션을 다른 모델에 입히려면(리타게팅) 양쪽 모두 Humanoid여야 함 |
| Mixamo 애니메이션 FBX 전부 | Rig > Animation Type | **Humanoid** (기본값 Generic에서 변경) | 위와 같음 |
| Mixamo 애니메이션 FBX 전부 | Rig > Avatar Definition | Create From This Model | |
| Idle, Chase 클립 | Animation > Loop Time | **체크** | 반복 재생 |
| Attack, Die 클립 | Animation > Loop Time | **해제** | 1회 재생 |

> 새로 다운로드한 Mixamo 파일은 파일 ID가 달라서, Animator의 각 상태(Idle, Chase, Attack, Die)에
> 클립을 **직접 다시 연결**해야 합니다. 상태 이름과 파일 이름을 같게 저장해 두면 찾기 쉽습니다.