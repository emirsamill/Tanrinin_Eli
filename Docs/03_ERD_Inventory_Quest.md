# Tanrının Eli — Envanter ve Görev Sistemi ERD & Veri Sözlüğü

| Alan | Değer |
| :--- | :--- |
| **Kapsam** | 2. Alan — Sistem ve Veri Diyagramları (Envanter, Görev, Ganimet ve Kayıt ERD) |
| **İlişkili Dokümanlar** | [01_TDD.md](01_TDD.md), [02_FSM_Enemy.md](02_FSM_Enemy.md) |
| **C# Modülleri** | `TanrininEli.Inventory`, `TanrininEli.Quests`, `TanrininEli.Enemy`, `TanrininEli.Save` |

---

## 1. Veri Mimarisi İlkesi: Statik Tanım vs. Çalışma Zamanı Durumu

Sistemdeki tüm veriler iki keskin katmana ayrılır:

1. **Statik Tanım Katmanı (Master Data — `ScriptableObject`):** Tasarımcının Unity Inspector üzerinden tanımladığı, çalışma zamanında **salt okunur** olan eşya, düşman, ganimet tablosu ve görev tanımlarıdır.
2. **Çalışma Zamanı ve Kayıt Katmanı (Runtime / Save Data — Saf C# / JSON):** Oyuncunun o anki oturumunda değişen envanter slotları, görev ilerlemeleri ve kayıt profilidir. Statik varlıklara **yalnızca benzersiz string ID (`FK`)** ile bağlanır.

---

## 2. Varlık-İlişki Diyagramı (ERD)

```mermaid
erDiagram
    ITEM_DEFINITION {
        string item_id PK "orn: item_mat_wolf_pelt"
        string display_name
        string description
        enum item_type "Consumable | Material | Equipment | QuestItem"
        enum rarity "Common | Uncommon | Rare | Epic | Relic"
        int max_stack ">= 1"
        bool is_quest_item
        int base_value
    }

    ENEMY_DEFINITION {
        string enemy_id PK "orn: enemy_steppe_wolf"
        string display_name
        float max_health
        float detection_radius
        float lose_target_radius
        float attack_range
        string loot_table_id FK
    }

    LOOT_TABLE {
        string loot_table_id PK "orn: loot_steppe_wolf"
        int guaranteed_gold_min
        int guaranteed_gold_max
    }

    LOOT_ENTRY {
        string loot_table_id FK
        string item_id FK
        float drop_chance "0.0 - 1.0"
        int min_quantity
        int max_quantity
    }

    QUEST_DEFINITION {
        string quest_id PK "orn: quest_ch1_clear_wolves"
        string title
        string description
        string giver_npc_id "orn: npc_camp_elder"
        string prerequisite_quest_id FK "nullable"
        bool is_repeatable
        bool auto_complete
        int reward_xp
        int reward_gold
    }

    QUEST_OBJECTIVE_DEF {
        string objective_id PK "orn: obj_clear_wolves_01"
        string quest_id FK
        string description
        enum objective_type "KillEnemy | CollectItem | ReachLocation | TalkToNpc"
        string target_id "enemy_id | item_id | zone_id | npc_id"
        int required_count ">= 1"
    }

    QUEST_REWARD_ITEM {
        string quest_id FK
        string item_id FK
        int quantity ">= 1"
    }

    SAVE_PROFILE {
        int slot_id PK
        int schema_version
        string saved_at_utc
        string scene_name
        float player_pos_x
        float player_pos_y
        float player_current_hp
        float player_max_hp
        int player_xp
        int player_gold
    }

    INVENTORY_SLOT {
        int slot_id FK "Save slot"
        int slot_index PK
        string item_id FK
        int quantity "1..max_stack"
    }

    QUEST_INSTANCE {
        int slot_id FK "Save slot"
        string quest_id PK_FK
        enum status "NotStarted | Active | ReadyToTurnIn | Completed | Failed"
        string accepted_at_utc
    }

    OBJECTIVE_PROGRESS {
        string quest_id FK
        string objective_id FK
        int current_count "0..required_count"
        bool is_completed
    }

    LOOT_TABLE ||--o{ ENEMY_DEFINITION : "atanir"
    LOOT_TABLE ||--o{ LOOT_ENTRY : "icerir"
    ITEM_DEFINITION ||--o{ LOOT_ENTRY : "dusurulebilir"

    QUEST_DEFINITION ||--o{ QUEST_DEFINITION : "on_kosul"
    QUEST_DEFINITION ||--|{ QUEST_OBJECTIVE_DEF : "tanimlar"
    QUEST_DEFINITION ||--o{ QUEST_REWARD_ITEM : "odul_verir"
    ITEM_DEFINITION ||--o{ QUEST_REWARD_ITEM : "odul_esyasi"

    SAVE_PROFILE ||--o{ INVENTORY_SLOT : "saklar"
    ITEM_DEFINITION ||--o{ INVENTORY_SLOT : "referanslar"

    SAVE_PROFILE ||--o{ QUEST_INSTANCE : "saklar"
    QUEST_DEFINITION ||--o{ QUEST_INSTANCE : "orneklendirir"
    QUEST_INSTANCE ||--|{ OBJECTIVE_PROGRESS : "takip_eder"
    QUEST_OBJECTIVE_DEF ||--o{ OBJECTIVE_PROGRESS : "ilerleme_olcer"
```

> **Polimorfik `target_id` Kuralı:** `QUEST_OBJECTIVE_DEF.target_id` alanı, `objective_type` değerine göre şu varlıkların PK alanını referanslar:
> - `KillEnemy` -> `ENEMY_DEFINITION.enemy_id`
> - `CollectItem` -> `ITEM_DEFINITION.item_id`
> - `ReachLocation` -> Sahne tetikleyici ID'si (`zone_*`)
> - `TalkToNpc` -> NPC kimliği (`npc_*`)

---

## 3. Kanonik Kimlik (Canonical ID) Standartları

Tüm ID'ler yalnızca küçük İngilizce harf, rakam ve alt çizgi (`^[a-z][a-z0-9_]*$`) içerir ve `CanonicalIdValidator` tarafından doğrulanır.

| Varlık | Önek Biçimi | Geçerli Örnekler |
| :--- | :--- | :--- |
| Eşya (`ItemDataSO`) | `item_<kat>_<ad>` | `item_mat_wolf_pelt`, `item_cons_kumis_flask`, `item_eq_steppe_saber`, `item_quest_tengri_seal` |
| Düşman (`EnemyConfigSO`) | `enemy_<bolge>_<ad>` | `enemy_steppe_wolf`, `enemy_steppe_raider`, `enemy_shaman_acolyte` |
| Ganimet (`LootTableSO`) | `loot_<kaynak>` | `loot_steppe_wolf`, `loot_steppe_raider` |
| Görev (`QuestDataSO`) | `quest_<bolum>_<ad>` | `quest_ch1_clear_wolves`, `quest_ch1_reclaim_seal` |
| Görev Hedefi (`QuestObjectiveDefinition`) | `obj_<gorev>_<sira>` | `obj_clear_wolves_01`, `obj_reclaim_seal_01` |
| NPC | `npc_<ad>` | `npc_camp_elder`, `npc_steppe_blacksmith` |
| Bölge / Tetikleyici | `zone_<bolum>_<ad>` | `zone_ch1_wolf_den`, `zone_ch1_ancient_altar` |

---

## 4. Sistemler Arası Olay ve Veri Akışı

Aşağıdaki sekans diyagramı, **Event Bus** sayesinde Envanter, Düşman FSM ve Görev sistemlerinin birbirini doğrudan tanımadan nasıl senkronize çalıştığını gösterir:

```mermaid
sequenceDiagram
    participant Enemy as EnemyController
    participant Bus as EventBus
    participant Inv as InventoryService
    participant Quest as QuestService
    participant Save as SaveSystem

    Note over Quest: Oyuncu "quest_ch1_clear_wolves" görevini alır
    Quest->>Inv: GetItemCount("item_mat_wolf_pelt") (mevcut stok senkronu)
    Quest->>Bus: Publish(QuestStartedEvent)

    Note over Enemy: Oyuncu Bozkır Kurdunu öldürür
    Enemy->>Bus: Publish(EnemyKilledEvent: enemy_steppe_wolf)
    Bus-->>Quest: KillEnemy hedefi (obj_clear_wolves_01) 1/3 -> 3/3
    Quest->>Bus: Publish(QuestProgressUpdatedEvent)

    Note over Inv: Oyuncu düşen kurt postunu toplar
    Inv->>Inv: AddItem("item_mat_wolf_pelt", 1) (maxStack kontrolü)
    Inv->>Bus: Publish(ItemCollectedEvent: item_mat_wolf_pelt, total=3)
    Bus-->>Quest: CollectItem hedefi (obj_clear_wolves_02) 3/3
    Quest->>Quest: Tüm hedefler tamam -> Status = ReadyToTurnIn
    Quest->>Bus: Publish(QuestReadyToTurnInEvent)

    Note over Quest: Oyuncu görevi teslim eder
    Quest->>Inv: AddItem("item_cons_kumis_flask", 2) (ödül)
    Quest->>Quest: Status = Completed
    Quest->>Bus: Publish(QuestCompletedEvent)

    Note over Save: Otomatik veya manuel kayıt
    Save->>Inv: Slot snapshot al (itemId, quantity)
    Save->>Quest: Görev snapshot al (questId, status, objectives)
    Save->>Save: Atomik JSON yaz (slot_1.json.tmp -> slot_1.json)
```

---

## 5. Bozkır ("Tanrının Eli") 1. Bölüm Örnek Veri Kataloğu

Hafta 3–4'te kurulacak 1 oynanabilir bölüm (`SCN_Lvl01_SteppeOutpost`) için referans başlangıç verileri:

### 5.1. Eşyalar (`ItemDataSO`)

| `item_id` | Görünen Ad | `item_type` | `rarity` | `max_stack` | `is_quest_item` | `base_value` |
| :--- | :--- | :--- | :--- | :---: | :---: | :---: |
| `item_mat_wolf_pelt` | Bozkır Kurdu Postu | `Material` | `Common` | `20` | `false` | `15` |
| `item_cons_kumis_flask` | Kımız Matarası | `Consumable` | `Common` | `5` | `false` | `25` |
| `item_eq_steppe_saber` | Bozkır Palası | `Equipment` | `Uncommon` | `1` | `false` | `120` |
| `item_quest_tengri_seal` | Kırık Tengri Mührü | `QuestItem` | `Relic` | `1` | `true` | `0` |

### 5.2. Görevler (`QuestDataSO`)

| `quest_id` | Başlık | Ön Koşul | Hedefler (`objective_id` / Tip / Hedef / Adet) | Ödüller |
| :--- | :--- | :--- | :--- | :--- |
| `quest_ch1_clear_wolves` | Oba Sınırındaki Kurtlar | *Yok* | 1) `obj_clear_wolves_01` — `KillEnemy` / `enemy_steppe_wolf` / `3`<br/>2) `obj_clear_wolves_02` — `CollectItem` / `item_mat_wolf_pelt` / `2` | `100 XP`, `40 Altın`, `2× item_cons_kumis_flask` |
| `quest_ch1_reclaim_seal` | Tanrının Mührünü Geri Al | `quest_ch1_clear_wolves` | 1) `obj_reclaim_seal_01` — `ReachLocation` / `zone_ch1_ancient_altar` / `1`<br/>2) `obj_reclaim_seal_02` — `KillEnemy` / `enemy_steppe_raider` / `2`<br/>3) `obj_reclaim_seal_03` — `CollectItem` / `item_quest_tengri_seal` / `1` | `250 XP`, `100 Altın`, `1× item_eq_steppe_saber` |

