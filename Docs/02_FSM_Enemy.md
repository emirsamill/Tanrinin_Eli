# Tanrının Eli — Düşman Sonlu Durum Makinesi (FSM) Spesifikasyonu

| Alan | Değer |
| :--- | :--- |
| **Kapsam** | 2. Alan — Sistem ve Durum Diyagramları (Düşman Yapay Zekâ FSM) |
| **İlişkili Dokümanlar** | [01_TDD.md](01_TDD.md), [03_ERD_Inventory_Quest.md](03_ERD_Inventory_Quest.md) |
| **C# Modülü** | `TanrininEli.Enemy` (`Assets/_Project/Scripts/Enemy/`) |
| **Ana Durumlar** | `Patrol`, `Chase`, `Attack`, `Dead` |

---

## 1. Düşman FSM Durum Diyagramı

Düşman yapay zekâsı dört temel durum etrafında çalışır. Geçişlerde **histerezis (hysteresis)** uygulanır (`LoseTargetRadius > DetectionRadius` ve `AttackExitRange > AttackRange`), böylece düşman eşik sınırında iki durum arasında titreme (flickering) yapmaz. `HP <= 0` koşulu **en yüksek önceliğe** sahiptir ve diğer tüm durumları anında keserek `Dead` durumuna geçirir.

```mermaid
stateDiagram-v2
    [*] --> Patrol : Spawn / Initialize

    state Patrol {
        [*] --> MoveToWaypoint
        MoveToWaypoint --> WaitAtWaypoint : dist(pos, waypoint) <= WaypointTolerance
        WaitAtWaypoint --> MoveToWaypoint : waitTimer >= WaypointWaitTime (nextIndex)
    }

    state Chase {
        [*] --> Pursuing
        Pursuing --> SearchingGrace : !HasLineOfSight || dist > LoseTargetRadius
        SearchingGrace --> Pursuing : HasLineOfSight && dist <= LoseTargetRadius
    }

    state Attack {
        [*] --> Windup : Cooldown <= 0
        Windup --> Strike : windupTimer <= 0 (ExecuteAttackHit)
        Strike --> Recovery : Cooldown = AttackCooldown
        Recovery --> Windup : recoveryTimer <= 0 && Cooldown <= 0 && inAttackExitRange
    }

    Patrol --> Chase : HasTarget && dist <= DetectionRadius && HasLineOfSight
    Chase --> Patrol : !HasTarget || lostSightTimer >= LoseTargetGraceTime
    Chase --> Attack : HasTarget && dist <= AttackRange && HasLineOfSight

    Attack --> Chase : Recovery bitti && HasTarget && dist > AttackExitRange && dist <= LoseTargetRadius
    Attack --> Patrol : Recovery bitti && (!HasTarget || dist > LoseTargetRadius)

    Patrol --> Dead : HP <= 0 (OnDied)
    Chase --> Dead : HP <= 0 (OnDied)
    Attack --> Dead : HP <= 0 (OnDied)

    Dead --> [*] : Collider kapat + EnemyKilledEvent + LootRoll
```

---

## 2. Durum Tanımları ve Yaşam Döngüsü Eylemleri

### 2.1. `Patrol` (`EnemyPatrolState`)
- **Amaç:** Düşmanın bozkır kampı veya koridor içinde belirlenen devriye noktaları (`waypoints`) arasında dolaşması; waypoint tanımlı değilse bulunduğu noktada nöbet tutması.
- **`OnEnter`:** Bekleme sayacı (`waitTimer`) sıfırlanır.
- **`OnTick(dt)`:**
  1. `IsAlive == false` ise hemen `Dead` durumuna geç.
  2. `HasTarget && DistanceToTarget <= DetectionRadius && HasLineOfSightToTarget` ise `Chase` durumuna geç.
  3. Waypoint varsa ve aktif noktaya mesafe `<= WaypointTolerance` ise bekleme moduna geç; `waitTimer >= WaypointWaitTime` olunca `CurrentWaypointIndex = (CurrentWaypointIndex + 1) % WaypointCount`.
- **`OnFixedTick(fdt)`:** Beklemede değilse ve waypoint varsa `MoveTowards(currentWaypoint, PatrolSpeed)`; aksi halde `StopMovement()`.
- **`OnExit`:** Hareketi kesmeden bir sonraki duruma devreder.

### 2.2. `Chase` (`EnemyChaseState`)
- **Amaç:** Algılanan hedefe doğru takip hızıyla (`ChaseSpeed`) yaklaşmak ve saldırı menziline girmek.
- **`OnEnter`:** Görüş kaybı sayacı (`lostSightTimer`) sıfırlanır.
- **`OnTick(dt)`:**
  1. `IsAlive == false` ise hemen `Dead` durumuna geç.
  2. `!HasTarget` ise anında `Patrol` durumuna dön.
  3. `DistanceToTarget <= LoseTargetRadius && HasLineOfSightToTarget` ise `lostSightTimer = 0` yap; ayrıca `DistanceToTarget <= AttackRange` ise `Attack` durumuna geç.
  4. Aksi halde `lostSightTimer += dt`; `lostSightTimer >= LoseTargetGraceTime` ise `Patrol` durumuna dön.
