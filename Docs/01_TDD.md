# Tanrının Eli — Teknik Tasarım Dokümanı (TDD)

| Alan | Değer |
| :--- | :--- |
| **Proje Adı** | Tanrının Eli (`Tanrinin_Eli`) |
| **Doküman Sürümü** | v1.0 (Hafta 1 — Temel Teknik Mimari) |
| **Tür & Perspektif** | 2D Top-Down Action RPG (Yukarıdan/İzometrik Bakış, Yerçekimsiz 8 Yönlü Hareket) |
| **Oyun Motoru** | Unity 6 (`6000.6.12f1`) |
| **Render Pipeline** | Universal Render Pipeline (URP) 2D (`17.6.0`) |
| **Girdi Sistemi** | Unity Input System (`1.20.1`) — `InputSystem_Actions.inputactions` |
| **Dil & Test Çatısı** | C# (.NET Standard 2.1 / Unity 6), Unity Test Framework (`1.8.0`, NUnit EditMode) |
| **Sürüm Kontrol** | Git + Git LFS (`main` / `dev` / `feature/*`) |

---

## 1. Amaç ve Mühendislik Kapsamı

Bu Teknik Tasarım Dokümanı (TDD), **Tanrının Eli** projesinin 4 haftalık üretim planındaki **1. Alan (Temel Teknik Mimari)** çıktısıdır. Amaç; prototip ve içerik üretimi başlamadan önce klasör ağacını, C# assembly sınırlarını, mimari desenleri (**Event Bus**, **ScriptableObject**, **FSM**), kayıt (**Save/Load**) mimarisini ve **Git/Unity sahne kurallarını** kesinleştirerek ilerleyen haftalarda yeniden yazım (refactor) maliyetini ortadan kaldırmaktır.

Bu doküman, 2. alandaki [02_FSM_Enemy.md](02_FSM_Enemy.md) ve [03_ERD_Inventory_Quest.md](03_ERD_Inventory_Quest.md) dokümanlarıyla birebir eşleşir ve 3. haftadaki Level Design Document (LDD) için ölçülü hareket/algı/menzil parametrelerini tanımlar.

---

## 2. Teknoloji Yığını ve Motor Ayarları