---

## 6. İş Kuralları ve Bütünlük Kısıtları

1. **Envanter Yığınlama (Stacking):** `AddItem(itemId, qty)` önce aynı `itemId`'ye sahip dolu olmayan slotları `maxStack` sınırına kadar doldurur; artan miktar için ilk boş slotları kullanır. Kapasite yetmezse taşan miktar (`RemainingQuantity`) iade edilir, veri kaybolmaz.
2. **Görev Eşyası Koruması:** `isQuestItem == true` olan eşyalar standart silme/satış (`RemoveItem(id, qty, allowQuestItem: false)`) ile silinemez; yalnızca görev teslimi gibi yetkili akışlar `allowQuestItem: true` ile tüketebilir.
3. **Görev Ön Koşulu ve Tekrarlanabilirlik:** `prerequisiteQuestId` doluysa o görev `Completed` olmadan yeni görev başlatılamaz. `isRepeatable == false` görevler tamamlandıktan sonra yeniden açılamaz.
4. **Envanter-Görev Senkronizasyonu:** Bir görev başladığında `CollectItem` tipindeki hedefler oyuncunun envanterinde zaten bulunan eşya sayısıyla anında senkronize edilir. Görev eşyası envanterden eksilirse ilgili hedef geri düşer ve gerekiyorsa görev `ReadyToTurnIn` durumundan `Active` durumuna geri çekilir.
5. **Kayıt Bütünlüğü:** `SaveSystem.TryLoad` sırasında veritabanında artık bulunmayan (silinmiş) bir ID'ye rastlanırsa sistem çökmez, uyarı loglayarak geçerli kayıtları yüklemeye devam eder.

