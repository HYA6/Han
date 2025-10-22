# 🇰🇷 Han

## 📌 개요
- **장르**: 힐링형 RPG / 성장형 시뮬레이션  
- **게임 소개**:  
  기억을 잃은 주인공이 조용한 시골 마을에서 다시 삶을 찾아가는 3D 힐링 육성 게임<br/>
  플레이어는 체력을 관리하며 음식을 만들고, 한복을 제작해 입으며, 집을 꾸며 나감<br/>
- **플랫폼**: Unity 3D (PC)  
- **개발 기간**: 2025.09.01 ~ 진행중  
- **개발 인원**: 1인 개발 (기획 · 모델링 · 프로그래밍)  
- **목적**: AI 모델링 에셋 활용, Unity 3D 입문
<br/>

## 🚀 주요 기능
- **플레이어 조작**:  
  마우스 우클릭으로 시점 회전, 스크롤로 줌 인/아웃  
  캐릭터 이동 시 카메라가 따라가며, 움직임에 따라 체력(HP) 감소  
- **제작 시스템**:  
  - 음식, 한복, 집을 각각 해금 조건에 따라 제작 가능  
  - 음식 제작 시 HP가 소모되며, 음식 섭취 시 HP 회복  
  - 한복은 제작 수첩에서 제작 후 옷장에서 갈아입기 가능  
  - 집은 조건 충족 시 즉시 제작  
- **UI 및 인벤토리**:  
  HP바, 인벤토리 슬롯(10칸), 아이템 제작 및 관리  
- **데이터 저장**:  
  게임 종료 후에도 인벤토리, HP, 제작 상태 등은 자동 저장

## 🛠 기술 스택
- **언어**: C#  
- **엔진**: Unity 2022.3 LTS  
- **버전 관리**: Git, GitHub, Unity Cloud  
- **구조**:  
  - **Object-Oriented Design (객체 지향 설계)**  
  - **Singleton 패턴**으로 매니저 관리 (`GameManager`, `InventoryManager`)  
  - **ScriptableObject / Class 기반 Item 구조화**  
  - **씬 구성 분리** (StartScene / MainScene)

## 🏗 구조 및 설계

### 주요 클래스
| 클래스명 | 역할 |
|-----------|-------|
| **GameManager** | HP 관리, 저장/로드 담당 |
| **InventoryManager** | 아이템 추가, 삭제, UI 반영 |
| **Item** | 아이템 데이터 (이름, 타입, 아이콘) |
| **FoodMaker** | 음식 제작 및 HP 소모 처리 |
| **ClothesManager** | 한복 제작 및 착용 관리 |
| **CameraController** | 마우스 회전, 줌 인/아웃 처리 |
| **PlayerController** | 캐릭터 이동 및 체력 연동 |

### 폴더 구조
Assets/<br/>
├── Scripts/<br/>
│ ├── Managers/<br/>
│ │ ├── GameManager.cs<br/>
│ │ ├── InventoryManager.cs<br/>
│ │<br/>
│ ├── Player/<br/>
│ │ ├── PlayerController.cs<br/>
│ │ ├── CameraController.cs<br/>
│ │<br/>
│ ├── Items/<br/>
│ │ ├── Item.cs<br/>
│ │ ├── FoodMaker.cs<br/>
│ │ ├── ClothesManager.cs<br/>
│<br/>
├── Prefabs/<br/>
├── Sprites/<br/>
├── Scenes/<br/>
│ ├── StartScene.unity<br/>
│ ├── MainScene.unity<br/>
├── UI/<br/>
│ ├── Canvas_HUD/<br/>
│ ├── Inventory/<br/>
└── Resources/

### 게임 진행 플로우차트

## 🎥 시연 자료 및 상세 개발 과정
- [개발 과정 (Notion)](https://www.notion.so/2612fce435c780c2a3cef963b598f229?v=2612fce435c781b4b005000c3693aa4c&source=copy_link)

## 📚 학습 포인트
- Unity 3D 환경에서의 오브젝트 배치, Collider 및 Physics 이해
- 마우스 입력 기반 카메라 회전 / 줌 인·아웃 구현
- Singleton, Class 기반 데이터 구조 설계
- AI로 제작한 모델링 리소스를 게임 자산에 통합