- **`OnFixedTick(fdt)`:** `HasTarget` ise `MoveTowards(TargetPosition, ChaseSpeed)`.
- **`OnExit`:** `lostSightTimer` temizlenir.

### 2.3. `Attack` (`EnemyAttackState`)
- **Amaç:** Oyuncuya okunabilir (telegraphed) bir saldırı döngüsü uygulamak: **Hazırlık (`Windup`) -> Darbe (`Strike`) -> Toparlanma (`Recovery`)**.
- **`OnEnter`:** `StopMovement()` çağrılır, düşman hedefe döner (`FaceDirection`). Cooldown hazırsa `Windup` başlatılır; değilse `Recovery` beklenir.
- **`OnTick(dt)`:**
  1. `IsAlive == false` ise hemen `Dead` durumuna geç (saldırı yarıda kesilir, hasar uygulanmaz!).
  2. `Windup`: `phaseTimer -= dt`; süre bittiğinde `ExecuteAttackHit()` bir kez çağrılır, `AttackCooldownRemaining = Config.AttackCooldown` atanır ve `Recovery` fazına (`phaseTimer = AttackRecoveryDuration`) geçilir.
  3. `Recovery`: `phaseTimer -= dt`; süre bittiğinde karar verilir:
     - `!HasTarget || DistanceToTarget > LoseTargetRadius` -> `Patrol`
     - `DistanceToTarget > AttackExitRange` -> `Chase`
     - `AttackCooldownRemaining <= 0` -> tekrar hedefe dön ve yeni `Windup` başlat.
- **`OnFixedTick(fdt)`:** `StopMovement()` (saldırı animasyonu boyunca kaymayı önler).
- **`OnExit`:** Faz sıfırlanır.

### 2.4. `Dead` (`EnemyDeadState`)
- **Amaç:** Terminal (geri dönüşsüz) ölüm durumu.
- **`OnEnter`:** `StopMovement()`, `OnDeathSequence()` çağrılır:
  - Fizik gövdesi ve hasar collider'ları devre dışı bırakılır.
  - `EventBus.Publish(new EnemyKilledEvent(GetEntityId(), Config.EnemyId, Position))` yayınlanır.
  - `LootTableSO` tanımlıysa düşecek eşyalar hesaplanır (`RollDrops`).
- **`OnTick` / `OnFixedTick` / `OnExit`:** İşlem yapılmaz; `Dead` durumundan çıkış yasaktır.

---

## 3. Geçiş Matrisi (Transition Matrix)

| Öncelik | Kaynak Durum | Hedef Durum | Tetikleyici / Koşul (Guard) | Not / Histerezis |
| :---: | :--- | :--- | :--- | :--- |
| **1 (En Yüksek)** | *Herhangi* (`Patrol`, `Chase`, `Attack`) | `Dead` | `HealthComponent.CurrentHealth <= 0` (`OnDied`) | Anında kesinti; tekrar geri dönülmez |
| **2** | `Patrol` | `Chase` | `HasTarget && dist <= DetectionRadius && HasLineOfSight` | Engel arkası algılanmaz (`Obstacle` raycast) |
| **3** | `Chase` | `Attack` | `HasTarget && dist <= AttackRange && HasLineOfSight` | Saldırı menziline girildi |
| **4** | `Chase` | `Patrol` | `!HasTarget` veya `lostSightTimer >= LoseTargetGraceTime` | `LoseTargetRadius > DetectionRadius` |
| **5** | `Attack` | `Patrol` | `Recovery` bitti && (`!HasTarget` veya `dist > LoseTargetRadius`) | Saldırı kesilmeden temiz dönüş |
| **6** | `Attack` | `Chase` | `Recovery` bitti && `dist > AttackExitRange && dist <= LoseTargetRadius` | `AttackExitRange > AttackRange` |

---

## 4. Bozkır Düşman Arketipleri ve LDD Ölçü Tablosu (`EnemyConfigSO`)

Aşağıdaki değerler `ScriptableObject` varlıkları (`Assets/_Project/ScriptableObjects/Config/SO_Enemy_*.asset`) olarak oluşturulacak ve 3. hafta LDD arenalarında doğrudan referans alınacaktır:

| Parametre (`EnemyConfigSO`) | `enemy_steppe_wolf` (Bozkır Kurdu) | `enemy_steppe_raider` (Bozkır Akıncısı) | `enemy_shaman_acolyte` (Kara Kam Müridi) |
| :--- | :---: | :---: | :---: |
| **Kanonik ID (`enemyId`)** | `enemy_steppe_wolf` | `enemy_steppe_raider` | `enemy_shaman_acolyte` |
| **Can (`maxHealth`)** | `45` | `80` | `60` |
| **Devriye Hızı (`patrolSpeed`)** | `2.6 u/sn` | `2.0 u/sn` | `1.8 u/sn` |
| **Takip Hızı (`chaseSpeed`)** | `5.2 u/sn` | `3.8 u/sn` | `3.2 u/sn` |
| **Algı Yarıçapı (`detectionRadius`)** | `7.5 u` | `6.5 u` | `8.0 u` |
| **Takip Bırakma (`loseTargetRadius`)** | `11.5 u` | `10.5 u` | `12.0 u` |
| **Görüş Kaybı Süresi (`loseTargetGraceTime`)** | `2.0 sn` | `2.5 sn` | `3.0 sn` |
| **Saldırı Menzili (`attackRange`)** | `1.3 u` | `1.7 u` | `4.5 u` (ileride menzilli) |
| **Saldırı Çıkış Menzili (`attackExitRange`)** | `1.8 u` | `2.2 u` | `5.2 u` |
| **Hazırlık (`attackWindupDuration`)** | `0.25 sn` | `0.40 sn` | `0.55 sn` |
| **Toparlanma (`attackRecoveryDuration`)** | `0.35 sn` | `0.45 sn` | `0.50 sn` |
| **Bekleme (`attackCooldown`)** | `1.0 sn` | `1.4 sn` | `1.8 sn` |
| **Hasar (`attackDamage`)** | `10` | `16` | `14` |
| **Ganimet Tablosu (`lootTable`)** | `loot_steppe_wolf` | `loot_steppe_raider` | `loot_shaman_acolyte` |

---

## 5. Diyagramdan C# Sınıflarına Birebir Eşleştirme

| Diyagram Elemanı | C# Tipi | Dosya Yolu |
| :--- | :--- | :--- |
| Durum Sözleşmesi | `IState` | `Assets/_Project/Scripts/Core/FSM/IState.cs` |
| Durum Makinesi Motoru | `StateMachine` | `Assets/_Project/Scripts/Core/FSM/StateMachine.cs` |
| Durum Kimlikleri | `EnemyStateType` | `Assets/_Project/Scripts/Enemy/EnemyStateType.cs` |
| Düşman Veri Tanımı | `EnemyConfigSO` | `Assets/_Project/Scripts/Enemy/Data/EnemyConfigSO.cs` |
| Düşman Bağlam Arayüzü | `IEnemyContext` | `Assets/_Project/Scripts/Enemy/IEnemyContext.cs` |
| Algı & Görüş Çizgisi | `EnemySensor2D` | `Assets/_Project/Scripts/Enemy/EnemySensor2D.cs` |
| `Patrol` Durumu | `EnemyPatrolState` | `Assets/_Project/Scripts/Enemy/States/EnemyPatrolState.cs` |
| `Chase` Durumu | `EnemyChaseState` | `Assets/_Project/Scripts/Enemy/States/EnemyChaseState.cs` |
| `Attack` Durumu | `EnemyAttackState` | `Assets/_Project/Scripts/Enemy/States/EnemyAttackState.cs` |
| `Dead` Durumu | `EnemyDeadState` | `Assets/_Project/Scripts/Enemy/States/EnemyDeadState.cs` |
| FSM Orkestratör | `EnemyController` | `Assets/_Project/Scripts/Enemy/EnemyController.cs` |
| Durum Değişim Olayı | `EnemyStateChangedEvent` | `Assets/_Project/Scripts/Core/Events/GameEvents.cs` |
| Ölüm Olayı | `EnemyKilledEvent` | `Assets/_Project/Scripts/Core/Events/GameEvents.cs` |

---

## 6. Doğrulama Senaryoları (EditMode Birim Testleri)

`EnemyFsmTests.cs` dosyası aşağıdaki kritik FSM davranışlarını doğrular:
1. Başlangıç durumu her zaman `Patrol` olur ve waypoint'ler arasında devriye + bekleme döngüsü çalışır.
2. Oyuncu `DetectionRadius` içine girdiğinde ve görüş hattı açık olduğunda `Patrol -> Chase` geçişi gerçekleşir; engel varsa (`HasLineOfSight == false`) `Patrol`'da kalır.
3. Oyuncu `AttackRange` içine girdiğinde `Chase -> Attack` geçişi olur; `Windup` tamamlandığında hasar tam olarak 1 kez uygulanır ve `AttackCooldownRemaining` dolar.
4. Oyuncu `AttackExitRange` dışına çıkıp `LoseTargetRadius` içinde kaldığında `Recovery` bitiminde `Attack -> Chase` geçişi gerçekleşir.
5. Hedef `LoseTargetRadius` dışına çıkıp `LoseTargetGraceTime` süresi dolduğunda `Chase -> Patrol` geçişi gerçekleşir.
6. Herhangi bir durumdayken (`Patrol`, `Chase`, `Attack` windup ortası dahil) `IsAlive == false` olunca anında `Dead` durumuna geçer, `OnDeathSequence` yalnızca 1 kez çağrılır ve `Dead` durumundan başka duruma çıkılamaz.