---

## 7. ERD'den C# Sınıflarına Birebir Eşleştirme

| ERD Varlığı | C# Tipi | Dosya Yolu |
| :--- | :--- | :--- |
| `ITEM_DEFINITION` | `ItemDataSO` (+ `ItemDatabaseSO`) | `Assets/_Project/Scripts/Inventory/Data/ItemDataSO.cs` |
| `INVENTORY_SLOT` | `InventorySlot` (+ `InventoryService`) | `Assets/_Project/Scripts/Inventory/InventorySlot.cs` |
| `ENEMY_DEFINITION` | `EnemyConfigSO` | `Assets/_Project/Scripts/Enemy/Data/EnemyConfigSO.cs` |
| `LOOT_TABLE` & `LOOT_ENTRY` | `LootTableSO` & `LootEntry` | `Assets/_Project/Scripts/Enemy/Data/LootTableSO.cs` |
| `QUEST_DEFINITION` | `QuestDataSO` (+ `QuestDatabaseSO`) | `Assets/_Project/Scripts/Quests/Data/QuestDataSO.cs` |
| `QUEST_OBJECTIVE_DEF` | `QuestObjectiveDefinition` | `Assets/_Project/Scripts/Quests/Data/QuestObjectiveDefinition.cs` |
| `QUEST_REWARD_ITEM` | `QuestRewardItem` | `Assets/_Project/Scripts/Quests/Data/QuestRewardItem.cs` |
| `QUEST_INSTANCE` | `QuestInstance` (+ `QuestService`) | `Assets/_Project/Scripts/Quests/QuestInstance.cs` |
| `OBJECTIVE_PROGRESS` | `ObjectiveProgress` | `Assets/_Project/Scripts/Quests/ObjectiveProgress.cs` |
| `SAVE_PROFILE` (+ DTO'lar) | `SaveProfileData`, `PlayerSaveData`, `InventorySaveData`, `QuestLogSaveData` | `Assets/_Project/Scripts/Save/SaveDataModels.cs` |
