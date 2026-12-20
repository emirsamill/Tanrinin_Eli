# Tanrının Eli

**Tanrının Eli**, Unity 6 (`6000.6.12f1`) ve URP 2D ile geliştirilen **2D Top-Down Action RPG** projesidir.

## Dokümantasyon

- [01_TDD.md](Docs/01_TDD.md) — Teknik Tasarım Dokümanı (Mimari, Klasör Ağacı, Event Bus, ScriptableObject, Save/Load ve Git Sahne Kuralları)
- [02_FSM_Enemy.md](Docs/02_FSM_Enemy.md) — Düşman Sonlu Durum Makinesi (FSM) Diyagramı, Geçiş Matrisi ve C# Eşleştirmesi
- [03_ERD_Inventory_Quest.md](Docs/03_ERD_Inventory_Quest.md) — Envanter & Görev Sistemi Varlık-İlişki Diyagramı (ERD), ID Standartları ve Veri Sözlüğü

## Kod Yapısı (`Assets/_Project/Scripts`)

| Assembly | Sorumluluk |
| :--- | :--- |
| `TanrininEli.Core` | Tip-güvenli `EventBus`, ScriptableObject Event Channel'lar, Generic `StateMachine`, `HealthComponent` / `IDamageable`, ID doğrulayıcı |
| `TanrininEli.Player` | New Input System okuyucu, Top-Down 2D hareket (`PlayerMotor2D`), yakın dövüş (`PlayerCombat`), `PlayerStatsSO` |
| `TanrininEli.Enemy` | Düşman FSM (`Patrol`, `Chase`, `Attack`, `Dead`), `EnemySensor2D`, `EnemyController`, `EnemyConfigSO`, `LootTableSO` |
| `TanrininEli.Inventory` | `ItemDataSO`, `ItemDatabaseSO`, yığınlanabilir envanter mantığı (`InventoryService`) |
| `TanrininEli.Quests` | `QuestDataSO`, `QuestDatabaseSO`, `EventBus` güdümlü görev takip ve tamamlama (`QuestService`) |
| `TanrininEli.Save` | Sürümlü JSON şema modelleri, atomik dosya yazıcı (`JsonFileSaveStorage`) ve `SaveSystem` |
| `TanrininEli.Tests.EditMode` | Event Bus, Enemy FSM, Inventory, Quest ve Save sistemleri için NUnit EditMode birim testleri |