### 2.1. Unity Paketleri (`Packages/manifest.json`)
- **2D Özellik Paketi:** `com.unity.feature.2d` (`2.0.2`) — Tilemap, Sprite, 2D Animation, 2D Physics.
- **Render:** `com.unity.render-pipelines.universal` (`17.6.0`) — `Renderer2D.asset` + 2D Işıklandırma.
- **Girdi:** `com.unity.inputsystem` (`1.20.1`) — `InputSystem_Actions.inputactions` (`Player` ve `UI` Action Map'leri).
- **Arayüz:** `com.unity.ugui` (`2.6.0`).
- **Test:** `com.unity.test-framework` (`1.8.0`) — EditMode birim testleri.

### 2.2. Top-Down 2D Fizik ve Sahne Ayarları
Proje **2D Top-Down Action RPG** olduğundan tüm fizik ve çarpışma kuralları yerçekimsiz düzlem üzerine kurulur:

| Ayar | Değer | Gerekçe |
| :--- | :--- | :--- |
| `Physics2D.gravity` | `(0, 0)` | Top-down düzlemde düşme kuvveti yoktur. |
| Karakter `Rigidbody2D.bodyType` | `Dynamic` | Engel çarpışmalarının fizik motorunca çözülmesi. |
| Karakter `Rigidbody2D.gravityScale` | `0` | Global ayar değişse bile güvenli çalışma. |
| Karakter `Rigidbody2D.constraints` | `FreezeRotation` (Z) | Çarpışmada sprite dönmesini engeller. |
| Karakter `Rigidbody2D.interpolation` | `Interpolate` | `FixedUpdate` hareketinin kamerada pürüzsüz görünmesi. |
| `EditorSettings.m_SerializationMode` | `2` (`Force Text`) | Tüm sahne, prefab ve asset dosyaları Git diff/merge uyumlu YAML formatında saklanır. |
| Hız API'si | `Rigidbody2D.linearVelocity` | Unity 6 standart API'si (`velocity` obsolete uyarısı üretmez). |
| Nesne Kimlik API'si | `Object.GetEntityId()` | Unity 6.6 (`6000.6`) zorunlu API'si (`GetInstanceID()` kaldırıldı). |

### 2.3. Layer, Tag ve Sorting Layer Standartları

**Physics Layers (`ProjectSettings/TagManager.asset`):**

| Layer Index | Layer Adı | Kullanım |
| :---: | :--- | :--- |
| `0` | `Default` | Genel sahne nesneleri |
| `6` | `Player` | Oyuncu gövde collider'ı |
| `7` | `Enemy` | Düşman gövde collider'ı |
| `8` | `Obstacle` | Duvarlar, kayalar, çadır/çit engelleri (Line-of-Sight kesici) |
| `9` | `Interactable` | Toplanabilir eşya, NPC, görev tetikleyicileri |
| `10` | `Hitbox` | Saldırı etki alanları (Trigger) |
| `11` | `Hurtbox` | Hasar alabilir alanlar (Trigger) |

**Sorting Layers (Render Sırası — Aşağıdan Yukarıya):**
1. `Default`
2. `Ground` — Bozkır zemini, yollar, su ve temel tilemap katmanı
3. `Props` — Otlar, taşlar, izler, yerdeki eşyalar
4. `Entities` — Oyuncu, düşmanlar, NPC'ler, dikey engeller (Y eksenine göre dinamik sıralama: *Custom Axis `(0, 1, 0)`*)
5. `VFX` — Kılıç savurma izleri, toz, darbe efektleri
6. `UI` — Dünya içi can barları ve ekran arayüzü

---

## 3. Klasör Ağacı ve İsimlendirme Standartları

Projedeki tüm özel içerikler `Assets/_Project/` altında izole edilir; üçüncü parti paketler veya Unity varsayılan ayarları `_Project` dışındaki kök klasörlerde kalır.

```text
Tanrinin_Eli/
├── Docs/                                   # Tüm tasarım ve mimari dokümanları (Git ile takip edilir)
│   ├── 01_TDD.md                           # Teknik Tasarım Dokümanı (Bu dosya)
│   ├── 02_FSM_Enemy.md                     # Düşman FSM Diyagramı ve Geçiş Tablosu
│   └── 03_ERD_Inventory_Quest.md           # Envanter & Görev ERD ve Veri Sözlüğü
├── Assets/
│   ├── InputSystem_Actions.inputactions    # Proje girdi haritası
│   ├── Settings/                           # URP 2D render ayarları
│   └── _Project/                           # Proje ana kökü
│       ├── Art/
│       │   ├── Characters/                 # Oyuncu & düşman sprite/animasyonları
│       │   ├── Environment/                # Bozkır tilemap ve çevre öğeleri
│       │   ├── UI/                         # İkonlar, çerçeveler, HUD görselleri
│       │   └── VFX/                        # Efekt dokuları ve materyalleri
│       ├── Audio/
│       │   ├── Music/                      # Bozkır ambient ve savaş müzikleri
│       │   └── SFX/                        # Saldırı, darbe, adım, UI sesleri
│       ├── Prefabs/
│       │   ├── Characters/                 # P_Player.prefab
│       │   ├── Enemies/                    # P_Enemy_SteppeRaider.prefab, P_Enemy_SteppeWolf.prefab
│       │   ├── Interactables/              # P_LootPickup.prefab, P_QuestTrigger.prefab
│       │   ├── Systems/                    # P_GameSystems.prefab
│       │   └── UI/                         # P_HUD.prefab, P_InventoryPanel.prefab
│       ├── Scenes/
│       │   ├── Boot/                       # SCN_Boot.unity
│       │   ├── Levels/                     # SCN_Lvl01_SteppeOutpost.unity (Hafta 3–4)
│       │   └── Sandbox/                    # SCN_Steppe_Sandbox.unity (Prototip/Test)
│       ├── ScriptableObjects/
│       │   ├── Config/                     # SO_PlayerStats_Default.asset, SO_Enemy_*.asset
│       │   ├── Events/                     # EVT_OnPlayerDied.asset vb.
│       │   ├── Items/                      # SO_Item_*.asset
│       │   ├── Loot/                       # SO_Loot_*.asset
│       │   └── Quests/                     # SO_Quest_*.asset
│       └── Scripts/
│           ├── Core/                       # TanrininEli.Core.asmdef
│           │   ├── Events/                 # EventBus, GameEvents, EventChannelSO'lar
│           │   ├── FSM/                    # IState, StateMachine
│           │   ├── Health/                 # IDamageable, DamageInfo, HealthComponent
│           │   └── Identifiers/            # IIdentifiable, CanonicalIdValidator
│           ├── Player/                     # TanrininEli.Player.asmdef
│           │   └── Data/                   # PlayerStatsSO
│           ├── Enemy/                      # TanrininEli.Enemy.asmdef
│           │   ├── Data/                   # EnemyConfigSO, LootTableSO
│           │   └── States/                 # Patrol, Chase, Attack, Dead
│           ├── Inventory/                  # TanrininEli.Inventory.asmdef
│           │   └── Data/                   # ItemDataSO, ItemDatabaseSO, Enum'lar
│           ├── Quests/                     # TanrininEli.Quests.asmdef
│           │   └── Data/                   # QuestDataSO, QuestDatabaseSO, Enum'lar
│           ├── Save/                       # TanrininEli.Save.asmdef
│           └── Tests/
│               └── EditMode/               # TanrininEli.Tests.EditMode.asmdef
```

### 3.1. Dosya ve Varlık İsimlendirme Kuralları

| Varlık Türü | Önek / Kural | Örnek |
| :--- | :--- | :--- |
| C# Script | `PascalCase.cs` (sınıf adıyla birebir aynı) | `EnemyController.cs`, `InventoryService.cs` |
| Interface | `I` + `PascalCase` | `IState`, `IDamageable`, `IIdentifiable` |
| ScriptableObject Sınıfı | `...SO.cs` | `ItemDataSO.cs`, `EnemyConfigSO.cs` |
| ScriptableObject Asset | `SO_<Kategori>_<Ad>.asset` | `SO_Item_WolfPelt.asset`, `SO_Enemy_SteppeRaider.asset` |
| Event Channel Asset | `EVT_<OlayAdi>.asset` | `EVT_PlayerDamaged.asset` |
| Prefab | `P_<Kategori>_<Ad>.prefab` | `P_Enemy_SteppeRaider.prefab` |
| Sahne | `SCN_<Tip>_<Ad>.unity` | `SCN_Lvl01_SteppeOutpost.unity` |
| Canonical Veri ID'si | `snake_case` + tip öneki | `item_mat_wolf_pelt`, `quest_ch1_clear_wolves`, `enemy_steppe_raider` |

> **Not:** Mevcut kök `Assets/Steppe_Sandbox.unity` sahnesi geçici sandbox olarak bırakılmıştır; sahne içeriği eklendikçe `Assets/_Project/Scenes/Sandbox/` altına taşınarak standart hale getirilecektir.

---

## 4. Sistem Mimarisi ve Assembly Bağımlılık Grafiği

Kod tabanı, derleme sürelerini kısaltmak ve modüller arası döngüsel bağımlılığı (circular dependency) derleme zamanında yasaklamak için **Assembly Definition (`.asmdef`)** sınırlarına bölünmüştür.

```mermaid
graph TD
    Core["TanrininEli.Core<br/>(EventBus, FSM, Health, IDs)"]
    InputSys["Unity.InputSystem"]
    Player["TanrininEli.Player<br/>(InputReader, Motor2D, Combat, PlayerStatsSO)"]
    Inventory["TanrininEli.Inventory<br/>(ItemDataSO, ItemDatabaseSO, InventoryService)"]
    Enemy["TanrininEli.Enemy<br/>(EnemyConfigSO, LootTableSO, Sensor2D, FSM States)"]
    Quests["TanrininEli.Quests<br/>(QuestDataSO, QuestDatabaseSO, QuestService)"]
    Save["TanrininEli.Save<br/>(SaveDataModels, JsonFileSaveStorage, SaveSystem)"]
    Tests["TanrininEli.Tests.EditMode<br/>(NUnit Birim Testleri)"]

    Player --> Core
    Player --> InputSys
    Inventory --> Core
    Enemy --> Core
    Enemy --> Inventory
    Quests --> Core
    Quests --> Inventory
    Save --> Core
    Save --> Inventory
    Save --> Quests

    Tests --> Core
    Tests --> Player
    Tests --> Enemy
    Tests --> Inventory
    Tests --> Quests
    Tests --> Save
```

### Temel Mimari Kurallar
1. **Döngüsel Bağımlılık Yasaktır:** Örneğin `Enemy` modülü `Quests` veya `Player` modülünü **hiçbir şekilde** referans almaz.
2. **Domain Logic — MonoBehaviour Ayrımı:** `StateMachine`, `InventoryService`, `QuestService` ve `SaveSystem` saf C# sınıfları olarak tasarlanmıştır. Böylece Unity sahnesi açmadan milisaniyeler içinde EditMode testleri çalıştırılabilir.
3. **Arayüz Üzerinden Etkileşim:** Saldırı ve hasar akışı `IDamageable` arayüzü ile yapılır; oyuncu `EnemyController` sınıfını tanımaz, düşman da `PlayerCombat` sınıfını tanımaz.

---

## 5. Mimari Desenler

### 5.1. Çift Katmanlı Event Mimarisi (C# Event Bus + ScriptableObject Event Channels)

Sistemler arası gevşek bağlı (decoupled) iletişim iki tamamlayıcı araçla sağlanır:

1. **Tip-Güvenli C# `EventBus` (`TanrininEli.Core.Events.EventBus`)**
   - Kod-içi sistem haberleşmesi içindir (`Enemy` -> `Quests`, `Inventory` -> `Quests`, `SaveSystem` -> `UI`).
   - Olaylar `IGameEvent` uygulayan `readonly struct` tipleridir (sıfır heap allocation, immutable veri).
   - `EventBus.Global` oyun içi paylaşımlı kanalı sağlar; testlerde izole `new EventBus()` örneği kullanılabilir.
   - `Subscribe<T>(Action<T>)` metodu `EventSubscription` (`IDisposable`) döndürür; `OnDisable` / `Dispose` içinde abonelikten çıkış güvenlidir.
2. **ScriptableObject Event Channels (`VoidEventChannelSO`, `IntEventChannelSO`, `StringEventChannelSO`)**
   - Tasarımcı ve UI/SFX/VFX bağlantıları içindir. Sahne nesneleri birbirine doğrudan referans vermeden aynı `EVT_*.asset` kanalına abone olur.

```mermaid
sequenceDiagram
    participant P as PlayerCombat
    participant E as EnemyController
    participant Bus as EventBus
    participant Inv as InventoryService
    participant Q as QuestService

    P->>E: TakeDamage(DamageInfo)
    E->>E: HP <= 0 -> FSM: Dead
    E->>Bus: Publish(EnemyKilledEvent)
    Bus-->>Q: OnEnemyKilled(enemy_steppe_wolf)
    Q->>Q: Kill hedefi +1 & durum kontrolü
    Q->>Bus: Publish(QuestProgressUpdatedEvent)
    E->>Inv: (LootDropper / Pickup) AddItem(item_mat_wolf_pelt, 1)
    Inv->>Bus: Publish(ItemCollectedEvent)
    Bus-->>Q: OnItemCollected(item_mat_wolf_pelt)
    Q->>Bus: Publish(QuestReadyToTurnInEvent)
```

### 5.2. ScriptableObject Veri Odaklı Mimari (Data-Driven Design)
- Tüm statik tasarım parametreleri (`PlayerStatsSO`, `EnemyConfigSO`, `ItemDataSO`, `LootTableSO`, `QuestDataSO`) `ScriptableObject` olarak tanımlanır.
- Çalışma zamanında **ScriptableObject alanları asla mutasyona uğratılmaz**. Dinamik durumlar (`HealthComponent`, `InventorySlot`, `QuestInstance`, `ObjectiveProgress`) ayrı çalışma zamanı nesnelerinde tutulur.
- Tüm referans verileri `IIdentifiable` sözleşmesini uygular ve `CanonicalIdValidator` ile `OnValidate()` aşamasında biçim doğrulamasından geçer.

### 5.3. Sonlu Durum Makinesi (FSM)
- `TanrininEli.Core.FSM.StateMachine`, `IState` uygulayan durumları yönetir (`OnEnter`, `OnTick`, `OnFixedTick`, `OnExit`).
- Düşman yapay zekâsı `IEnemyContext` üzerinden soyutlanmıştır; somut durumlar (`EnemyPatrolState`, `EnemyChaseState`, `EnemyAttackState`, `EnemyDeadState`) ayrı sınıflarda izole edilir. Detaylı diyagram ve geçiş matrisi [02_FSM_Enemy.md](02_FSM_Enemy.md) belgesindedir.

---

## 6. Kayıt (Save / Load) Sistemi Mimarisi

Kayıt sistemi JSON tabanlı, sürüm kontrollü (**schema-versioned**) ve **ID merkezli** çalışır.

### 6.1. Temel Kurallar
1. **Unity Object Referansı Serileştirilmez:** `Sprite`, `GameObject`, `ScriptableObject` referansları kayıt dosyasına yazılmaz. Yalnızca kanonik string ID'ler (`item_id`, `quest_id`, `objective_id`) ve ilkel değerler (`int`, `float`, `string`, `bool`) kaydedilir.
2. **Sürüm Yönetimi (`schemaVersion`):** Her kayıt dosyası `schemaVersion = 1` alanıyla başlar; ileride şema değiştiğinde migrasyon adımı eklenebilir.
3. **Atomik Yazma ve Yedekleme (`JsonFileSaveStorage`):**
   - Veri önce `slot_<N>.json.tmp` dosyasına yazılır.
   - Mevcut `slot_<N>.json` varsa `slot_<N>.json.bak` olarak yedeklenir.
   - `.tmp` dosyası hedef `.json` ile değiştirilir. Elektrik kesintisi veya çökme anında kayıt dosyasının yarım kalıp bozulması önlenir.
4. **Kayıt Konumu:** `Application.persistentDataPath/Saves/slot_<slotId>.json`.

### 6.2. Örnek JSON Şeması (`SaveProfileData`)
```json
{
  "schemaVersion": 1,
  "slotId": 1,
  "savedAtUtc": "2026-12-20T18:55:00Z",
  "sceneName": "SCN_Lvl01_SteppeOutpost",
  "player": {
    "posX": 12.5,
    "posY": -4.2,
    "currentHp": 85.0,
    "maxHp": 100.0,
    "xp": 150,
    "gold": 40
  },
  "inventory": {
    "capacity": 24,
    "slots": [
      { "slotIndex": 0, "itemId": "item_mat_wolf_pelt", "quantity": 3 },
      { "slotIndex": 1, "itemId": "item_cons_kumis_flask", "quantity": 2 }
    ]
  },
  "quests": {
    "entries": [
      {
        "questId": "quest_ch1_clear_wolves",
        "status": 1,
        "acceptedAtUtc": "2026-12-20T18:40:00Z",
        "objectives": [
          { "objectiveId": "obj_clear_wolves_01", "currentCount": 2 }
        ]
      }
    ]
  }
}
```

---

## 7. Git, Branching ve Unity Sahne Kuralları

### 7.1. Branch Stratejisi
- **`main`**: Yalnızca test edilmiş, derlenen sprint teslim sürümleri (doğrudan commit yasaktır).
- **`dev`**: Aktif entegrasyon dalı; tüm özellik dalları PR/merge ile buraya birleşir.
- **`feature/<alan>-<kisa-ad>`**: Yeni sistem/içerik geliştirme (örn. `feature/enemy-fsm`, `feature/lvl01-greybox`).
- **`fix/<kisa-ad>`**: Hata düzeltmeleri (örn. `fix/inventory-stack-overflow`).
- **`docs/<kisa-ad>`**: TDD, FSM/ERD, LDD dokümantasyon güncellemeleri.

### 7.2. Unity Sahne Çakışma Önleme Kuralları
Unity `.unity` ve `.prefab` dosyaları YAML tabanlı olsa da eşzamanlı düzenlemelerde manuel merge hatalarına açıktır. Bu nedenle aşağıdaki kurallar zorunludur:

1. **Tek Sahip (Scene Lock) Kuralı:** Bir sahne (`SCN_Lvl01_*.unity` vb.) üzerinde aynı anda yalnızca **1 geliştirici** değişiklik yapar. Sahneyi düzenlemeye başlamadan önce ekip kanalında sahne sahiplenilir ve iş bitince `dev` dalına merge edilir.
2. **Prefab-First Çalışma:** Karakter, düşman, etkileşimli nesne ve UI değişiklikleri sahne içinde değil ilgili `Assets/_Project/Prefabs/*.prefab` dosyasında yapılır. Böylece birden fazla kişi aynı sahneye dokunmadan paralel çalışabilir.
3. **Kişisel Sandbox İzolasyonu:** Deneme sahneleri `Assets/_Project/Scenes/Sandbox/` altında tutulur ve ana oynanabilir sahnelere gereksiz değişiklik yansıtılmaz.
4. **`.meta` Dosyası Kuralı:** Yeni eklenen veya taşınan her dosya/klasörün `.meta` dosyası aynı commit içinde gönderilir. Unity dışından dosya taşımak yasaktır (GUID kopması yaşanır); taşıma işlemleri Unity Editor içinden veya `.meta` eşleniğiyle birlikte yapılır.
5. **Force Text & Git LFS:**
   - `ProjectSettings/EditorSettings.asset` -> `m_SerializationMode: 2` (`Force Text`) değiştirilmez.
   - `.gitattributes` üzerinden büyük ikili medya dosyaları (`*.png`, `*.psd`, `*.jpg`, `*.wav`, `*.mp3`, `*.ogg`, `*.mp4`, `*.ttf`, `*.otf`) Git LFS ile takip edilir.
6. **Unity SmartMerge (YAML Merge):** Çakışma ihtimaline karşı yerel Git yapılandırmasında Unity `UnityYAMLMerge.exe` aracının mergetool olarak tanımlanması önerilir:
   ```ini
   [merge]
       tool = unityyamlmerge
   [mergetool "unityyamlmerge"]
       trustExitCode = false
       cmd = '<UnityEditorPath>/Data/Tools/UnityYAMLMerge.exe' merge -p "$BASE" "$REMOTE" "$LOCAL" "$MERGED"
   ```

### 7.3. Commit Mesaj Standardı (Conventional Commits)
Biçim: `<tip>(<kapsam>): <kısa açıklama>`
- `feat(fsm): add EnemyAttackState windup and recovery phases`
- `feat(inventory): implement stackable item add/remove service`
- `fix(save): guard against missing slot file on initial boot`
- `docs(tdd): document layer collision matrix and scene lock rules`
- `test(quests): add EditMode unit tests for kill and collect objectives`

---

## 8. Kodlama Standartları ve Performans İlkeleri

- **Namespace Kuralı:** Klasör yapısıyla birebir uyumlu: `TanrininEli.Core.Events`, `TanrininEli.Enemy.States`, `TanrininEli.Inventory`, `TanrininEli.Quests`, `TanrininEli.Save`.
- **Encapsulation:** Alanlar `private` tanımlanır; Inspector erişimi için `[SerializeField]` kullanılır. `public` alanlar yerine salt okunur property (`public float MoveSpeed => moveSpeed;`) tercih edilir.
- **`Update` vs `FixedUpdate`:** Girdi okuma, durum geçişleri ve zamanlayıcılar `Update` (`Time.deltaTime`) içinde; `Rigidbody2D` hız atamaları `FixedUpdate` (`Time.fixedDeltaTime`) içinde çalışır.
- **Sıfır-Tahsis (Zero-Alloc) Fizik Sorguları:** Her frame çalışan taramalarda `Physics2D.OverlapCircle(origin, radius, contactFilter, buffer)` ve `Physics2D.Linecast` kullanılarak çöp toplayıcı (GC) yükü minimize edilir.
- **Null & Lifecycle Güvenliği:** `EventBus` abonelikleri `OnEnable`/`OnDisable` veya `IDisposable.Dispose()` içinde eşleşmeli olarak açılıp kapatılır.

---

## 9. Hafta 3 (LDD) için Temel Ölçüsel Referans Değerler

LDD'de koridor genişlikleri, encounter arenası ve görev tetikleyici boyutları aşağıdaki teknik temel değerlere göre ölçeklenecektir (`1 Unity Unit = 1 metre`, 2D Tile = `1x1 unit`):

| Parametre | Varsayılan Değer | LDD Tasarım Etkisi |
| :--- | :---: | :--- |
| Oyuncu Collider Çapı | `0.8 u` | En dar geçit ≥ `2.5 u` (3× gövde genişliği) |
| Oyuncu Yürüme Hızı (`MoveSpeed`) | `5.0 u/sn` | 30 u mesafe ≈ 6 saniyede geçilir |
| Oyuncu Koşma Hızı (`SprintSpeed`) | `7.5 u/sn` | Kaçış/kiting mesafesi hesabı |
| Oyuncu Saldırı Menzili (`AttackRange`) | `1.6 u` | Yakın dövüş alanı ve hitbox yarıçapı |
| Düşman Algı Yarıçapı (`DetectionRadius`) | `6.0 – 8.0 u` | Encounter tetikleme mesafesi ve görüş çizgisi |
| Düşman Takip Bırakma (`LoseTargetRadius`) | `10.0 – 12.0 u` | Oyuncunun savaştan kopabileceği güvenli mesafe |
| Düşman Saldırı Menzili (`AttackRange`) | `1.4 – 1.8 u` | Arena içi kiting ve kaçınma alanı |
| Önerilen Encounter Arena Boyutu | `16×12 u` – `22×16 u` | 2–4 düşmanla ferah çatışma alanı |
